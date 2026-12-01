using UnityEngine;
using UnityEngine.InputSystem;

public class BasicCameraOrbit : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.30f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        // Release the mouse to be able to interact with Unity
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        // Click to resume mouse-look after releasing the cursor
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                return;
            }
        }

        Vector2 mouseMovement = mouse.delta.ReadValue();

        transform.Rotate(
            Vector3.up,
            mouseMovement.x * mouseSensitivity,
            Space.World
        );

        transform.Rotate(
            Vector3.right,
            -mouseMovement.y * mouseSensitivity,
            Space.Self
        );
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}