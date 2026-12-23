using System.Collections.Generic;
using UnityEngine;

public class AcidCloud : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private LineRenderer boundary;
    [SerializeField, Min(0.01f)] private float boundaryWidth = 0.08f;

    private float radius;
    private float damagePerTick;
    private float tickInterval;
    private float expiresAt;
    private float nextTickTime;
    private bool initialized;
    private readonly HashSet<HealthManager> damagedThisTick = new HashSet<HealthManager>();

    // Sets the cloud's damage, radius and expiry time, then starts its visuals and looping sound.
    public void Initialize(float cloudRadius, float tickDamage, float interval, float originalExpiryTime, AudioClip loopClip, float loopVolume)
    {
        radius = Mathf.Max(0.01f, cloudRadius);
        damagePerTick = Mathf.Max(0f, tickDamage);
        tickInterval = Mathf.Max(0.05f, interval);
        // Impact keeps the projectile's original deadline rather than starting a fresh lifetime.
        expiresAt = originalExpiryTime;
        nextTickTime = Time.time + tickInterval;
        initialized = true;
        ConfigureVisuals();

        if (loopClip != null && Time.time < expiresAt)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = loopClip;
            source.loop = true;
            source.volume = loopVolume;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 8f;
            source.maxDistance = 40f;
            source.dopplerLevel = 0f;
            source.ignoreListenerPause = false;
            source.Play();
        }
    }

    // Scales the cloud to its damage radius and builds the circular boundary.
    private void ConfigureVisuals()
    {
        // The prefab is built with a one-unit radius.
        if (visualRoot != null)
            visualRoot.localScale = Vector3.one * radius;

        if (boundary == null)
            return;

        const int segments = 64;

        boundary.useWorldSpace = false;
        boundary.loop = true;
        boundary.alignment = LineAlignment.TransformZ;
        boundary.positionCount = segments;
        boundary.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        boundary.widthMultiplier = boundaryWidth;
        boundary.startColor = Color.white;
        boundary.endColor = Color.white;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            boundary.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f));
        }
    }

    // Applies periodic damage to living enemies in range until the cloud expires.
    private void Update()
    {
        if (!initialized)
            return;

        if (Time.time >= expiresAt)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.time < nextTickTime)
            return;

        nextTickTime = Time.time + tickInterval;
        damagedThisTick.Clear();
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, ~0, QueryTriggerInteraction.Collide);

        foreach (Collider hit in hits)
        {
            EnemyCombat enemy = hit.GetComponentInParent<EnemyCombat>();
            if (enemy == null)
                continue;

            // Multiple colliders on one enemy must not multiply this cloud's damage per tick.
            HealthManager health = enemy.GetComponent<HealthManager>();
            if (health != null && health.CurrentHP > 0f && damagedThisTick.Add(health))
                health.InflictDamage(damagePerTick, false);
        }
    }

    // Shows the cloud's damage radius when it is selected in the Scene view.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}