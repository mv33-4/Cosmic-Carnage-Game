using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public enum EnemyType
{
    attacker, healer, motherShip, speedster, tank
}

public class EnemySpawnerScript : MonoBehaviour
{
    public bool debug = true;

    [Header("Ships")]
    [SerializeField] private GameObject attacker;
    [SerializeField] private GameObject healer;
    [SerializeField] private GameObject motherShip;
    [SerializeField] private GameObject speedster;
    [SerializeField] private GameObject tank;

    private List<GameObject> enemyPrefabs;

    [Header("Spawning")]
    public float timeBetweenWaves = 2.5f;
    public int aliveEnemies = 0;
    public int spawnerWaves = 2; // Also works as spawner health
    public bool isInfinite = false;
    [SerializeField] private TextMeshProUGUI remWaves;

    [Header("References")]
    [SerializeField] private KillCounterScript killCounterScript;

    [System.Serializable]
    public struct EnemySpawnData
    {
        public string label; // Just for organization in Inspector
        public EnemyType type;
        public Vector2 spawnPosition;
    }

    [System.Serializable]
    public struct Wave
    {
        public string waveName;
        public List<EnemySpawnData> enemiesToSpawn;
    }

    [Header("Wave Configuration")]
    public List<Wave> waves;

    private int currentWaveIndex = 0;

    // Holds positions for spawning location of enemies
    private readonly List<Vector3> positions = new()
    {
        new(1, -3, 0),
        new(1, 3, 0),
        new(2, 0, 0),
        new(0, -1.5f, 0),
        new(0, 1.5f, 0)
    };
    private float timer; // Records time between waves

    // Start is called before the first frame update
    void Awake()
    {
        // All prefabs stored in a single varible to access easily through iteration
        enemyPrefabs = new()
        {
            attacker, healer, motherShip, speedster, tank
        };

        // Make the timer equal to timeBetweenWaves so that first wave will spawn immediately
        timer += timeBetweenWaves;

        // Initialize the number on spawner
        remWaves.text = spawnerWaves.ToString();
    }

    void Update()
    {
        // If enemies don't exist then the function waits and then spawns next wave
        // 'Waiting part' still need to be done - need some info from programmer of enemies
        if (aliveEnemies <= 0)
        {
            if (currentWaveIndex >= waves.Count) Destroy(gameObject);

            if (timer >= timeBetweenWaves) SpawnNextWave();
            else timer += Time.deltaTime;
        }
    }

    // spawns next wave
    public void SpawnNextWave()
    {
        Wave waveToSpawn = waves[currentWaveIndex];
        if (debug) Debug.Log("Spawning: " + waveToSpawn.waveName);

        foreach (EnemySpawnData data in waveToSpawn.enemiesToSpawn)
        {
            // 3. Get the correct prefab based on the enum selection
            GameObject prefabToSpawn = GetPrefabByType(data.type);

            if (prefabToSpawn != null)
            {
                // A. Calculate Off-Screen Position (e.g., 10 units to the right of the target)
                Vector2 offScreenPos = data.spawnPosition + new Vector2(5f, 0);

                // B. Spawn at the OFF-SCREEN position
                GameObject enemy = Instantiate(prefabToSpawn, offScreenPos, Quaternion.identity);

                // C. Add the Entrance script and tell it where to go
                EnemyEntranceScript entrance = enemy.AddComponent<EnemyEntranceScript>();
                entrance.Initialize(data.spawnPosition, 5.0f); // 12.0f is the fly-in speed

                // Tell enemy who spawned it
                if (enemy.TryGetComponent<ShipStats>(out var enemyScript))
                {
                    enemyScript.SetSpawner(this, data.type);
                }

                aliveEnemies++;
            }
        }

        currentWaveIndex++;
        timer = 0;
        remWaves.text = (waves.Count - currentWaveIndex).ToString();

        // Helper function to link the Enum to your variables
        GameObject GetPrefabByType(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.attacker: return attacker;
                case EnemyType.healer: return healer;
                case EnemyType.motherShip: return motherShip;
                case EnemyType.speedster: return speedster;
                case EnemyType.tank: return tank;
                default: return null;
            }
        }
    }

    // Context menu allows you to test by right-clicking the component in Inspector
    [ContextMenu("Test Spawn Next Wave")]
    private void TestSpawn()
    {
        SpawnNextWave();
    }

    public void KillAll()
    {
        // 1. Find all active enemies
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in allEnemies)
        {
            // 2. Look for the Identity script we made in Step 1
            ShipStats stats = enemy.GetComponent<ShipStats>();
            EnemyType identity = stats.type;

            // 3. Logic Check
            switch (identity)
            {
                case EnemyType.attacker: stats.Die(); continue;
                case EnemyType.healer: stats.Die(); continue;
                case EnemyType.speedster: stats.Die(); continue;
                case EnemyType.tank: stats.Die(); continue;
                default: continue;
            }
        }

    }

    // Spawn one wave
    void SpawnWave()
    {
        // Iterates through all the prefabs of enemies and spawns them together with their respective positions
        for (int i = 0; i < 5; i++)
        {
            GameObject enemy = Instantiate(enemyPrefabs[i], transform.position + positions[i], Quaternion.identity);

            // Tell enemy who spawned it
            if (enemy.TryGetComponent<ShipStats>(out var enemyScript))
            {
                enemyScript.SetSpawner(this, EnemyType.attacker);
            }

            aliveEnemies++;
        }

        if (!isInfinite) spawnerWaves--;
        timer = 0;
        remWaves.text = spawnerWaves.ToString();
    }

    // If reset == true then it will trigger death for enemy ships differently (not counting for kills and so on)
    public void EnemyDied(bool reset = false)
    {
        if (type == EnemyType.motherShip)
        {
            KillAll();
        }
        
        aliveEnemies--;
        if (!reset) killCounterScript.KillsObtained();
    }

    public void ResetGameObject()
    {
        spawnerWaves = 2;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy.TryGetComponent<ShipStats>(out var ship))
            {
                ship.Die(reset: true);
            }
        }
        aliveEnemies = 0;
    }
}
