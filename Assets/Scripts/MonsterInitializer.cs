using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MonsterInitializer : MonoBehaviour
{
    public MonsterClass Monster;
    [Header("Spawn points")]
    [SerializeField] private GameObject portal1;
    [SerializeField] private GameObject portal2;
    [SerializeField] private GameObject portal3;
    [SerializeField] private GameObject portal4;
    [SerializeField] private GameObject portal5;
    [SerializeField] private GameObject portal6;
    private Vector3 spawn1;
    private Vector3 spawn2;
    public GameObject slimePrefab;
    public GameObject starfishPrefab;
    private int cristalTarget;
    public GameObject cristalH1;
    public GameObject cristalH2;
    public GameObject cristalH3;

    private List<GameObject> spawnPoints = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        spawnPoints.Add(portal1);
        spawnPoints.Add(portal2);
        spawnPoints.Add(portal3);
        spawnPoints.Add(portal4);
        spawnPoints.Add(portal5);
        spawnPoints.Add(portal6);


    }

    // Update is called once per frame
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.jKey.wasPressedThisFrame)
            SpawnEnemies(slimePrefab, 5);

        if (keyboard.kKey.wasPressedThisFrame)
            SpawnEnemies(starfishPrefab, 1);
    }

    private void SpawnEnemies(GameObject prefab, int count)
    {
        List<GameObject> validSpawns = spawnPoints.FindAll(point => point != null);

        List<Transform> targets = new List<Transform>();

        foreach (GameObject crystal in new[] { cristalH1, cristalH2, cristalH3 })
        {
            if (crystal != null)
                targets.Add(crystal.transform);
        }

        if (prefab == null || validSpawns.Count == 0 || targets.Count == 0)
        {
            Debug.LogWarning("Assign an enemy prefab, spawn points, and crystals.", this);

            return;
        }

        Transform[] targetArray = targets.ToArray();

        for (int i = 0; i < count; i++)
        {
            GameObject spawn = validSpawns[Random.Range(0, validSpawns.Count)];

            if (!NavMesh.SamplePosition(spawn.transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                Debug.LogWarning("No NavMesh near spawn: " + spawn.name, spawn);

                continue;
            }

            GameObject enemy = Instantiate(prefab, hit.position, spawn.transform.rotation);

            EnemyCombat combat = enemy.GetComponent<EnemyCombat>();

            if (combat != null)
                combat.Initialize(targetArray);
            else
                Debug.LogError("Enemy prefab needs EnemyCombat.", enemy);
        }
    }
}
