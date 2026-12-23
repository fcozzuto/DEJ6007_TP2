using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConsumableSlotHUD : MonoBehaviour
{
    [SerializeField] private PlayerConsumables player;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text consumableNameLabel;

    // Subscribes to inventory changes and refreshes the consumable slot.
    private void OnEnable()
    {
        if (player != null)
            player.Changed += Refresh;

        Refresh();
    }

    // Refreshes the slot after the player's initial setup has finished.
    private void Start()
    {
        Refresh();
    }

    // Unsubscribes so an inactive HUD does not keep receiving inventory events.
    private void OnDisable()
    {
        if (player != null)
            player.Changed -= Refresh;
    }

    // Shows the held consumable's icon and name, or clears the slot when it is empty.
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

    // Converts the consumable type into the name shown above its slot.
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