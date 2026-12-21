using UnityEngine;
using UnityEngine.InputSystem;

public class BasicCameraOrbit : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.30f;
    public bool MouseOnScreen;
    public bool LockedRotation;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        // Release the mouse to be able to interact with Unity
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            MouseOnScreen = true;
            LockedRotation = true;
        }

        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (!MouseOnScreen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (!LockedRotation)
        {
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
    }

    //private void OnDisable()
    //{
    //    Cursor.lockState = CursorLockMode.None;
    //    Cursor.visible = true;
    //}
}