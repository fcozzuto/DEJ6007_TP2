using UnityEngine;

public class ToiletSeatThrower : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private GameObject heldSeatVisual;
    [SerializeField] private ToiletSeatProjectile projectilePrefab;
    [SerializeField] private GameObject prisonPrefab;
    [SerializeField] private LineRenderer trajectory;

    [Header("Throw tuning")]
    [SerializeField, Min(0.1f)] private float throwSpeed = 16f;
    [SerializeField] private float upwardAngle = 15f;
    [SerializeField, Min(1f)] private float aimDistance = 25f;
    [SerializeField] private LayerMask collisionLayers = ~0;

    public bool IsAiming { get; private set; }

    private const int PreviewSteps = 200;
    private readonly Vector3[] points = new Vector3[PreviewSteps + 1];
    private Vector3 previewSpawnPosition;
    private Vector3 previewVelocity;
    private Quaternion previewRotation;
    private bool hasPreview;

    // Finds the aim camera if needed and starts with the held seat and trajectory hidden.
    private void Awake()
    {
        if (aimCamera == null)
            aimCamera = Camera.main;

        EndAim();
    }

    // Validates the references, then shows the held seat and enables its trajectory preview.
    public bool BeginAim()
    {
        if (aimCamera == null || throwPoint == null || heldSeatVisual == null || projectilePrefab == null || prisonPrefab == null || trajectory == null)
        {
            Debug.LogWarning("Assign all ToiletSeatThrower references.", this);

            return false;
        }

        IsAiming = true;
        heldSeatVisual.SetActive(true);

        trajectory.useWorldSpace = true;
        trajectory.positionCount = 0;
        trajectory.enabled = true;

        return true;
    }

    // Hides the held seat and arc and clears the cached throw preview.
    public void EndAim()
    {
        IsAiming = false;
        hasPreview = false;

        if (heldSeatVisual != null)
            heldSeatVisual.SetActive(false);

        if (trajectory != null)
        {
            trajectory.enabled = false;
            trajectory.positionCount = 0;
        }
    }

    // Aims from the throw point toward the crosshair with the configured upward angle and speed.
    private Vector3 GetLaunchVelocity()
    {
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Vector3 aimPoint = ray.GetPoint(aimDistance);

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            aimPoint = hit.point;
        }

        Vector3 direction = aimPoint - throwPoint.position;

        if (direction.sqrMagnitude < 0.0001f)
            direction = aimCamera.transform.forward;

        direction = Quaternion.AngleAxis(-upwardAngle, aimCamera.transform.right) * direction.normalized;

        return direction * throwSpeed;
    }

    // Launches the seat using the position, rotation and velocity from the last displayed preview.
    public bool Throw(float freezeDuration)
    {
        if (!IsAiming || !hasPreview)
            return false;

        ToiletSeatProjectile projectile = Instantiate(projectilePrefab, previewSpawnPosition, previewRotation);

        projectile.Launch(previewVelocity, gameObject, freezeDuration, prisonPrefab);

        return true;
    }

    // Simulates the throw in physics-sized steps and draws the arc up to its first predicted impact.
    private void LateUpdate()
    {
        if (!IsAiming)
            return;

        SphereCollider sphere = projectilePrefab.GetComponent<SphereCollider>();

        previewVelocity = GetLaunchVelocity();
        previewRotation = Quaternion.LookRotation(previewVelocity);

        // Align the collider centre with ThrowPoint, even when the prefab pivot is offset.
        previewSpawnPosition = throwPoint.position - previewRotation * sphere.center;

        hasPreview = true;

        Vector3 position = throwPoint.position;
        Vector3 velocity = previewVelocity;
        float step = Time.fixedDeltaTime;
        float radius = sphere.radius;

        int count = 1;
        points[0] = position;

        for (int i = 0; i < PreviewSteps; i++)
        {
            // Apply gravity before movement, matching the rigidbody's fixed-step integration.
            velocity += Physics.gravity * step;

            Vector3 next = position + velocity * step;
            Vector3 delta = next - position;
            float distance = delta.magnitude;

            if (distance > 0.0001f && Physics.SphereCast(position, radius, delta / distance, out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                points[count++] = position + delta.normalized * hit.distance;

                break;
            }

            points[count++] = next;
            position = next;
        }

        trajectory.positionCount = count;

        for (int i = 0; i < count; i++)
            trajectory.SetPosition(i, points[i]);
    }

    // Clears aiming visuals when the thrower is disabled.
    private void OnDisable()
    {
        EndAim();
    }
}