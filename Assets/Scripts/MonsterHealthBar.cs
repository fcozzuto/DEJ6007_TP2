using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBar : HealthDisplay
{
    [Header("Fill images")]
    [SerializeField] private Image hpFill;
    
    [Header("Border images")]
    [SerializeField] private Image hpBorder;
    [Header("Health display")]
    [SerializeField, Range(0f, 1f)] private float healthFill = 1f;
    [SerializeField] private Color normalBorderColor = new Color(0.2f, 0.22f, 0.25f, 1f);

    private Vector3 player_cam_position;
    public float rotation_speed;
    public float death_timer;

    private LootManager lootManager;

    private bool hasDied;
    private Canvas healthCanvas;

    // Hides the undamaged enemy's health bar and finds the scene's loot manager.
    private void Awake()
    {
        healthCanvas = GetComponent<Canvas>();
        healthCanvas.enabled = false;

        lootManager = FindFirstObjectByType<LootManager>();

        if (lootManager == null)
            Debug.LogWarning("Add one active LootManager to the scene.", this);
    }

    // Refreshes the bar and turns it toward the player's camera.
    void Update()
    {
        SetFill(hpFill, healthFill);
        hpBorder.color = normalBorderColor;

        //Turn towards player
        player_cam_position = Camera.main.transform.position;
        Vector3 player_direction = player_cam_position - transform.position;
        if (player_direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(player_direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation,targetRotation,rotation_speed * Time.deltaTime);
        }
    }

    // Resizes a bar image horizontally from a normalized health value.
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

    // Updates the health fraction and reveals the bar after the first nonlethal damage.
    public override void SetHealth(float current, float maximum)
    {
        healthFill = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;

        if (current > 0f && current < maximum)
            healthCanvas.enabled = true;
    }

    // Starts death feedback, disables hitboxes, rolls loot and removes the monster after its death delay.
    public override void Die()
    {
        if (hasDied)
            return;

        hasDied = true;

        GameObject monster = transform.parent.gameObject;

        EnemyCombat combat = monster.GetComponent<EnemyCombat>();

        if (combat != null)
            combat.PlayDeathAnimation();

        // Prevent the dying body from blocking shots or taking more hits.
        foreach (Collider collider in monster.GetComponentsInChildren<Collider>())
        {
            collider.enabled = false;
        }

        if (lootManager != null)
            lootManager.TryDrop(monster.transform.position);

        Destroy(monster, death_timer);
        gameObject.SetActive(false);
    }
}
