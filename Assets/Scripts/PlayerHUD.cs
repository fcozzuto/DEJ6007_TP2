using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHUD : HealthDisplay
{
    [Header("Ability sources")]
    [SerializeField] private PlayerDash dash;
    [SerializeField] private PlayerShield shield;

    [Header("Fill images")]
    [SerializeField] private Image hpFill;
    [SerializeField] private Image dashFill;
    [SerializeField] private Image shieldFill;

    [Header("Border images")]
    [SerializeField] private Image hpBorder;
    [SerializeField] private Image dashBorder;
    [SerializeField] private Image shieldBorder;

    [Header("Shield countdown")]
    [SerializeField] private TMP_Text shieldCountdown;

    [Header("Health display")]
    [SerializeField, Range(0f, 1f)] private float healthFill = 1f;

    [SerializeField, Range(0f, 1f)] private float lowHealthThreshold = 0.2f;

    [Header("Border pulse")]
    [SerializeField] private Color normalBorderColor = new Color(0.2f, 0.22f, 0.25f, 1f);

    [SerializeField] private Color dashReadyColor = new Color(0.3f, 0.65f, 1f, 1f);

    [SerializeField] private Color shieldReadyColor = new Color(0.3f, 1f, 0.4f, 1f);

    [SerializeField] private Color lowHealthColor = Color.red;

    [SerializeField, Min(0.01f)] private float pulseSpeed = 1f;
    public GameObject respawn;
    public GameObject player;
    [SerializeField, Min(0f)] private float deathPoseHold = 1f;

    [Header("Respawn audio")]
    [SerializeField] private AudioClip respawnSound;
    [SerializeField, Range(0f, 1f)] private float respawnVolume = 0.8f;

    private bool isRespawning;

    // Updates HP and ability bars, ready or low-health pulses and the active shield countdown.
    private void Update()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.PI * 2f * pulseSpeed);

        SetFill(hpFill, healthFill);
        SetBorder(hpBorder, healthFill <= lowHealthThreshold, lowHealthColor, pulse);

        if (dash != null)
        {
            SetFill(dashFill, dash.CooldownFill);
            SetBorder(dashBorder, dash.IsReady, dashReadyColor, pulse);
        }

        if (shield != null)
        {
            SetFill(shieldFill, shield.CooldownFill);
            SetBorder(shieldBorder, shield.IsReady, shieldReadyColor, pulse);

            if (shieldCountdown != null)
            {
                shieldCountdown.text = shield.IsInvulnerable ? Mathf.CeilToInt(shield.RemainingDuration).ToString() : "";
            }
        }
    }

    // Fills a bar by moving its right anchor and hides the image when empty.
    private void SetFill(Image image, float amount)
    {
        if (image == null)
            return;

        amount = Mathf.Clamp01(amount);

        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(amount, 1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        image.enabled = amount > 0f;
    }

    // Blends a border toward its highlight colour when its warning or ready pulse is active.
    private void SetBorder(Image border, bool shouldPulse, Color highlightColor, float pulse)
    {
        if (border == null)
            return;

        border.color = shouldPulse ? Color.Lerp(normalBorderColor, highlightColor, pulse) : normalBorderColor;
    }

    // Stores the normalized player HP shown by the HUD.
    public override void SetHealth(float current, float maximum)
    {
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }

    // Starts a single death-and-respawn sequence when the player and respawn point are assigned.
    public override void Die()
    {
        if (!Application.isPlaying || isRespawning)
            return;

        if (player == null || respawn == null)
        {
            Debug.LogError("Assign Player and Respawn on PlayerHUD.", this);
            return;
        }

        StartCoroutine(DeathAndRespawn());
    }

    // Disables player actions, waits for the death animation, then teleports, heals and restores controls.
    private IEnumerator DeathAndRespawn()
    {
        isRespawning = true;

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        GunControls weapons = player.GetComponentInChildren<GunControls>(true);
        Animator animator = player.GetComponentInChildren<Animator>();
        CharacterAudio characterAudio = player.GetComponent<CharacterAudio>();

        if (movement != null)
            movement.CancelShooting();

        if (weapons != null)
            weapons.CancelCurrentShot();

        // Preserve which components were enabled before death.
        Behaviour[] controls =
        {
            movement,
            weapons,
            player.GetComponent<PlayerConsumables>(),
            player.GetComponent<PlayerDash>(),
            player.GetComponent<PlayerShield>(),
            player.GetComponentInChildren<CameraFacing>()
        };

        bool[] previouslyEnabled = new bool[controls.Length];

        for (int i = 0; i < controls.Length; i++)
        {
            if (controls[i] == null)
                continue;

            previouslyEnabled[i] = controls[i].enabled;
            controls[i].enabled = false;
        }

        int deathState = Animator.StringToHash("Base Layer.Die01_SwordAndShield");

        if (animator != null && animator.HasState(0, deathState))
        {
            animator.speed = 1f;
            animator.Play(deathState, 0, 0f);

            // Give the Animator a frame to enter the death state.
            yield return null;

            while (animator.GetCurrentAnimatorStateInfo(0).fullPathHash == deathState && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                yield return null;
            }
        }
        else
        {
            Debug.LogError("Player Animator is missing Base Layer.Die01_SwordAndShield.", player);
        }

        // The non-looping clip holds its final fallen pose.
        yield return new WaitForSeconds(deathPoseHold);

        CharacterController controller = player.GetComponent<CharacterController>();

        bool controllerWasEnabled = controller != null && controller.enabled;

        // Temporarily disable the controller so teleporting does not use its old collision position.
        if (controller != null)
            controller.enabled = false;

        player.transform.position = respawn.transform.position;
        player.transform.rotation = respawn.transform.rotation;

        if (controller != null)
            controller.enabled = controllerWasEnabled;

        HealthManager health = player.GetComponent<HealthManager>();

        if (health != null)
            health.RestoreFullHealth();

        if (characterAudio != null)
            characterAudio.ResetAfterRespawn();

        OneShotSfx.Play(respawnSound, player.transform.position, respawnVolume, is2D: true);

        if (animator != null)
            animator.Play("Base Layer.Idle_Battle_SwordAndShield", 0, 0f);

        for (int i = 0; i < controls.Length; i++)
        {
            if (controls[i] != null)
                controls[i].enabled = previouslyEnabled[i];
        }

        isRespawning = false;
    }
}