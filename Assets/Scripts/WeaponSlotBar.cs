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

    private void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.InventoryChanged += Refresh;
            weaponController.SelectionChanged += Refresh;
        }

        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.InventoryChanged -= Refresh;
            weaponController.SelectionChanged -= Refresh;
        }
    }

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