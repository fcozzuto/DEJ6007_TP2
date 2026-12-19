using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    [SerializeField, Min(0.01f)]
    private float pulseSpeed = 1f;
    public GameObject respawn;
    public GameObject player;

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

    private void SetBorder(Image border, bool shouldPulse, Color highlightColor, float pulse)
    {
        if (border == null)
            return;

        border.color = shouldPulse ? Color.Lerp(normalBorderColor, highlightColor, pulse) : normalBorderColor;
    }

    public override void SetHealth(float current, float maximum)
    {
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }

    public override void Die()
    {
        if (!Application.isPlaying)
            return;

        if (player == null || respawn == null)
        {
            Debug.LogError("Assign Player and Respawn on PlayerHUD.", this);
            return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();

        bool wasEnabled = controller != null && controller.enabled;

        if (wasEnabled)
            controller.enabled = false;

        player.transform.position = respawn.transform.position;

        if (wasEnabled)
            controller.enabled = true;

        HealthManager health = player.GetComponent<HealthManager>();

        if (health != null)
            health.RestoreFullHealth();
    }
}