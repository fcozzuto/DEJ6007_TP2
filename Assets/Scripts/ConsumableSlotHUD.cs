using UnityEngine;
using UnityEngine.UI;

public class ConsumableSlotHUD : MonoBehaviour
{
    [SerializeField] private PlayerConsumables player;
    [SerializeField] private Image icon;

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
        if (player == null || icon == null)
            return;

        ConsumableData item = player.CurrentItem;

        icon.sprite = item != null ? item.icon : null;
        icon.enabled = item != null && item.icon != null;
    }
}