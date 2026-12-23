using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class EnemyProjectile : MonoBehaviour
{
    private Transform owner;
    private float damage;
    private bool spent;
    private Vector3 firingPosition;
    private float crystalDamageRange;

    // Sets the shot's owner, movement, damage and expiry, and ignores the shooter's colliders.
    public void Initialize(GameObject source, Vector3 velocity, float shotDamage, bool useGravity, float lifetime, float crystalAttackRange)
    {
        owner = source.transform;
        damage = shotDamage;
        // Crystal damage eligibility uses where the shot started, even if the shooter moves.
        firingPosition = source.transform.position;
        crystalDamageRange = Mathf.Max(0f, crystalAttackRange);

        Collider ownCollider = GetComponent<Collider>();

        foreach (Collider sourceCollider in source.GetComponentsInChildren<Collider>(true))
        {
            if (sourceCollider.enabled && sourceCollider.gameObject.activeInHierarchy)
            {
                Physics.IgnoreCollision(ownCollider, sourceCollider);
            }
        }

        Rigidbody body = GetComponent<Rigidbody>();
        body.useGravity = useGravity;
        body.linearDamping = 0f;
        body.linearVelocity = velocity;

        Destroy(gameObject, lifetime);
    }

    // Handles one valid hit, respecting the player's shield and the crystal attack-range rule.
    private void OnTriggerEnter(Collider other)
    {
        if (spent)
            return;

        if (owner != null && (other.transform == owner || other.transform.IsChildOf(owner)))
        {
            return;
        }

        // Enemy shots pass through enemies and other projectiles.
        if (other.GetComponentInParent<EnemyFreeze>() != null || other.GetComponentInParent<EnemyProjectile>() != null || other.gameObject.layer == LayerMask.NameToLayer("PlayerProjectiles"))
        {
            return;
        }

        HealthManager receiver = other.GetComponentInParent<HealthManager>();

        if (receiver != null)
        {
            spent = true;

            if (receiver.GetComponent<CrystalHealthDisplay>() != null)
            {
                Vector3 offset = receiver.transform.position - firingPosition;

                // Match EnemyCombat's horizontal crystal range check.
                offset.y = 0f;

                if (offset.sqrMagnitude > crystalDamageRange * crystalDamageRange)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            PlayerShield shield = receiver.GetComponent<PlayerShield>();

            if (damage > 0f && receiver.CurrentHP > 0f)
            {
                if (shield != null && shield.IsInvulnerable)
                {
                    shield.PlayHitSound();
                }
                else
                {
                    receiver.InflictDamage(damage);
                }
            }

            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            spent = true;
            Destroy(gameObject);
        }
    }
}