using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponSlotBar : MonoBehaviour
{
    [SerializeField] private GunControls weaponController;
    [SerializeField] private Image[] icons;
    [SerializeField] private TMP_Text weaponNameLabel;

    [Header("Selection highlight")]
    [SerializeField] private Image[] selectionBorders;
    [SerializeField] private Color selectionColor = Color.white;
    [SerializeField, Min(0f)] private float pulseSpeed = 1f;
    [SerializeField, Range(0f, 1f)] private float minimumAlpha = 0.35f;

    // Subscribes to weapon inventory and selection changes, then refreshes the bar.
    private void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.InventoryChanged += Refresh;
            weaponController.SelectionChanged += Refresh;
        }

        Refresh();
    }

    // Refreshes the bar after the starting weapon has been initialized.
    private void Start()
    {
        Refresh();
    }

    // Removes the inventory and selection subscriptions while the HUD is inactive.
    private void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.InventoryChanged -= Refresh;
            weaponController.SelectionChanged -= Refresh;
        }
    }

    // Updates the equipped gun's name, unlocked icons and selected-slot border.
    private void Refresh()
    {
        if (weaponController == null)
            return;

        if (weaponNameLabel != null)
            weaponNameLabel.text = weaponController.SelectedWeaponDisplayName;

        if (icons != null)
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i] != null)
                {
                    icons[i].enabled = weaponController.IsWeaponUnlocked(i);
                }
            }
        }

        if (selectionBorders != null)
        {
            for (int i = 0; i < selectionBorders.Length; i++)
            {
                if (selectionBorders[i] == null)
                    continue;

                selectionBorders[i].enabled = weaponController.IsWeaponUnlocked(i) && weaponController.SelectedWeaponIndex == i;

                selectionBorders[i].color = selectionColor;
            }
        }
    }

    // Pulses the selected weapon's border using unscaled time.
    private void Update()
    {
        if (weaponController == null || selectionBorders == null)
            return;

        int index = weaponController.SelectedWeaponIndex;

        if (index < 0 || index >= selectionBorders.Length)
            return;

        Image border = selectionBorders[index];

        if (border == null || !border.enabled)
            return;

        float wave = (Mathf.Sin(Time.unscaledTime * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;

        Color color = selectionColor;
        color.a *= Mathf.Lerp(minimumAlpha, 1f, wave);

        border.color = color;
    }
}