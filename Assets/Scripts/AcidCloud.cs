using System.Collections.Generic;
using UnityEngine;

public class AcidCloud : MonoBehaviour
{
    private float radius;
    private float damagePerTick;
    private float tickInterval;
    private float expiresAt;
    private float nextTickTime;
    private bool initialized;
    private readonly HashSet<HealthManager> damagedThisTick = new HashSet<HealthManager>();

    public void Initialize(float cloudRadius, float tickDamage, float interval, float originalExpiryTime, AudioClip loopClip, float loopVolume)
    {
        radius = Mathf.Max(0.01f, cloudRadius);
        damagePerTick = Mathf.Max(0f, tickDamage);
        tickInterval = Mathf.Max(0.05f, interval);
        expiresAt = originalExpiryTime;
        nextTickTime = Time.time + tickInterval;
        initialized = true;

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

            HealthManager health = enemy.GetComponent<HealthManager>();
            if (health != null && health.CurrentHP > 0f && damagedThisTick.Add(health))
                health.InflictDamage(damagePerTick, false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}