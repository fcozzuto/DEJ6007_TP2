using UnityEngine;
using UnityEngine.AI;

public enum EnemyFirePattern
{
    AimedBurst,
    RadialBurst
}

public enum EnemyMovementStyle
{
    ChasePlayer,
    KeepDistance
}

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyFreeze), typeof(HealthManager))]
public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private string monsterKey = "Squid";
    [SerializeField] private EnemyFirePattern pattern;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform[] crystalTargets;
    [SerializeField, Min(0.1f)] private float targetCheckInterval = 1f;
    [SerializeField, Min(0f)] private float playerPriorityRange = 10f;

    [Header("Player movement reaction")]
    [SerializeField] private EnemyMovementStyle movementStyle;
    [SerializeField, Min(0.1f)] private float playerMovementRange = 10f;
    [SerializeField, Min(0f)] private float chaseStoppingDistance = 0.6f;
    [SerializeField, Min(0.1f)] private float retreatStepDistance = 3f;

    private float crystalStoppingDistance;
    private bool reactingToPlayer;

    private Transform player;
    private Transform shootTarget;

    private float nextTargetCheck;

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

    private Rigidbody physicsBody;
    private Collider movementCollider;
    private int grabbableMask;
    private bool blockedByObject;

    // Returns this living enemy's contact damage, including its damage multiplier.
    public float ContactDamage => stats != null && health != null && health.CurrentHP > 0f ? Mathf.Max(0f, stats.BulletDamage * damageMultiplier) : 0f;

    // Loads the monster stats, finds the player and sets up navigation and combat references.
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        physicsBody = GetComponent<Rigidbody>();
        grabbableMask = LayerMask.GetMask("GrabbableObjects");

        foreach (Collider candidate in GetComponentsInChildren<Collider>())
        {
            if (candidate.enabled && !candidate.isTrigger)
            {
                movementCollider = candidate;
                break;
            }
        }

        freeze = GetComponent<EnemyFreeze>();
        health = GetComponent<HealthManager>();
        animator = GetComponentInChildren<Animator>();
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogError("No active object tagged Player was found.", this);

        if (!MonsterClass.MonsterDictionary.TryGetValue(monsterKey, out stats))
        {
            Debug.LogError("Unknown MonsterClass key: " + monsterKey, this);

            enabled = false;
            return;
        }

        crystalStoppingDistance = Mathf.Max(0.1f, stats.MonsterDetectionRange * 0.8f);

        agent.stoppingDistance = crystalStoppingDistance;
        cooldownRemaining = burstCooldown;
    }

    // Starts the idle animation and chooses a crystal if none has been assigned yet.
    private void Start()
    {
        PlayAnimation(stats.IdleAnimation);

        if (target == null)
            ChooseTarget();
    }

    // Receives the scene's crystal targets from the spawner and chooses a destination.
    public void Initialize(Transform[] targets)
    {
        crystalTargets = targets;
        ChooseTarget();
    }

    // Checks that a target still exists, is active and has HP remaining if it uses health.
    private bool IsValidTarget(Transform candidate)
    {
        if (candidate == null || !candidate.gameObject.activeInHierarchy)
        {
            return false;
        }

        HealthManager targetHealth = candidate.GetComponent<HealthManager>();

        return targetHealth == null || targetHealth.CurrentHP > 0f;
    }

    // Selects the intact crystal with the shortest complete NavMesh route from this enemy.
    private void ChooseTarget()
    {
        nextTargetCheck = Time.time + targetCheckInterval;

        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        Transform closestCrystal = null;
        float shortestDistance = Mathf.Infinity;

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (crystalTargets != null)
        {
            foreach (Transform crystal in crystalTargets)
            {
                if (!IsValidTarget(crystal))
                    continue;

                // Find nearby NavMesh automatically.
                if (!NavMesh.SamplePosition(crystal.position, out NavMeshHit hit, 2f, filter))
                {
                    continue;
                }

                NavMeshPath path = new NavMeshPath();

                if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
                {
                    continue;
                }

                // Measure the walking route instead of straight-line distance across water or gaps.
                float distance = 0f;
                Vector3[] corners = path.corners;

                for (int i = 1; i < corners.Length; i++)
                {
                    distance += Vector3.Distance(corners[i - 1], corners[i]);
                }

                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    closestCrystal = crystal;
                }
            }
        }

        // Keep the current attack and timers if the target hasn't changed.
        if (closestCrystal == target)
            return;

        target = closestCrystal;

        // Cancel an attack aimed at the previous crystal.
        waitingForAttackRelease = false;
        attackAnimationPlaying = false;
        shotsRemaining = 0;
        shotDelayRemaining = 0f;

        nextPathUpdate = 0f;

        if (animator != null)
            animator.SetFloat("AttackSpeed", 1f);
    }

    // Coordinates crystal travel, reactions to the nearby player, obstacles and attack timing.
    private void Update()
    {
        if (health.CurrentHP <= 0f || freeze.IsFrozen || hitAnimationPlaying)
        {
            StopMoving();
            return;
        }

        if (!IsValidTarget(target) || (!attackAnimationPlaying && Time.time >= nextTargetCheck))
            ChooseTarget();

        if (!IsValidTarget(target))
        {
            StopMoving();
            return;
        }

        blockedByObject = CheckForBlockingObjects();

        // Stay stopped until this attack finishes.
        if (attackAnimationPlaying)
        {
            StopMoving();

            if (!IsValidTarget(shootTarget))
            {
                waitingForAttackRelease = false;
                attackAnimationPlaying = false;
                shotsRemaining = 0;
                shotDelayRemaining = 0f;
                cooldownRemaining = burstCooldown;

                if (animator != null)
                    animator.SetFloat("AttackSpeed", 1f);

                return;
            }

            FaceShootTarget();
            UpdateAttack();
            return;
        }

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;

        bool nearCrystal = offset.magnitude <= stats.MonsterDetectionRange;
        cooldownRemaining -= Time.deltaTime;

        if (cooldownRemaining <= 0f && muzzle != null && projectilePrefab != null)
        {
            bool playerNearby = IsValidTarget(player) && Vector3.Distance(transform.position, player.position) <= playerPriorityRange;

            // Travelling: shoot the player.
            // At the crystal: favour the crystal unless the player is nearby.
            shootTarget = nearCrystal && !playerNearby ? target : player;

            if (IsValidTarget(shootTarget))
            {
                StopMoving();

                if (FaceShootTarget())
                    PlayAttackAnimation();

                return;
            }
        }

        if (HandlePlayerMovement())
            return;

        if (nearCrystal)
            StopMoving();
        else
            MoveToTarget();
    }

    // Moves toward the chosen crystal, refreshing the destination at a short interval.
    private void MoveToTarget()
    {
        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        agent.stoppingDistance = crystalStoppingDistance;
        agent.isStopped = blockedByObject;

        if (Time.time >= nextPathUpdate)
        {
            agent.SetDestination(target.position);
            nextPathUpdate = Time.time + 0.5f;
        }
    }

    // Pauses the NavMeshAgent when it is enabled and placed on a NavMesh.
    private void StopMoving()
    {
        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    // Aims at the shooting target's collider centre, with a fallback for targets without one.
    private Vector3 GetAimPoint()
    {
        if (shootTarget == null)
            return transform.position + transform.forward;

        Collider targetCollider = shootTarget.GetComponentInChildren<Collider>();

        return targetCollider != null ? targetCollider.bounds.center : shootTarget.position + Vector3.up * 0.5f;
    }

    // Advances an aimed burst after the animation has released its first shot.
    private void UpdateAttack()
    {
        if (waitingForAttackRelease)
            return;

        if (shotsRemaining > 0)
            UpdateAimedBurst(Time.deltaTime);
    }

    // Creates a projectile with this enemy as its owner and enough lifetime to reach the target.
    private void Fire(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
            direction = transform.forward;

        direction.Normalize();

        float speed = Mathf.Max(0.1f, stats.ProjectileSpeed);

        EnemyProjectile shot = Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(direction));

        float distanceToTarget = Vector3.Distance(muzzle.position, GetAimPoint());

        float lifetime = Mathf.Max(5f, distanceToTarget / speed + 2f);

        shot.Initialize(gameObject, direction * speed, stats.BulletDamage * damageMultiplier, stats.UseGravity, lifetime, stats.MonsterDetectionRange);
    }

    // Changes the animation state without restarting the same looping state every frame.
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

    // Starts an attack animation and waits for its release event before firing.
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

    // Returns to movement or idle after the hit reaction or attack has finished.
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

    // Cancels combat, disables navigation and plays the death animation once.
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

    // Animation event: releases the radial ring or starts the aimed burst at the firing pose.
    // The fire-window parameter is the duration of the firing section in the original clip.
    public void ReleaseAttack(float animationFireWindow)
    {
        if (!waitingForAttackRelease || deathAnimationStarted || hitAnimationPlaying || health.CurrentHP <= 0f || freeze.IsFrozen)
        {
            return;
        }

        // Consume this release so it cannot fire the burst twice.
        waitingForAttackRelease = false;

        if (!IsValidTarget(shootTarget) || muzzle == null || projectilePrefab == null)
        {
            cooldownRemaining = burstCooldown;
            return;
        }

        if (TryGetComponent(out CharacterAudio characterAudio))
            characterAudio.PlayAttack();

        if (pattern == EnemyFirePattern.RadialBurst)
        {
            int count = Mathf.Max(1, stats.BulletAmount);

            Vector3 forward = GetAimPoint() - muzzle.position;

            if (forward.sqrMagnitude < 0.0001f)
                forward = transform.forward;

            // Rotate the aimed direction around the vertical axis to form StarFish's ring.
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

    // Releases due shots and starts the attack cooldown when the aimed burst ends.
    private void UpdateAimedBurst(float elapsedTime)
    {
        shotDelayRemaining -= elapsedTime;

        // Catch up overdue shots in the same frame rather than stretching the burst.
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
    // Interrupts the current attack, stops movement and starts a hit reaction at normal speed.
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

    // Turns toward the shooting target and reports when the enemy is close enough to facing it.
    private bool FaceShootTarget()
    {
        Vector3 direction = GetAimPoint() - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return true;

        Quaternion desiredRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, 360f * Time.deltaTime);

        return Quaternion.Angle(transform.rotation, desiredRotation) <= 10f;
    }

    // Chases or retreats from a nearby player, otherwise lets crystal travel continue.
    private bool HandlePlayerMovement()
    {
        if (!agent.enabled || !agent.isOnNavMesh)
            return false;

        float distanceToPlayer = IsValidTarget(player) ? Vector3.Distance(transform.position, player.position) : Mathf.Infinity;

        // A small buffer prevents rapid switching at the range boundary.
        float reactionRange = playerMovementRange + (reactingToPlayer ? 1f : 0f);

        if (distanceToPlayer > reactionRange)
        {
            if (reactingToPlayer)
                nextPathUpdate = 0f;

            reactingToPlayer = false;
            return false;
        }

        if (!reactingToPlayer)
        {
            reactingToPlayer = true;
            nextPathUpdate = 0f;
        }

        if (Time.time < nextPathUpdate)
        {
            if (agent.hasPath)
                agent.isStopped = blockedByObject;

            return true;
        }

        nextPathUpdate = Time.time + 0.5f;

        if (movementStyle == EnemyMovementStyle.ChasePlayer)
        {
            if (!TryMoveToPosition(player.position, chaseStoppingDistance, false))
            {
                StopMoving();
            }

            return true;
        }

        Vector3 away = transform.position - player.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
            away = -transform.forward;

        away.Normalize();

        // Try directly away, then two alternative directions.
        foreach (float angle in new[] { 0f, 60f, -60f })
        {
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * away;

            Vector3 destination = transform.position + direction * retreatStepDistance;

            if (TryMoveToPosition(destination, 0.2f, true))
                return true;
        }

        // No suitable retreat route: stay here and keep attacking.
        StopMoving();
        return true;
    }

    // Accepts a reachable NavMesh destination, with extra checks for sensible retreat routes.
    private bool TryMoveToPosition(Vector3 destination, float stoppingDistance, bool retreat)
    {
        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (!NavMesh.SamplePosition(destination, out NavMeshHit hit, 1f, filter))
        {
            return false;
        }

        if (retreat)
        {
            float currentDistance = Vector3.Distance(transform.position, player.position);

            float destinationDistance = Vector3.Distance(hit.position, player.position);

            if (destinationDistance <= currentDistance + 0.25f)
                return false;
        }

        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
        {
            return false;
        }

        if (retreat)
        {
            float length = 0f;
            Vector3[] corners = path.corners;

            for (int i = 1; i < corners.Length; i++)
                length += Vector3.Distance(corners[i - 1], corners[i]);

            // Reject a long detour to a retreat point across a gap.
            if (length > retreatStepDistance * 2f)
                return false;
        }

        agent.stoppingDistance = stoppingDistance;

        if (!agent.SetPath(path))
            return false;

        agent.isStopped = blockedByObject;
        return true;
    }

    // Checks overlapping props and the next movement step for barrels blocking the enemy.
    private bool CheckForBlockingObjects()
    {
        if (physicsBody == null || movementCollider == null || !agent.enabled || !agent.isOnNavMesh)
        {
            return false;
        }

        Vector3 direction = agent.hasPath ? agent.steeringTarget - transform.position : Vector3.zero;

        direction.y = 0f;
        direction.Normalize();

        bool blocked = false;
        Bounds bounds = movementCollider.bounds;

        // Handle a prop dropped into an enemy's existing position.
        foreach (Collider other in Physics.OverlapBox(bounds.center, bounds.extents + Vector3.one * 0.02f, Quaternion.identity, grabbableMask, QueryTriggerInteraction.Ignore))
        {
            if (Physics.ComputePenetration(movementCollider, movementCollider.transform.position, movementCollider.transform.rotation, other, other.transform.position, other.transform.rotation, out _, out _))
            {
                blocked |= ContactBlockingObject(other, direction);
            }
        }

        if (direction.sqrMagnitude < 0.001f)
            return blocked;

        // Check the next movement before letting the Agent advance.
        float distance = 0.03f + agent.speed * Time.deltaTime;

        foreach (RaycastHit hit in physicsBody.SweepTestAll(direction, distance, QueryTriggerInteraction.Ignore))
        {
            blocked |= ContactBlockingObject(hit.collider, direction);
        }

        return blocked;
    }

    // Damages a blocking prop and reports whether it still obstructs movement.
    private bool ContactBlockingObject(Collider other, Vector3 direction)
    {
        GrabbableObject prop = other.GetComponentInParent<GrabbableObject>();

        if (prop == null || !prop.IsObstacle)
            return false;

        // A prop behind the enemy must not prevent walking away.
        if (direction.sqrMagnitude > 0.001f &&
            Vector3.Dot(other.bounds.center - movementCollider.bounds.center, direction) < 0f)
        {
            return false;
        }

        prop.TakeContactDamage(this);

        return prop.IsObstacle;
    }
}