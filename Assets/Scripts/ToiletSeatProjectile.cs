using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class ToiletSeatProjectile : MonoBehaviour
{
    [SerializeField] private Transform spinRoot;
    [SerializeField] private float spinSpeed = 720f;

    [Header("Impact audio")]
    [SerializeField] private AudioClip freezeSound;
    [SerializeField] private AudioClip sceneryImpactSound;

    [SerializeField, Range(0f, 1f)] private float freezeVolume = 0.8f;

    [SerializeField, Range(0f, 1f)] private float sceneryImpactVolume = 0.8f;

    [SerializeField, Min(0.01f)] private float impactMinDistance = 8f;

    [SerializeField, Min(0.01f)] private float impactMaxDistance = 40f;

    private float freezeDuration;
    private GameObject prisonPrefab;
    private bool hasHit;

    // Sets up the throw and freeze effect, ignoring the owner's colliders during flight.
    public void Launch(Vector3 velocity, GameObject owner, float duration, GameObject visualPrefab)
    {
        freezeDuration = duration;
        prisonPrefab = visualPrefab;

        Collider projectileCollider = GetComponent<Collider>();

        foreach (Collider ownerCollider in owner.GetComponentsInChildren<Collider>(true))
        {
            if (ownerCollider.enabled && ownerCollider.gameObject.activeInHierarchy)
            {
                Physics.IgnoreCollision(projectileCollider, ownerCollider);
            }
        }

        Rigidbody body = GetComponent<Rigidbody>();
        body.useGravity = true;
        body.linearDamping = 0f;
        body.linearVelocity = velocity;

        Destroy(gameObject, 8f);
    }

    // Spins the visible seat without changing its flight direction or collider.
    private void Update()
    {
        if (spinRoot != null)
        {
            spinRoot.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
        }
    }

    // Freezes a living enemy on the first impact, plays the matching sound and removes the seat.
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
            return;

        hasHit = true;

        Debug.Log("Toilet Seat hit: " + collision.collider.name, collision.collider);

        EnemyFreeze enemy = collision.collider.GetComponentInParent<EnemyFreeze>();

        bool trappedEnemy = false;

        if (enemy != null && enemy.Health != null && enemy.Health.CurrentHP > 0f)
        {
            enemy.Freeze(freezeDuration, prisonPrefab);
            trappedEnemy = enemy.IsFrozen;
        }

        Vector3 impactPosition = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;

        PlayImpactSound(trappedEnemy ? freezeSound : sceneryImpactSound, impactPosition, trappedEnemy ? freezeVolume : sceneryImpactVolume);

        Destroy(gameObject);
    }

    // Plays a positional impact clip on a temporary object so the sound outlasts the seat.
    private void PlayImpactSound(AudioClip clip, Vector3 position, float volume)
    {
        if (clip == null)
            return;

        GameObject audioObject = new GameObject("Toilet Seat Impact Audio");

        audioObject.transform.position = position;

        AudioSource impactSource = audioObject.AddComponent<AudioSource>();

        impactSource.playOnAwake = false;
        impactSource.loop = false;
        impactSource.clip = clip;
        impactSource.volume = Mathf.Clamp01(volume);

        impactSource.spatialBlend = 1f;
        impactSource.rolloffMode = AudioRolloffMode.Linear;
        impactSource.minDistance = impactMinDistance;
        impactSource.maxDistance =
            Mathf.Max(impactMinDistance + 0.01f, impactMaxDistance);

        impactSource.dopplerLevel = 0f;
        impactSource.ignoreListenerPause = false;

        impactSource.Play();

        Destroy(audioObject, clip.length);
    }
}