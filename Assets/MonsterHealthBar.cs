using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBar : MonoBehaviour
{
    [Header("Fill images")]
    [SerializeField] private Image hpFill;
    
    [Header("Border images")]
    [SerializeField] private Image hpBorder;
    [Header("Health display")]
    [SerializeField, Range(0f, 1f)] private float healthFill = 1f;
    [SerializeField] private Color normalBorderColor = new Color(0.2f, 0.22f, 0.25f, 1f);


    void Update()
    {
        SetFill(hpFill, healthFill);
        hpBorder.color = normalBorderColor;
    }

    private void SetFill(Image image, float amount)
    {
        if (image == null)
            return;

        amount = Mathf.Clamp01(amount);

        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(amount, 1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        image.enabled = amount > 0f;
    }
    public void SetHealth(float current, float maximum)
    {
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }
}
