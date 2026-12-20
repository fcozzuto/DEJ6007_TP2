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

    [Header("Acid cloud settings")]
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

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        impactAudio = GetComponent<ProjectileImpactAudio>();
        hitboxes = GetComponentsInChildren<Collider>(true);
    }

    public void Initialize(float damage, float lifetime)
    {
        directDamage = Mathf.Max(0f, damage);
        expiresAt = Time.time + Mathf.Max(0f, lifetime);
        initialized = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        HandleImpact(collision.collider, point);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Enemy hurtboxes count. Pickup, water-kill and other trigger volumes do not.
        if (other.GetComponentInParent<EnemyCombat>() != null)
            HandleImpact(other, transform.position);
    }

    private void HandleImpact(Collider other, Vector3 point)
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

        if (impactMode == ProjectileImpactMode.AcidCloud && Time.time < expiresAt)
        {
            GameObject cloudObject = new GameObject("Acid Cloud");
            cloudObject.transform.position = point;
            AcidCloud cloud = cloudObject.AddComponent<AcidCloud>();
            cloud.Initialize(cloudRadius, cloudDamagePerTick, cloudTickInterval, expiresAt, cloudLoop, cloudLoopVolume);
        }

        Destroy(gameObject);
    }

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