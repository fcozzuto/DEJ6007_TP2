using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashDistance = 3f;
    [SerializeField, Min(0.01f)] private float dashDuration = 0.25f;
    [SerializeField] private float dashCooldown = 1f;

    private Vector3 dashDirection;
    private float dashEndTime;
    private float nextDashTime;

    public bool IsDashing => isActiveAndEnabled && Time.time < dashEndTime;

    public Vector3 Velocity => dashDirection * (dashDistance / dashDuration);

    public bool IsReady => isActiveAndEnabled && !IsDashing && Time.time >= nextDashTime;

    public float CooldownFill => dashCooldown > 0f ? Mathf.Clamp01(1f - (nextDashTime - Time.time) / dashCooldown) : 1f;

    public void TryStartDash(Vector3 direction)
    {
        if (!isActiveAndEnabled ||
            IsDashing ||
            Time.time < nextDashTime)
        {
            return;
        }

        // Standing still does not start or consume a dash.
        if (direction.sqrMagnitude < 0.001f)
            return;

        dashDirection = direction.normalized;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
        if (TryGetComponent(out CharacterAudio characterAudio))
            characterAudio.PlayDash();
    }

    private void OnDisable()
    {
        dashEndTime = 0f;
        nextDashTime = 0f;
    }
}