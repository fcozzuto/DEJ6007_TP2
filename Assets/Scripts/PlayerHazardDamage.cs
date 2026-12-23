using UnityEngine;

[RequireComponent(typeof(HealthManager), typeof(CharacterController))]
public class PlayerHazardDamage : MonoBehaviour
{
    [SerializeField, Min(0.05f)] private float contactInterval = 1f;

    [Header("Water splash audio")]
    [SerializeField] private AudioClip waterSplashSound;
    [SerializeField, Range(0f, 1f)] private float waterSplashVolume = 0.8f;

    private HealthManager health;
    private PlayerShield shield;
    private int waterLayer;

    private float nextContactTime;
    private int lastWaterKillFrame = -1;

    // Caches player health, shield and the layer used by water kill zones.
    private void Awake()
    {
        health = GetComponent<HealthManager>();
        shield = GetComponent<PlayerShield>();
        waterLayer = LayerMask.NameToLayer("Water");
    }

    // Checks hazards as soon as the player enters them.
    private void OnTriggerEnter(Collider other)
    {
        HandleHazard(other);
    }

    // Checks continued contact so enemies can hurt again after the contact interval.
    private void OnTriggerStay(Collider other)
    {
        HandleHazard(other);
    }

    // Kills on water contact or applies timed enemy contact damage when the player is unshielded.
    private void HandleHazard(Collider other)
    {
        if (health.CurrentHP <= 0f)
            return;

        // Water bypasses Shield and the contact timer.
        if (other.gameObject.layer == waterLayer)
        {
            // Avoid duplicate deaths from callbacks during respawning.
            if (lastWaterKillFrame == Time.frameCount)
                return;

            lastWaterKillFrame = Time.frameCount;
            nextContactTime = Time.time + contactInterval;

            OneShotSfx.Play(waterSplashSound, transform.position, waterSplashVolume, is2D: true);

            health.InflictDamage(health.CurrentHP);
            return;
        }

        if (Time.time < nextContactTime || (shield != null && shield.IsInvulnerable))
        {
            return;
        }

        EnemyCombat enemy = other.GetComponentInParent<EnemyCombat>();

        if (enemy == null)
            return;

        float damage = enemy.ContactDamage;

        if (damage <= 0f)
            return;

        nextContactTime = Time.time + contactInterval;
        health.InflictDamage(damage);
    }
}