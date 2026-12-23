using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(CharacterController))]
public class ObjectGrabber : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private GunControls weaponController;
    [SerializeField] private ToiletSeatThrower seatThrower;

    [Header("Selection")]
    [SerializeField]
    private LayerMask interactionLayers = Physics.DefaultRaycastLayers;

    [SerializeField, Min(0.1f)] private float pickupRange = 5f;

    [Header("Carrying")]
    [SerializeField, Min(0.1f)] private float holdDistance = 2f;
    [SerializeField, Min(0.1f)] private float followStrength = 12f;
    [SerializeField, Min(0.1f)] private float maximumFollowSpeed = 20f;
    [SerializeField, Min(0.1f)] private float maximumCarryError = 5f;

    [Header("Throwing")]
    [SerializeField, Min(0.1f)] private float throwSpeed = 20f;

    private CharacterController controller;
    private HealthManager health;

    private Rigidbody carriedBody;
    private Collider carriedCollider;
    private GrabbableObject carriedObject;

    private bool previousGravity;
    private bool previousIgnorePlayer;

    private int blockedGunFrame = -1;

    // Reports whether the player is currently carrying a rigidbody.
    public bool IsHolding => carriedBody != null;

    // Blocks shooting while carrying and on the frame an object is released or thrown.
    public bool BlocksGunFire => IsHolding || blockedGunFrame == Time.frameCount;

    // Finds the player, aiming and weapon components needed for carrying.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<HealthManager>();

        if (aimCamera == null)
            aimCamera = Camera.main;

        if (weaponController == null)
            weaponController = GetComponentInChildren<GunControls>(true);

        if (seatThrower == null)
            seatThrower = GetComponent<ToiletSeatThrower>();
    }

    // Handles right-button pickup and drop, left-click throwing and forced release when input is blocked.
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null || aimCamera == null || Time.timeScale <= 0f || Cursor.lockState != CursorLockMode.Locked || (health != null && health.CurrentHP <= 0f))
        {
            Release(Vector3.zero);
            return;
        }

        if (IsHolding)
        {
            if (!Mouse.current.rightButton.isPressed)
            {
                Release(Vector3.zero);
            }
            else if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Release(aimCamera.transform.forward * throwSpeed, true);
            }
            return;
        }

        // A new press is required after throwing or dropping.
        if (!Mouse.current.rightButton.wasPressedThisFrame)
            return;

        if (weaponController != null && (weaponController.IsBusy || weaponController.IsBurstRunning))
        {
            return;
        }

        if (seatThrower != null && seatThrower.IsAiming)
            return;

        TryGrab();
    }

    // Pulls the held object's centre toward the hold point, releasing it if it gets too far away.
    private void FixedUpdate()
    {
        if (!IsHolding)
            return;

        Vector3 offset = GetHoldPosition() - carriedBody.worldCenterOfMass;

        // Release an object that gets left behind or badly obstructed.
        if (offset.sqrMagnitude > maximumCarryError * maximumCarryError)
        {
            Release(Vector3.zero);
            return;
        }

        // Move through physics so the carried object can still collide with the scenery.
        carriedBody.linearVelocity = Vector3.ClampMagnitude(offset * followStrength,maximumFollowSpeed);

        carriedBody.angularVelocity = Vector3.zero;
    }

    // Builds a ray through the centre of the camera's crosshair.
    private Ray GetAimRay()
    {
        return aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    }

    // Places the carried object ahead of the player along the crosshair ray.
    private Vector3 GetHoldPosition()
    {
        Ray ray = GetAimRay();

        // Account for the third-person camera being behind the Player.
        float playerDepth = Vector3.Dot(controller.bounds.center - ray.origin, ray.direction);

        return ray.GetPoint( Mathf.Max(0.5f, playerDepth + holdDistance));
    }

    // Picks up an available object in reach and temporarily disables its gravity and player collision.
    private void TryGrab()
    {
        Ray ray = GetAimRay();

        float rayLength = Vector3.Distance(aimCamera.transform.position, controller.bounds.center ) + pickupRange;

        if (!Physics.Raycast(ray, out RaycastHit hit, rayLength, interactionLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        Rigidbody candidate = hit.rigidbody;

        if (candidate == null || candidate.isKinematic)
            return;

        GrabbableObject prop = candidate.GetComponent<GrabbableObject>();

        if (prop == null || !prop.CanBeGrabbed)
            return;

        Collider candidateCollider = candidate.GetComponent<Collider>();

        if (candidateCollider == null || candidateCollider.isTrigger)
            return;

        if (Vector3.Distance(controller.bounds.center, hit.point) > pickupRange)
            return;

        if (!prop.TryBeginCarry())
            return;

        carriedObject = prop;
        carriedBody = candidate;
        carriedCollider = candidateCollider;

        previousGravity = carriedBody.useGravity;

        previousIgnorePlayer = Physics.GetIgnoreCollision(carriedCollider, controller);

        carriedBody.useGravity = false;
        carriedBody.linearVelocity = Vector3.zero;
        carriedBody.angularVelocity = Vector3.zero;

        Physics.IgnoreCollision(carriedCollider, controller, true);

        blockedGunFrame = Time.frameCount;
    }

    // Restores the held object's physics and gives it a drop or throw velocity.
    private void Release(Vector3 velocity, bool thrown = false)
    {
        if (!IsHolding)
            return;

        if (carriedObject != null)
            carriedObject.EndCarry(thrown);

        carriedBody.useGravity = previousGravity;

        if (!carriedBody.isKinematic)
        {
            carriedBody.linearVelocity = velocity;
            carriedBody.angularVelocity = Vector3.zero;
        }

        if (carriedCollider != null && controller != null)
        {
            // Restore the original collision filter rather than assuming these colliders collided.
            Physics.IgnoreCollision(carriedCollider, controller, previousIgnorePlayer);
        }

        carriedBody = null;
        carriedCollider = null;
        carriedObject = null;

        blockedGunFrame = Time.frameCount;
    }

    // Releases any held object when the grabber is disabled.
    private void OnDisable()
    {
        Release(Vector3.zero);
    }
}