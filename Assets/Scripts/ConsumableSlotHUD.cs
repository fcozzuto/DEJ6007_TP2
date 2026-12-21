using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConsumableSlotHUD : MonoBehaviour
{
    [SerializeField] private PlayerConsumables player;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text consumableNameLabel;

    private void OnEnable()
    {
        if (player != null)
            player.Changed += Refresh;

        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (player != null)
            player.Changed -= Refresh;
    }

    private void Refresh()
    {
        if (player == null)
            return;

        ConsumableData item = player.CurrentItem;

        if (icon != null)
        {
            icon.sprite = item != null ? item.icon : null;
            icon.enabled = item != null && item.icon != null;
        }

        if (consumableNameLabel != null)
        {
            consumableNameLabel.text = item != null ? GetDisplayName(item.type) : "";
        }
    }

    private static string GetDisplayName(ConsumableType type)
    {
        switch (type)
        {
            case ConsumableType.Hammer:
                return "Hammer";

            case ConsumableType.Healing:
                return "Health Potion";

            case ConsumableType.SpeedBoost:
                return "Speed Potion";

            case ConsumableType.ToiletSeat:
                return "Toilet Prison";

            default:
                return "";
        }
    }
}