using UnityEngine;
using UnityEngine.UI;

public class CrystalsHUD : MonoBehaviour
{
    [System.Serializable]
    private class CrystalBar
    {
        public HealthManager crystal;
        public Image fill;
    }

    [SerializeField] private CrystalBar[] bars = new CrystalBar[3];

    // Updates each crystal bar from its current HP, leaving destroyed or missing crystals empty.
    private void LateUpdate()
    {
        foreach (CrystalBar bar in bars)
        {
            if (bar == null || bar.fill == null)
                continue;

            float amount = 0f;

            if (bar.crystal != null && bar.crystal.max_HP > 0f)
            {
                amount = Mathf.Clamp01(bar.crystal.CurrentHP / bar.crystal.max_HP);
            }

            RectTransform rect = bar.fill.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(amount, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            bar.fill.enabled = amount > 0f;
        }
    }
}