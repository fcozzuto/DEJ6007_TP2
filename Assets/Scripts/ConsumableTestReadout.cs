using UnityEngine;
using UnityEngine.InputSystem;

public class ConsumableTestReadout : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private HealthManager insideTarget;
    [SerializeField] private HealthManager outsideTarget;

    private HealthManager health;
    private CharacterController controller;

    // Caches the player's health and controller for the consumable test display.
    private void Awake()
    {
        health = GetComponent<HealthManager>();
        controller = GetComponent<CharacterController>();
    }

    // Lets H apply nonlethal damage while testing healing in the Editor.
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (health == null
            || keyboard == null
            || Cursor.lockState != CursorLockMode.Locked
            || !keyboard.hKey.wasPressedThisFrame)
        {
            return;
        }

        // Test damage that always leaves at least 1 HP.
        float damage = Mathf.Min(
            30f,
            Mathf.Max(0f, health.CurrentHP - 1f)
        );

        if (damage > 0f)
            health.InflictDamage(damage);
    }

    // Displays player HP, movement speed and the two test targets' HP in the Editor.
    private void OnGUI()
    {
        GUILayout.BeginArea(
            new Rect(12, 140, 330, 160),
            GUI.skin.box
        );

        GUILayout.Label("CONSUMABLE TEST");

        if (health != null)
        {
            GUILayout.Label(
                $"Player HP: {health.CurrentHP:0}/{health.max_HP:0}"
            );
        }

        if (controller != null)
        {
            Vector3 velocity = controller.velocity;
            float speed = new Vector2(velocity.x, velocity.z).magnitude;

            GUILayout.Label($"Movement speed: {speed:0.00}");
        }

        if (insideTarget != null)
            GUILayout.Label($"Inside enemy HP: {insideTarget.CurrentHP:0}");

        if (outsideTarget != null)
            GUILayout.Label($"Outside enemy HP: {outsideTarget.CurrentHP:0}");

        GUILayout.Label("H: take up to 30 nonlethal test damage");
        GUILayout.EndArea();
    }
#endif
}