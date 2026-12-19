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

    private Animator animator;
    private string currentAnimation;

    private bool attackAnimationPlaying;
    private bool deathAnimationStarted;
    private bool waitingForAttackRelease;
    private bool hitAnimationPlaying;
    private int hitAnimationStartFrame;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        freeze = GetComponent<EnemyFreeze>();
        health = GetComponent<HealthManager>();
        animator = GetComponentInChildren<Animator>();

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
        PlayAnimation(stats.IdleAnimation);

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
        waitingForAttackRelease = false;

        if (animator != null)
            animator.SetFloat("AttackSpeed", 1f);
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

        if (hitAnimationPlaying)
        {
            StopMoving();
            return;
        }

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
        // The animation has started, but its release event hasn't happened.
        if (waitingForAttackRelease)
            return;

        // Continue an aimed burst that was started by the animation event.
        if (shotsRemaining > 0)
        {
            UpdateAimedBurst(Time.deltaTime);
            return;
        }

        cooldownRemaining -= Time.deltaTime;

        // Let both the cooldown and the previous animation finish.
        if (cooldownRemaining > 0f || attackAnimationPlaying)
            return;

        PlayAttackAnimation();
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

    private void PlayAnimation(string stateName, bool restart = false)
    {
        if (animator == null || string.IsNullOrEmpty(stateName))
            return;

        // Avoid restarting a movement or idle animation every frame.
        if (!restart && currentAnimation == stateName)
            return;

        animator.Play("Base Layer." + stateName, 0, 0f);
        currentAnimation = stateName;
    }

    private void PlayAttackAnimation()
    {
        if (deathAnimationStarted || hitAnimationPlaying || freeze.IsFrozen || animator == null)
        {
            return;
        }

        waitingForAttackRelease = true;
        attackAnimationPlaying = true;

        animator.SetFloat("AttackSpeed", 1f);
        PlayAnimation(stats.ShootAnimation, true);
    }

    private void LateUpdate()
    {
        if (animator == null || deathAnimationStarted || health.CurrentHP <= 0f || freeze.IsFrozen)
        {
            return;
        }

        if (hitAnimationPlaying)
        {
            // Let the Animator evaluate the newly started reaction first.
            if (Time.frameCount == hitAnimationStartFrame)
                return;

            AnimatorStateInfo hitState = animator.GetCurrentAnimatorStateInfo(0);

            if (!hitState.IsName("Base Layer." + stats.HitAnimation) || hitState.normalizedTime < 1f)
            {
                return;
            }

            hitAnimationPlaying = false;
        }

        if (attackAnimationPlaying)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            // Let the attack animation and current burst finish.
            if (shotsRemaining > 0 || !state.IsName("Base Layer." + stats.ShootAnimation) || state.normalizedTime < 1f)
            {
                return;
            }

            attackAnimationPlaying = false;
        }

        bool moving = agent.enabled && agent.isOnNavMesh && !agent.isStopped && agent.velocity.sqrMagnitude > 0.01f;

        PlayAnimation(moving ? stats.MoveAnimation : stats.IdleAnimation);
    }

    public void PlayDeathAnimation()
    {
        if (deathAnimationStarted)
            return;

        deathAnimationStarted = true;
        hitAnimationPlaying = false;
        waitingForAttackRelease = false;
        attackAnimationPlaying = false;
        shotsRemaining = 0;

        StopMoving();

        if (agent != null)
            agent.enabled = false;

        // A frozen monster must still be able to play its death animation.
        if (animator != null)
            animator.speed = 1f;

        PlayAnimation(stats.DeathAnimation, true);
    }

    // Called by an Animation Event.
    // animationFireWindow is a duration in the original animation clip.
    public void ReleaseAttack(float animationFireWindow)
    {
        if (!waitingForAttackRelease || deathAnimationStarted || hitAnimationPlaying || health.CurrentHP <= 0f || freeze.IsFrozen)
        {
            return;
        }

        // Consume this release so it cannot fire the burst twice.
        waitingForAttackRelease = false;

        if (!IsValidTarget(target) || muzzle == null || projectilePrefab == null)
        {
            cooldownRemaining = burstCooldown;
            return;
        }

        if (pattern == EnemyFirePattern.RadialBurst)
        {
            int count = Mathf.Max(1, stats.BulletAmount);

            Vector3 forward = GetAimPoint() - muzzle.position;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.0001f)
                forward = transform.forward;

            for (int i = 0; i < count; i++)
            {
                Vector3 direction = Quaternion.AngleAxis(i * 360f / count, Vector3.up) * forward.normalized;

                Fire(direction);
            }

            cooldownRemaining = burstCooldown;
            return;
        }

        // Start BlueSlime's aimed burst.
        shotsRemaining = Mathf.Max(1, stats.BulletAmount);
        shotDelayRemaining = 0f;

        float burstDuration = (shotsRemaining - 1) * Mathf.Max(0f, stats.BulletTimer);

        // Fit the clip's firing motion to the duration of the burst.
        if (animationFireWindow > 0f && burstDuration > 0f)
        {
            animator.SetFloat("AttackSpeed", animationFireWindow / burstDuration);
        }

        // Release the first bullet immediately on the animation event.
        UpdateAimedBurst(0f);
    }

    private void UpdateAimedBurst(float elapsedTime)
    {
        shotDelayRemaining -= elapsedTime;

        while (shotsRemaining > 0 && shotDelayRemaining <= 0f)
        {
            Fire(GetAimPoint() - muzzle.position);
            shotsRemaining--;

            if (shotsRemaining == 0)
            {
                cooldownRemaining = burstCooldown;

                // Return to normal speed for the recovery motion.
                animator.SetFloat("AttackSpeed", 1f);
                break;
            }

            shotDelayRemaining += Mathf.Max(0f, stats.BulletTimer);
        }
    }
    public void PlayHitAnimation()
    {
        if (!isActiveAndEnabled || deathAnimationStarted || hitAnimationPlaying || health.CurrentHP <= 0f || freeze.IsFrozen || animator == null)
        {
            return;
        }

        string statePath = "Base Layer." + stats.HitAnimation;

        if (!animator.HasState(0, Animator.StringToHash(statePath)))
        {
            Debug.LogError("Missing hit animation state: " + statePath, this);
            return;
        }

        // Cancel the current attack completely.
        waitingForAttackRelease = false;
        attackAnimationPlaying = false;
        shotsRemaining = 0;
        shotDelayRemaining = 0f;

        // Start a fresh attack cooldown.
        cooldownRemaining = burstCooldown;

        // GetHit should play at normal speed.
        animator.SetFloat("AttackSpeed", 1f);

        StopMoving();

        hitAnimationPlaying = true;
        hitAnimationStartFrame = Time.frameCount;

        PlayAnimation(stats.HitAnimation, true);
    }
}