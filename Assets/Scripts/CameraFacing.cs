using UnityEngine;

public class CameraFacing : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        float cameraYaw = cameraTransform.eulerAngles.y;

        transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
    }
}