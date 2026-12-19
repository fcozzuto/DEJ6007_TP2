using UnityEngine;
using UnityEngine.AI;

public enum EnemyFirePattern
{
    AimedBurst,
    RadialBurst
}

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyFreeze), typeof(HealthManager))]
public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private string monsterKey = "Squid";
    [SerializeField] private EnemyFirePattern pattern;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform[] crystalTargets;

    [SerializeField, Min(0.1f)] private float burstCooldown = 1.5f;
    [SerializeField, Min(0f)] private float damageMultiplier = 1f;

    private MonsterClass stats;
    private NavMeshAgent agent;
    private EnemyFreeze freeze;
    private HealthManager health;
    private Transform target;

    private float cooldownRemaining;
    private float shotDelayRemaining;
    private float nextPathUpdate;
    private int shotsRemaining;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        freeze = GetComponent<EnemyFreeze>();
        health = GetComponent<HealthManager>();

        if (!MonsterClass.MonsterDictionary.TryGetValue(monsterKey, out stats))
        {
            Debug.LogError("Unknown MonsterClass key: " + monsterKey, this);

            enabled = false;
            return;
        }

        agent.stoppingDistance = Mathf.Max(0.1f, stats.MonsterDetectionRange * 0.8f);
    }

    private void Start()
    {
        if (target == null)
            ChooseTarget();
    }

    public void Initialize(Transform[] targets)
    {
        crystalTargets = targets;
        ChooseTarget();
    }

    private bool IsValidTarget(Transform candidate)
    {
        if (candidate == null || !candidate.gameObject.activeInHierarchy)
        {
            return false;
        }

        HealthManager targetHealth = candidate.GetComponent<HealthManager>();

        return targetHealth == null || targetHealth.CurrentHP > 0f;
    }

    private void ChooseTarget()
    {
        target = null;
        shotsRemaining = 0;
        cooldownRemaining = 0f;
        shotDelayRemaining = 0f;
        nextPathUpdate = 0f;

        if (crystalTargets == null || crystalTargets.Length == 0)
            return;

        int start = Random.Range(0, crystalTargets.Length);

        for (int i = 0; i < crystalTargets.Length; i++)
        {
            Transform candidate = crystalTargets[(start + i) % crystalTargets.Length];

            if (IsValidTarget(candidate))
            {
                target = candidate;
                return;
            }
        }
    }

    private void Update()
    {
        if (health.CurrentHP <= 0f)
        {
            StopMoving();
            return;
        }

        // Movement and attack timers both pause here.
        if (freeze.IsFrozen)
            return;

        if (!IsValidTarget(target))
            ChooseTarget();

        if (target == null)
        {
            StopMoving();
            return;
        }

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;

        if (offset.magnitude > stats.MonsterDetectionRange)
        {
            MoveToTarget();
            return;
        }

        StopMoving();

        if (offset.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(offset), 360f * Time.deltaTime);
        }

        if (muzzle != null && projectilePrefab != null)
            UpdateAttack();
    }

    private void MoveToTarget()
    {
        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;

        if (Time.time >= nextPathUpdate)
        {
            agent.SetDestination(target.position);
            nextPathUpdate = Time.time + 0.5f;
        }
    }

    private void StopMoving()
    {
        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    private Vector3 GetAimPoint()
    {
        Collider targetCollider = target.GetComponentInChildren<Collider>();

        return targetCollider != null ? targetCollider.bounds.center : target.position + Vector3.up * 0.5f;
    }

    private void UpdateAttack()
    {
        if (pattern == EnemyFirePattern.RadialBurst)
        {
            cooldownRemaining -= Time.deltaTime;

            if (cooldownRemaining > 0f)
                return;

            int count = Mathf.Max(1, stats.BulletAmount);

            Vector3 forward = GetAimPoint() - muzzle.position;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.0001f)
                forward = transform.forward;

            for (int i = 0; i < count; i++)
            {
                Fire(Quaternion.AngleAxis(i * 360f / count, Vector3.up) * forward.normalized);
            }

            cooldownRemaining = burstCooldown;
            return;
        }

        if (shotsRemaining <= 0)
        {
            cooldownRemaining -= Time.deltaTime;

            if (cooldownRemaining > 0f)
                return;

            shotsRemaining = Mathf.Max(1, stats.BulletAmount);
            shotDelayRemaining = 0f;
        }

        shotDelayRemaining -= Time.deltaTime;

        while (shotsRemaining > 0 && shotDelayRemaining <= 0f)
        {
            Fire(GetAimPoint() - muzzle.position);
            shotsRemaining--;

            if (shotsRemaining == 0)
            {
                cooldownRemaining = burstCooldown;
                break;
            }

            shotDelayRemaining += Mathf.Max(0f, stats.BulletTimer);
        }
    }

    private void Fire(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
            direction = transform.forward;

        direction.Normalize();

        float speed = Mathf.Max(0.1f, stats.ProjectileSpeed);

        EnemyProjectile shot = Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(direction));

        float lifetime = Mathf.Max(5f, stats.MonsterDetectionRange / speed + 2f);

        shot.Initialize(gameObject, direction * speed, stats.BulletDamage * damageMultiplier, stats.UseGravity, lifetime);
    }
}