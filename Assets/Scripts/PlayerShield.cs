using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] private float shieldDuration = 3f;
    [SerializeField] private float shieldCooldown = 5f;
    [SerializeField] private GameObject shieldVisual;

    private float shieldEndTime;
    private float shieldReadyTime;

    public bool IsInvulnerable =>
        isActiveAndEnabled && Time.time < shieldEndTime;

    public bool IsReady =>
        isActiveAndEnabled && Time.time >= shieldReadyTime;

    public float RemainingDuration =>
        IsInvulnerable
            ? Mathf.Max(0f, shieldEndTime - Time.time)
            : 0f;

    public float CooldownFill
    {
        get
        {
            // Stay empty while the shield is active.
            if (IsInvulnerable)
                return 0f;

            return shieldCooldown > 0f
                ? Mathf.Clamp01(
                    1f - (shieldReadyTime - Time.time)
                    / shieldCooldown)
                : 1f;
        }
    }

    private void Start()
    {
        UpdateVisual();
    }

    private void Update()
    {
        UpdateVisual();
    }

    public void TryActivateShield()
    {
        if (!isActiveAndEnabled || Time.time < shieldReadyTime)
            return;

        shieldEndTime = Time.time + shieldDuration;
        shieldReadyTime = shieldEndTime + shieldCooldown;

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        bool shieldActive = IsInvulnerable;

        if (shieldVisual != null &&
            shieldVisual.activeSelf != shieldActive)
        {
            shieldVisual.SetActive(shieldActive);
        }
    }

    private void OnDisable()
    {
        shieldEndTime = 0f;
        shieldReadyTime = 0f;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }
}