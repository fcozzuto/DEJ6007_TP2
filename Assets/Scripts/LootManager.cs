using UnityEngine;

public class LootManager : MonoBehaviour
{
    [SerializeField] private LootTable lootTable = new LootTable();

    [SerializeField, Min(0f)] private float dropHeight = 0.5f;

    // Resets the loot table for a fresh run.
    private void Awake()
    {
        lootTable.ResetForNewRun();
    }

    // Rolls one drop and spawns it slightly above the defeated enemy's position.
    public void TryDrop(Vector3 position)
    {
        GameObject prefab = lootTable.RollDrop();

        if (prefab == null)
            return;

        Instantiate(prefab, position + Vector3.up * dropHeight, Quaternion.identity);
    }
}