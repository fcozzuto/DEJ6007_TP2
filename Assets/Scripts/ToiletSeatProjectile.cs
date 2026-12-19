using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class ToiletSeatProjectile : MonoBehaviour
{
    [SerializeField] private Transform spinRoot;
    [SerializeField] private float spinSpeed = 720f;

    private float freezeDuration;
    private GameObject prisonPrefab;
    private bool hasHit;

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

    private void Update()
    {
        if (spinRoot != null)
        {
            spinRoot.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
            return;

        hasHit = true;
        Debug.Log("Toilet Seat hit: " + collision.collider.name, collision.collider);

        EnemyFreeze enemy = collision.collider.GetComponentInParent<EnemyFreeze>();

        if (enemy != null)
            enemy.Freeze(freezeDuration, prisonPrefab);

        Destroy(gameObject);
    }
}