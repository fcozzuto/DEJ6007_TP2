using UnityEngine;

public class LootManager : MonoBehaviour
{
    [SerializeField] private LootTable lootTable = new LootTable();

    [SerializeField, Min(0f)] private float dropHeight = 0.5f;

    private void Awake()
    {
        lootTable.ResetForNewRun();
    }

    public void TryDrop(Vector3 position)
    {
        GameObject prefab = lootTable.RollDrop();

        if (prefab == null)
            return;

        Instantiate(prefab, position + Vector3.up * dropHeight, Quaternion.identity);
    }
}