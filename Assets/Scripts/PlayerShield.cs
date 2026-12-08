using TMPro;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] private float shieldDuration = 3f;
    [SerializeField] private float shieldCooldown = 5f;

    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private TMP_Text shieldStatusText;

    private float shieldEndTime;
    private float shieldReadyTime;

    public bool IsInvulnerable =>
        isActiveAndEnabled && Time.time < shieldEndTime;

    private void Start()
    {
        UpdateFeedback();
    }

    private void Update()
    {
        UpdateFeedback();
    }

    public void TryActivateShield()
    {
        // This blocks activation during the shield and its cooldown.
        if (!isActiveAndEnabled || Time.time < shieldReadyTime)
            return;

        shieldEndTime = Time.time + shieldDuration;

        // Cooldown begins after the shield ends.
        shieldReadyTime = shieldEndTime + shieldCooldown;

        UpdateFeedback();
    }

    private void UpdateFeedback()
    {
        bool shieldActive = IsInvulnerable;

        if (shieldVisual != null && shieldVisual.activeSelf != shieldActive)
        {
            shieldVisual.SetActive(shieldActive);
        }

        if (shieldStatusText == null)
            return;

        if (shieldActive)
        {
            int seconds = Mathf.CeilToInt(shieldEndTime - Time.time);

            shieldStatusText.text = $"Shield: {seconds} s";
        }
        else if (Time.time < shieldReadyTime)
        {
            int seconds = Mathf.CeilToInt(shieldReadyTime - Time.time);

            shieldStatusText.text = $"Shield cooldown: {seconds} s";
        }
        else
        {
            shieldStatusText.text = "Shield ready";
        }
    }

    private void OnDisable()
    {
        shieldEndTime = 0f;
        shieldReadyTime = 0f;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        if (shieldStatusText != null)
            shieldStatusText.text = "";
    }
}