using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashDistance = 3f;
    [SerializeField, Min(0.01f)] private float dashDuration = 0.25f;
    [SerializeField] private float dashCooldown = 1f;

    private Vector3 dashDirection;
    private float dashEndTime;
    private float nextDashTime;

    // Reports whether the enabled dash is still within its movement duration.
    public bool IsDashing => isActiveAndEnabled && Time.time < dashEndTime;

    // Converts the chosen direction, distance and duration into dash velocity.
    public Vector3 Velocity => dashDirection * (dashDistance / dashDuration);

    // Reports whether a new dash can start after the current dash and cooldown.
    public bool IsReady => isActiveAndEnabled && !IsDashing && Time.time >= nextDashTime;

    // Returns the normalized cooldown progress used to fill the Dash bar.
    public float CooldownFill => dashCooldown > 0f ? Mathf.Clamp01(1f - (nextDashTime - Time.time) / dashCooldown) : 1f;

    // Starts a ready dash in the movement direction; standing still does not consume it.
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
        // The dash duration is included in its cooldown, which starts immediately.
        nextDashTime = Time.time + dashCooldown;
        if (TryGetComponent(out CharacterAudio characterAudio))
            characterAudio.PlayDash();
    }

    // Clears the active dash and its cooldown when the component is disabled.
    private void OnDisable()
    {
        dashEndTime = 0f;
        nextDashTime = 0f;
    }
}