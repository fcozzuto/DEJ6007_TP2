using UnityEngine;
using UnityEngine.InputSystem;

public class BasicCameraOrbit : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.15f;

    private void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null || !mouse.rightButton.isPressed)
            return;

        Vector2 mouseMovement = mouse.delta.ReadValue();

        // Orbit horizontally around the player.
        transform.Rotate(
            Vector3.up,
            mouseMovement.x * mouseSensitivity,
            Space.World
        );

        // Orbit vertically around the player.
        transform.Rotate(
            Vector3.right,
            -mouseMovement.y * mouseSensitivity,
            Space.Self
        );
    }
}