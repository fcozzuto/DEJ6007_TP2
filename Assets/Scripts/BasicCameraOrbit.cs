using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BasicCameraOrbit : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 0.30f;
    public bool MouseOnScreen;
    public bool LockedRotation;
    private ScreenManager screenManager;
    public GameObject screenManagerObject;
    // Finds the screen manager used to open and close Pause.
    private void Start()
    {
        screenManager = screenManagerObject.GetComponent<ScreenManager>();
    }

    // Handles Esc, cursor visibility and mouse rotation while the camera controls are unlocked.
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        // Toggle between gameplay and the Pause menu.
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            screenManager.TogglePause();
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