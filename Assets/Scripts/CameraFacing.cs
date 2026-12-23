using UnityEngine;

public class CameraFacing : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    // Turns the character toward the camera's horizontal facing without copying its pitch.
    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        float cameraYaw = cameraTransform.eulerAngles.y;

        transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
    }
}