using UnityEngine;
using UnityEngine.AI;

public class EnemyFreeze : MonoBehaviour
{
    [SerializeField] private Transform prisonAnchor;

    public HealthManager Health { get; private set; }
    public bool IsFrozen { get; private set; }

    private NavMeshAgent agent;
    private Animator animator;

    private float freezeEndTime;
    private float previousAnimatorSpeed;

    private bool agentWasPaused;
    private bool previousStopped;
    private bool previousUpdateRotation;

    private GameObject prisonVisual;

    private void Awake()
    {
        Health = GetComponent<HealthManager>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    public void Freeze(float duration, GameObject visualPrefab)
    {
        if (Health == null || Health.CurrentHP <= 0f)
            return;

        if (!IsFrozen)
        {
            IsFrozen = true;

            agentWasPaused = agent != null && agent.enabled && agent.isOnNavMesh;

            if (agentWasPaused)
            {
                previousStopped = agent.isStopped;
                previousUpdateRotation = agent.updateRotation;

                agent.isStopped = true;
                agent.updateRotation = false;
            }

            if (animator != null)
            {
                previousAnimatorSpeed = animator.speed;
                animator.speed = 0f;
            }
        }

        freezeEndTime = Time.time + duration;

        if (prisonVisual == null && visualPrefab != null)
        {
            Transform anchor = prisonAnchor != null ? prisonAnchor : transform;

            prisonVisual = Instantiate(visualPrefab, anchor, false);
            prisonVisual.transform.localPosition = Vector3.zero;
            prisonVisual.transform.localRotation = Quaternion.identity;
        }
    }

    private void Update()
    {
        if (IsFrozen && (Time.time >= freezeEndTime || Health == null || Health.CurrentHP <= 0f))
        {
            EndFreeze();
        }
    }

    private void EndFreeze()
    {
        if (!IsFrozen)
            return;

        IsFrozen = false;

        if (agentWasPaused && agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = Health == null || Health.CurrentHP <= 0f || previousStopped;
            agent.updateRotation = previousUpdateRotation;
        }

        agentWasPaused = false;

        if (animator != null)
            animator.speed = previousAnimatorSpeed;

        if (prisonVisual != null)
            Destroy(prisonVisual);
    }

    private void OnDisable()
    {
        EndFreeze();
    }
}