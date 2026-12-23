using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LootTable
{
    [SerializeField, Range(0, 100)] private int weaponDropChance = 80;

    [SerializeField, Range(0, 100)] private int consumableDropChance = 50;

    [SerializeField] private GameObject[] weaponPickups = new GameObject[0];

    [SerializeField] private GameObject[] consumablePickups = new GameObject[0];

    private readonly List<GameObject> remainingWeapons = new List<GameObject>();

    private readonly List<GameObject> availableConsumables = new List<GameObject>();

    // Rebuilds the unique weapon pool and reusable consumable pool from the assigned prefabs.
    public void ResetForNewRun()
    {
        remainingWeapons.Clear();
        availableConsumables.Clear();

        foreach (GameObject prefab in weaponPickups)
        {
            if (prefab != null && !remainingWeapons.Contains(prefab))
                remainingWeapons.Add(prefab);
        }

        foreach (GameObject prefab in consumablePickups)
        {
            if (prefab != null && !availableConsumables.Contains(prefab))
                availableConsumables.Add(prefab);
        }
    }

    // Tries the weapon roll first, then the consumable roll, returning at most one pickup.
    public GameObject RollDrop()
    {
        // Weapons are selected without replacement.
        if (remainingWeapons.Count > 0 && Random.Range(0, 100) < weaponDropChance)
        {
            int index = Random.Range(0, remainingWeapons.Count);
            GameObject selected = remainingWeapons[index];

            remainingWeapons.RemoveAt(index);
            return selected;
        }

        // Only try a consumable if no weapon dropped; consumables stay in the pool.
        if (availableConsumables.Count > 0 && Random.Range(0, 100) < consumableDropChance)
        {
            int index = Random.Range(0, availableConsumables.Count);
            return availableConsumables[index];
        }

        return null;
    }
}