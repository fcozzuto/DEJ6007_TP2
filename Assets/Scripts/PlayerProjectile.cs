using System.Collections.Generic;
using UnityEngine;

public enum ProjectileImpactMode
{
    Destroy,
    Bounce,
    Stick,
    AcidCloud
}

[RequireComponent(typeof(Rigidbody))]
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private ProjectileImpactMode impactMode;
    [SerializeField, Min(0.01f)] private float repeatHitInterval = 0.15f;

    [Header("Impact visuals")]
    [SerializeField] private GameObject impactVfxPrefab;
    [SerializeField, Min(0.1f)] private float impactVfxLifetime = 1.2f;

    [Header("Acid cloud settings")]
    [SerializeField] private AcidCloud cloudPrefab;
    [SerializeField] private LayerMask cloudGroundLayers = 1;
    [SerializeField, Min(0.1f)] private float cloudGroundSearchDistance = 30f;
    [SerializeField, Min(0.01f)] private float cloudRadius = 2f;
    [SerializeField, Min(0f)] private float cloudDamagePerTick = 4f;
    [SerializeField, Min(0.05f)] private float cloudTickInterval = 0.5f;
    [SerializeField] private AudioClip cloudLoop;
    [SerializeField, Range(0f, 1f)] private float cloudLoopVolume = 0.05f;

    private Rigidbody body;
    private ProjectileImpactAudio impactAudio;
    private Collider[] hitboxes;
    private float directDamage;
    private float expiresAt;
    private bool initialized;
    private bool endedFlight;
    private readonly Dictionary<HealthManager, float> nextDamageTimes = new Dictionary<HealthManager, float>();

    // Caches projectile physics, impact audio and all hitboxes.
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        impactAudio = GetComponent<ProjectileImpactAudio>();
        hitboxes = GetComponentsInChildren<Collider>(true);
    }

    // Stores direct-hit damage and the projectile's absolute expiry time.
    public void Initialize(float damage, float lifetime)
    {
        directDamage = Mathf.Max(0f, damage);
        expiresAt = Time.time + Mathf.Max(0f, lifetime);
        initialized = true;
    }

    // Passes a solid collision's contact point and normal to the impact handler.
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        Vector3 normal = collision.contactCount > 0 ? collision.GetContact(0).normal : Vector3.up;

        HandleImpact(collision.collider, point, normal);
    }

    // Treats an enemy hurtbox as an impact while ignoring unrelated trigger volumes.
    private void OnTriggerEnter(Collider other)
    {
        // Enemy hurtboxes count. Pickup, water-kill and other trigger volumes do not.
        if (other.GetComponentInParent<EnemyCombat>() != null)
            HandleImpact(other, transform.position, Vector3.up);
    }

    // Applies damage and feedback, then bounces, sticks, creates acid or destroys the projectile.
    private void HandleImpact(Collider other, Vector3 point, Vector3 normal)
    {
        if (!initialized || endedFlight)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null || other.GetComponentInParent<EnemyProjectile>() != null || other.gameObject.layer == LayerMask.NameToLayer("PlayerProjectiles"))
        {
            return;
        }

        bool continuesBouncing = impactMode == ProjectileImpactMode.Bounce;
        if (!continuesBouncing)
            endedFlight = true;

        PlayImpactVfx(other, point, normal);

        EnemyCombat enemy = other.GetComponentInParent<EnemyCombat>();
        if (enemy != null)
        {
            HealthManager health = enemy.GetComponent<HealthManager>();
            if (health != null && health.CurrentHP > 0f && (!nextDamageTimes.TryGetValue(health, out float nextTime) || Time.time >= nextTime))
            {
                nextDamageTimes[health] = Time.time + repeatHitInterval;
                health.InflictDamage(directDamage);
            }
        }

        if (impactAudio != null)
            impactAudio.PlayImpact(point);

        if (continuesBouncing)
            return;

        StopPhysics();

        if (impactMode == ProjectileImpactMode.Stick)
        {
            // Preserve the contact position and follow a moving/animated target.
            transform.SetParent(other.transform, true);
            return;
        }

        if (impactMode == ProjectileImpactMode.AcidCloud && Time.time < expiresAt && cloudPrefab != null && TryGetCloudGround(point, normal, out RaycastHit groundHit))
        {
            AcidCloud cloud = Instantiate(cloudPrefab, groundHit.point + groundHit.normal * 0.01f, Quaternion.FromToRotation(Vector3.up, groundHit.normal));

            cloud.Initialize(cloudRadius, cloudDamagePerTick, cloudTickInterval, expiresAt, cloudLoop, cloudLoopVolume);
        }

        Destroy(gameObject);
    }

    // Places and orients the impact effect on the contacted surface, including trigger hurtboxes.
    private void PlayImpactVfx(Collider other, Vector3 point, Vector3 normal)
    {
        if (impactVfxPrefab == null)
            return;

        // Trigger hits provide no contact point. Find the enemy's surface
        // before damage can disable its hurtbox.
        if (other.isTrigger)
        {
            Vector3 direction = body.linearVelocity.sqrMagnitude > 0.001f ? body.linearVelocity.normalized : transform.forward;

            float reach = other.bounds.size.magnitude + 1f;
            Ray ray = new Ray(transform.position - direction * reach, direction);

            normal = -direction;

            if (other.Raycast(ray, out RaycastHit hit, reach * 2f))
            {
                point = hit.point;
                normal = hit.normal;
            }
        }

        GameObject effect = Instantiate(impactVfxPrefab, point + normal * 0.05f, Quaternion.FromToRotation(Vector3.forward, normal));

        Destroy(effect, impactVfxLifetime);
    }

    // Finds the closest upward-facing floor below an acid hit, skipping characters and crystals.
    private bool TryGetCloudGround(Vector3 point, Vector3 normal, out RaycastHit groundHit)
    {
        groundHit = default;

        Vector3 origin = point + normal * 0.05f + Vector3.up * 0.1f;

        RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, cloudGroundSearchDistance, cloudGroundLayers, QueryTriggerInteraction.Ignore);

        float nearestDistance = float.PositiveInfinity;
        bool found = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.normal.y < 0.5f || hit.distance >= nearestDistance)
                continue;

            // Ignore characters and crystals when finding the floor.
            if (hit.collider.GetComponentInParent<HealthManager>() != null || hit.collider.GetComponentInParent<PlayerMovement>() != null)
                continue;

            nearestDistance = hit.distance;
            groundHit = hit;
            found = true;
        }

        return found;
    }

    // Stops the projectile and disables its colliders after its flight has ended.
    private void StopPhysics()
    {
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        body.useGravity = false;
        body.isKinematic = true;

        foreach (Collider hitbox in hitboxes)
        {
            if (hitbox != null)
                hitbox.enabled = false;
        }
    }
}