using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private GunControls weaponController;

    private string activeShootState;

    private bool isShooting = false;

    private CharacterController controller;
    private PlayerDash playerDash;
    private PlayerShield playerShield;

    private PlayerConsumables consumables;
    
    private ObjectGrabber objectGrabber;

    private float speedBoostMultiplier = 1f;
    private float speedBoostEndTime;
    public bool LockedMvt;

    // Caches movement, animation, ability and held-item components.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerAnimator = GetComponentInChildren<Animator>();

        playerDash = GetComponent<PlayerDash>();
        playerShield = GetComponent<PlayerShield>();

        consumables = GetComponent<PlayerConsumables>();

        objectGrabber = GetComponent<ObjectGrabber>();
    }

    // Handles camera-relative movement, abilities and shooting animations while movement is unlocked.
    private void Update()
    {
        if (!LockedMvt)
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (keyboard == null)
                return;

            float horizontal = 0f;
            float vertical = 0f;

            if (keyboard.wKey.isPressed) vertical += 1f;
            if (keyboard.sKey.isPressed) vertical -= 1f;
            if (keyboard.dKey.isPressed) horizontal += 1f;
            if (keyboard.aKey.isPressed) horizontal -= 1f;


            // Use only camera yaw so looking up or down does not tilt the movement plane.
            Quaternion cameraYaw = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);

            Vector3 direction = cameraYaw * new Vector3(horizontal, 0f, vertical);

            // Diagonal input should not move faster than a single direction.
            direction = Vector3.ClampMagnitude(direction, 1f);

            if (keyboard.leftShiftKey.wasPressedThisFrame)
            {
                playerDash.TryStartDash(direction);
            }

            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                playerShield.TryActivateShield();
            }

            AnimatorStateInfo currentState = playerAnimator.GetCurrentAnimatorStateInfo(0);

            // Finish only when both the animation and the burst have ended.
            if (isShooting && currentState.IsName("Base Layer." + activeShootState) &&
                currentState.normalizedTime >= 1f && !weaponController.IsBurstRunning)
            {
                isShooting = false;
                weaponController.FinishShot();
            }

            // Accept a new click only when the previous firing action is finished.
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && !isShooting && (consumables == null || !consumables.BlocksGunFire) && (objectGrabber == null || !objectGrabber.BlocksGunFire))
            {
                activeShootState = weaponController.equipedGun.ShootAnimation;

                isShooting = true;
                weaponController.BeginShot();

                playerAnimator.Play("Base Layer." + activeShootState, 0, 0f);
            }

            // Keep locomotion from replacing the active firing animation.
            if (!isShooting)
            {
                if (horizontal == 0f && vertical == 0f)
                {
                    playerAnimator.Play("Idle_Battle_SwordAndShield");
                }
                else if (vertical > 0f)
                {
                    playerAnimator.Play("MoveFWD_Battle_InPlace_SwordAndShield");
                }
                else if (vertical < 0f)
                {
                    playerAnimator.Play("MoveBWD_Battle_InPlace_SwordAndShield");
                }
                else if (horizontal > 0f)
                {
                    playerAnimator.Play("MoveRGT_Battle_InPlace_SwordAndShield");
                }
                else if (horizontal < 0f)
                {
                    playerAnimator.Play("MoveLFT_Battle_InPlace_SwordAndShield");
                }
            }

            Vector3 velocity;

            if (playerDash.IsDashing)
            {
                velocity = playerDash.Velocity;
            }
            else
            {
                float multiplier = Time.time < speedBoostEndTime ? speedBoostMultiplier : 1f;

                velocity = direction * moveSpeed * multiplier;
            }

            controller.SimpleMove(velocity);
        }
    }

    // Sets the temporary movement multiplier and the time it expires.
    public void ApplySpeedBoost(float multiplier, float duration)
    {
        speedBoostMultiplier = Mathf.Max(1f, multiplier);
        speedBoostEndTime = Time.time + Mathf.Max(0f, duration);
    }

    // Clears the movement script's firing state when an action such as death interrupts it.
    public void CancelShooting()
    {
        isShooting = false;
        activeShootState = null;
    }
}