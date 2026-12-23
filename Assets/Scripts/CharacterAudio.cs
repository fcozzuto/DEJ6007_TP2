using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CharacterAudio : MonoBehaviour
{
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip movementSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField, Range(0f, 1f)] private float hurtVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float movementVolume = 0.15f;
    [SerializeField, Range(0f, 1f)] private float dashVolume = 0.4f;
    [SerializeField, Min(0.05f)] private float hurtSoundCooldown = 0.35f;
    [SerializeField, Min(0.1f)] private float distancePerMovementSound = 1.5f;
    [SerializeField, Min(1f)] private float movementAudibleDistance = 15f;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip deathSound;

    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 0.7f;

    [Header("Pickup audio")]
    [SerializeField] private AudioClip weaponPickupSound;
    [SerializeField] private AudioClip consumablePickupSound;

    [SerializeField, Range(0f, 1f)] private float weaponPickupVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float consumablePickupVolume = 0.8f;

    private bool deathPlayed;

    private AudioSource source;
    private HealthManager health;
    private CharacterController controller;
    private PlayerDash dash;
    private EnemyFreeze freeze;
    private Vector3 previousPosition;
    private float accumulatedDistance;
    private float nextHurtTime;

    // Caches the character components and prepares the shared sound source.
    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.ignoreListenerPause = false;
        health = GetComponent<HealthManager>();
        controller = GetComponent<CharacterController>();
        dash = GetComponent<PlayerDash>();
        freeze = GetComponent<EnemyFreeze>();
        previousPosition = transform.position;
    }

    // Plays movement sounds based on distance travelled, skipping jumps, dashes and teleports.
    private void LateUpdate()
    {
        Vector3 movement = transform.position - previousPosition;
        previousPosition = transform.position;
        movement.y = 0f;
        float distance = movement.magnitude;

        if ((health != null && health.CurrentHP <= 0f) || (controller != null && !controller.isGrounded) || (dash != null && dash.IsDashing) || (freeze != null && freeze.IsFrozen) || distance > 3f)
        {
            accumulatedDistance = 0f;
            return;
        }

        accumulatedDistance += distance;
        if (accumulatedDistance < distancePerMovementSound)
            return;

        accumulatedDistance = 0f;
        Camera listenerCamera = Camera.main;
        if (listenerCamera != null && Vector3.Distance(transform.position, listenerCamera.transform.position) > movementAudibleDistance)
        {
            return;
        }

        if (movementSound != null)
            source.PlayOneShot(movementSound, movementVolume);
    }

    // Plays a hurt sound with a cooldown so rapid hits do not drown out the other audio.
    public void PlayHurt()
    {
        if (deathPlayed)
            return;

        if (hurtSound == null || Time.time < nextHurtTime)
            return;

        nextHurtTime = Time.time + hurtSoundCooldown;
        source.PlayOneShot(hurtSound, hurtVolume);
    }

    // Plays the dash sound while the character is alive.
    public void PlayDash()
    {
        if (deathPlayed)
            return;

        if (dashSound != null)
            source.PlayOneShot(dashSound, dashVolume);
    }

    // Plays the attack sound unless the character has died.
    public void PlayAttack()
    {
        if (deathPlayed || attackSound == null || (health != null && health.CurrentHP <= 0f))
        {
            return;
        }

        source.PlayOneShot(attackSound, attackVolume);
    }

    // Stops the current character sounds and plays the death cue once.
    public void PlayDeath()
    {
        if (deathPlayed)
            return;

        deathPlayed = true;

        // Stop any movement, hurt or attack sound on this AudioSource.
        source.Stop();

        if (deathSound != null)
            source.PlayOneShot(deathSound, deathVolume);
    }

    // Allows character sounds again and resets movement tracking at the respawn point.
    public void ResetAfterRespawn()
    {
        deathPlayed = false;
        nextHurtTime = 0f;
        accumulatedDistance = 0f;
        previousPosition = transform.position;
    }

    // Plays an ability or pickup clip through the living character's sound source.
    public void PlayAbility(AudioClip clip, float volume)
    {
        if (deathPlayed || clip == null || source == null || (health != null && health.CurrentHP <= 0f))
        {
            return;
        }

        source.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    // Plays the sound for collecting a weapon.
    public void PlayWeaponPickup()
    {
        PlayAbility(weaponPickupSound, weaponPickupVolume);
    }

    // Plays the sound for collecting a consumable.
    public void PlayConsumablePickup()
    {
        PlayAbility(consumablePickupSound, consumablePickupVolume);
    }
}