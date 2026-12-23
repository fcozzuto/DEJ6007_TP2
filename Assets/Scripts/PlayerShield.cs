using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float shieldDuration = 3f;
    [SerializeField, Min(0f)] private float shieldCooldown = 5f;
    [SerializeField] private GameObject shieldVisual;

    [Header("Audio")]
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip endSound;
    [SerializeField] private AudioClip readySound;

    [SerializeField, Range(0f, 1f)] private float activationVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float endVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float readyVolume = 0.8f;

    [Header("Shield hit audio")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.8f;
    [SerializeField, Min(0.05f)] private float hitSoundInterval = 0.15f;

    private float nextHitSoundTime;

    private CharacterAudio characterAudio;

    private float shieldEndTime;
    private float shieldReadyTime;

    private bool endSoundPending;
    private bool readySoundPending;

    // Reports whether the enabled shield is still protecting the player.
    public bool IsInvulnerable =>
        isActiveAndEnabled && Time.time < shieldEndTime;

    // Reports whether the shield can be activated again.
    public bool IsReady =>
        isActiveAndEnabled && Time.time >= shieldReadyTime;

    // Returns the active shield time remaining for the HUD countdown.
    public float RemainingDuration => IsInvulnerable ? Mathf.Max(0f, shieldEndTime - Time.time) : 0f;

    // Keeps the bar empty while shielded, then fills it as the shield recharges.
    public float CooldownFill
    {
        get
        {
            if (IsInvulnerable)
                return 0f;

            return shieldCooldown > 0f
                ? Mathf.Clamp01(
                    1f - (shieldReadyTime - Time.time)
                    / shieldCooldown)
                : 1f;
        }
    }

    // Finds the player's sound component for shield feedback.
    private void Awake()
    {
        characterAudio = GetComponent<CharacterAudio>();
    }

    // Sets the initial shield visual to match its active state.
    private void Start()
    {
        UpdateVisual();
    }

    // Updates the visual and plays the expiry and ready cues once at their scheduled times.
    private void Update()
    {
        UpdateVisual();

        if (endSoundPending && Time.time >= shieldEndTime)
        {
            endSoundPending = false;
            PlayShieldSound(endSound, endVolume);
        }

        if (readySoundPending && Time.time >= shieldReadyTime)
        {
            readySoundPending = false;
            PlayShieldSound(readySound, readyVolume);
        }
    }

    // Starts a ready shield and schedules its recharge after the protection ends.
    public void TryActivateShield()
    {
        if (!isActiveAndEnabled || Time.time < shieldReadyTime)
            return;

        shieldEndTime = Time.time + shieldDuration;
        // Recharging begins after the protection ends, not when the shield is activated.
        shieldReadyTime = shieldEndTime + shieldCooldown;

        endSoundPending = true;
        readySoundPending = true;

        UpdateVisual();
        PlayShieldSound(activationSound, activationVolume);
    }

    // Shows the shield sphere only while invulnerability is active.
    private void UpdateVisual()
    {
        bool shieldActive = IsInvulnerable;

        if (shieldVisual != null &&
            shieldVisual.activeSelf != shieldActive)
        {
            shieldVisual.SetActive(shieldActive);
        }
    }

    // Plays shield-hit feedback with a short interval to limit rapid impact sounds.
    public void PlayHitSound()
    {
        if (!IsInvulnerable || hitSound == null || Time.time < nextHitSoundTime)
            return;

        nextHitSoundTime = Time.time + hitSoundInterval;
        PlayShieldSound(hitSound, hitVolume);
    }

    // Plays a shield cue through the player's character audio.
    private void PlayShieldSound(AudioClip clip, float volume)
    {
        if (characterAudio != null)
            characterAudio.PlayAbility(clip, volume);
    }

    // Clears shield timers and pending cues and hides the sphere when disabled.
    private void OnDisable()
    {
        shieldEndTime = 0f;
        shieldReadyTime = 0f;
        nextHitSoundTime = 0f;

        endSoundPending = false;
        readySoundPending = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }
}