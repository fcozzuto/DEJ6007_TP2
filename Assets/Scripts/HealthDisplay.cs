using UnityEngine;

public class HealthDisplay : MonoBehaviour
{

    public virtual void SetHealth(float current, float maximum)
    {
        float healthFill;
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }

    public virtual void Die() { }
}
