using UnityEngine;

public class ProjectileImpactAudio : MonoBehaviour
{
    [SerializeField] private AudioClip impactSound;

    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

    [SerializeField, Min(0.01f)] private float minDistance = 8f;

    [SerializeField, Min(0.01f)] private float maxDistance = 40f;

    private bool hasPlayed;

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 position = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;

        PlayImpact(collision.collider, position);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayImpact(other, transform.position);
    }

    private void PlayImpact(Collider other, Vector3 position)
    {
        if (hasPlayed || impactSound == null)
            return;

        // Ignore the player and other projectiles.
        if (other.GetComponentInParent<PlayerMovement>() != null || other.GetComponentInParent<EnemyProjectile>() != null || other.gameObject.layer == gameObject.layer)
        {
            return;
        }

        // Enemy hitboxes count; unrelated trigger volumes do not.
        if (other.isTrigger && other.GetComponentInParent<EnemyCombat>() == null)
        {
            return;
        }

        hasPlayed = true;

        GameObject soundObject = new GameObject("Projectile Impact Audio");

        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = impactSound;
        source.volume = volume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = minDistance;
        source.maxDistance = Mathf.Max(minDistance + 0.01f, maxDistance);
        source.dopplerLevel = 0f;
        source.ignoreListenerPause = false;

        source.Play();

        Destroy(soundObject, impactSound.length);
    }
}