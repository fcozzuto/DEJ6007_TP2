using UnityEngine;

public class HealthDisplay : MonoBehaviour
{

    // Base health-display entry point; HUD subclasses override it to update their visuals.
    public virtual void SetHealth(float current, float maximum)
    {
        float healthFill;
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }

    // Death hook for subclasses; the base display has no death behaviour.
    public virtual void Die() { }
}
