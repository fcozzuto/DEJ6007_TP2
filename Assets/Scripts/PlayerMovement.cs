using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator playerAnimator;

    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerAnimator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (keyboard.wKey.isPressed) vertical += 1f;
        if (keyboard.sKey.isPressed) vertical -= 1f;
        if (keyboard.dKey.isPressed) horizontal += 1f;
        if (keyboard.aKey.isPressed) horizontal -= 1f;
        // if no keys are pressed, trigger the idle animation
        if (horizontal == 0f && vertical == 0f)
        {
            playerAnimator.Play("Idle_Normal_SwordAndShield");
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

        Quaternion cameraYaw =
                Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);

        Vector3 direction =
            cameraYaw * new Vector3(horizontal, 0f, vertical);

        direction = Vector3.ClampMagnitude(direction, 1f);

        controller.SimpleMove(direction * moveSpeed);
    }
}