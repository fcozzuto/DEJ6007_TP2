using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class MonsterInitializer : MonoBehaviour
{
    private const int WaveCount = 5;
    [SerializeField, Range(1, WaveCount)] private int wavesToPlay = WaveCount;

    [Header("Wave HUD")]
    [SerializeField] private WaveHUD waveHUD;

    [Header("Wave reinforcements")]
    [SerializeField, Min(1)] private int batchesPerWave = 2;
    [SerializeField, Min(0f)] private float batchDelay = 3f;

    [System.Serializable]
    private class WaveSettings
    {
        [Min(0)] public int blueSlimes;
        [Min(0)] public int starfish;
    }

    [Header("Spawn points")]
    [SerializeField] private GameObject portal1;
    [SerializeField] private GameObject portal2;
    [SerializeField] private GameObject portal3;
    [SerializeField] private GameObject portal4;
    [SerializeField] private GameObject portal5;
    [SerializeField] private GameObject portal6;

    [Header("Enemy prefabs")]
    public GameObject slimePrefab;
    public GameObject starfishPrefab;

    [Header("Crystal targets")]
    public GameObject cristalH1;
    public GameObject cristalH2;
    public GameObject cristalH3;

    [Header("Five waves")]
    [SerializeField] private WaveSettings[] waves =
    {
        new WaveSettings { blueSlimes = 2, starfish = 0 },
        new WaveSettings { blueSlimes = 2, starfish = 1 },
        new WaveSettings { blueSlimes = 3, starfish = 1 },
        new WaveSettings { blueSlimes = 3, starfish = 2 },
        new WaveSettings { blueSlimes = 4, starfish = 2 }
    };
    [SerializeField] private int WavePreparationTimer = 60;
    private readonly List<GameObject> spawnPoints = new List<GameObject>();

    private readonly List<HealthManager> currentEnemies = new List<HealthManager>();

    private Transform[] crystalTargets;
    private ScreenManager screenManager;
    public GameObject screenManagerObject;


    // Runs wave preparation, reinforcement batches and wave completion until victory or defeat.
    private IEnumerator Start()
    {
        screenManager = screenManagerObject.GetComponent<ScreenManager>();

        // Let the existing scene objects finish initializing.
        yield return null;

        if (!PrepareWaves())
            yield break;

        for (int waveIndex = 0; waveIndex < wavesToPlay; waveIndex++)
        {
            
            
            if (CheckForDefeat())
                yield break;
            
            WaveSettings wave = waves[waveIndex];
            int waveNumber = waveIndex + 1;

            if (waveHUD != null)
                waveHUD.ShowWave(waveNumber, wavesToPlay);

            currentEnemies.Clear();
            // Wait for gameplay to resume before starting the preparation countdown.
            yield return new WaitUntil(() => Time.timeScale > 0f);

            int waveTimer = Mathf.Max(0, WavePreparationTimer);

            while (waveTimer > 0)
            {
                if (waveHUD != null)
                    waveHUD.ShowWaveTimer(waveTimer);

                yield return new WaitForSeconds(1f);
                waveTimer--;
            }

            if (waveHUD != null)
                waveHUD.ShowWaveTimer(0);

            for (int batchIndex = 0; batchIndex < batchesPerWave; batchIndex++)
            {
                // Wait before spawning each reinforcement batch.
                if (batchIndex > 0)
                {
                    float remaining = batchDelay;

                    while (remaining > 0f)
                    {
                        if (CheckForDefeat())
                            yield break;

                        remaining -= Time.deltaTime;
                        yield return null;
                    }
                }

                if (CheckForDefeat())
                    yield break;

                if (!SpawnWave(wave, waveNumber))
                    yield break;

                Debug.Log($"Wave {waveNumber}/{WaveCount}, " + $"batch {batchIndex + 1}/{batchesPerWave}: " + $"{wave.blueSlimes} BlueSlime, {wave.starfish} StarFish.",this);

                // Let the newly spawned enemies initialize their HP.
                yield return null;
            }

            // Wait for the wave to end, checking defeat every frame.
            while (true)
            {
                // Check defeat before deciding whether the wave was cleared.
                if (CheckForDefeat())
                    yield break;

                bool enemiesAlive = currentEnemies.Exists(enemy => enemy != null && enemy.CurrentHP > 0f);

                if (!enemiesAlive)
                    break;

                yield return null;
            }

            Debug.Log($"Wave {waveNumber}/{WaveCount} cleared.", this);
        }

        Debug.Log($"All {wavesToPlay} waves cleared!", this);

        if (waveHUD != null)
            waveHUD.HideAnnouncement();

        // Defeat is checked before wave completion so it takes priority over Victory.
        screenManager.changeMenuPage("Victory");
        screenManager.previousMenuPage = "Victory";
    }

    // Shows Defeat when no crystal has HP remaining and tells the wave routine to stop.
    private bool CheckForDefeat()
    {
        foreach (Transform crystal in crystalTargets)
        {
            if (crystal == null)
                continue;

            HealthManager health = crystal.GetComponent<HealthManager>();

            // One surviving crystal means the game continues.
            if (health != null && health.CurrentHP > 0f)
                return false;
        }

        Debug.Log("All crystals destroyed. Game Over!", this);

        if (waveHUD != null)
            waveHUD.HideAnnouncement();

        screenManager.previousMenuPage = "Defeat";
        screenManager.changeMenuPage("Defeat");

        return true;
    }

    // Collects unique portals and active crystals, then validates prefabs and all five wave settings.
    private bool PrepareWaves()
    {
        spawnPoints.Clear();

        foreach (GameObject portal in new[] { portal1, portal2, portal3, portal4, portal5, portal6 })
        {
            // Ignore empty fields and duplicate portal assignments.
            if (portal != null && !spawnPoints.Contains(portal))
                spawnPoints.Add(portal);
        }

        List<Transform> targets = new List<Transform>();

        foreach (GameObject crystal in new[] { cristalH1, cristalH2, cristalH3 })
        {
            if (crystal != null && crystal.activeInHierarchy)
                targets.Add(crystal.transform);
        }

        crystalTargets = targets.ToArray();

        if (spawnPoints.Count == 0 || crystalTargets.Length == 0)
        {
            Debug.LogError("Assign at least one portal and one active crystal.", this);
            return false;
        }

        if (!IsValidEnemyPrefab(slimePrefab) ||
            !IsValidEnemyPrefab(starfishPrefab))
        {
            Debug.LogError("Assign active BlueSlime and StarFish prefabs. Each needs enabled HealthManager, EnemyCombat, and NavMeshAgent components, with Max HP greater than zero.", this);
            return false;
        }

        if (waves == null || waves.Length != WaveCount)
        {
            Debug.LogError("Set the Waves array Size to 5.", this);
            return false;
        }

        for (int i = 0; i < waves.Length; i++)
        {
            WaveSettings wave = waves[i];

            if (wave == null)
            {
                Debug.LogError($"Wave {i + 1} has no settings.", this);
                return false;
            }

            int total = wave.blueSlimes + wave.starfish;

            if (wave.blueSlimes < 0 || wave.starfish < 0 || total < 1 || total > spawnPoints.Count)
            {
                Debug.LogError($"Wave {i + 1}: use nonnegative counts with a " + $"combined total from 1 to {spawnPoints.Count}.", this);
                return false;
            }
        }

        return true;
    }

    // Checks that an active enemy prefab has usable health, combat and navigation components.
    private bool IsValidEnemyPrefab(GameObject prefab)
    {
        if (prefab == null || !prefab.activeSelf)
            return false;

        HealthManager health = prefab.GetComponent<HealthManager>();
        EnemyCombat combat = prefab.GetComponent<EnemyCombat>();
        NavMeshAgent agent = prefab.GetComponent<NavMeshAgent>();

        return health != null && health.enabled && health.max_HP > 0f && combat != null && combat.enabled && agent != null && agent.enabled;
    }

    // Spawns one batch at distinct randomized portals after checking all of its NavMesh positions.
    private bool SpawnWave(WaveSettings wave, int waveNumber)
    {
        List<GameObject> availablePortals = new List<GameObject>(spawnPoints);

        // Shuffle the portals so each enemy gets a different one.
        for (int i = availablePortals.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            GameObject temporary = availablePortals[i];
            availablePortals[i] = availablePortals[randomIndex];
            availablePortals[randomIndex] = temporary;
        }

        int total = wave.blueSlimes + wave.starfish;

        GameObject[] prefabs = new GameObject[total];
        Vector3[] positions = new Vector3[total];

        // Check every selected spawn before creating any enemies.
        for (int i = 0; i < total; i++)
        {
            prefabs[i] = i < wave.blueSlimes ? slimePrefab : starfishPrefab;

            NavMeshAgent agent =
                prefabs[i].GetComponent<NavMeshAgent>();

            NavMeshQueryFilter filter = new NavMeshQueryFilter
            {
                agentTypeID = agent.agentTypeID,
                areaMask = agent.areaMask
            };

            GameObject portal = availablePortals[i];

            if (!NavMesh.SamplePosition(portal.transform.position, out NavMeshHit hit, 2f, filter))
            {
                Debug.LogError($"Wave {waveNumber}: no compatible NavMesh " + $"within 2 units of portal '{portal.name}'.", portal);
                return false;
            }

            positions[i] = hit.position;
        }

        for (int i = 0; i < total; i++)
        {
            GameObject enemy = Instantiate(prefabs[i], positions[i], availablePortals[i].transform.rotation);

            enemy.name = $"{prefabs[i].name}_Wave{waveNumber}_{i + 1}";

            enemy.GetComponent<EnemyCombat>()
                .Initialize(crystalTargets);

            currentEnemies.Add(enemy.GetComponent<HealthManager>());
        }

        return true;
    }

}