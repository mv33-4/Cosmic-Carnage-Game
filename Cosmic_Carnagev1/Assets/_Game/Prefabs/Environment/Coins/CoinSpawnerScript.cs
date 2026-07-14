using System.Collections.Generic;
using UnityEngine;

public class CoinSpawnerScript : MonoBehaviour
{
    [Header("Coin Prefab")]
    [SerializeField] private GameObject coinPrefab;

    [Header("Spawning")]
    [SerializeField] private Vector2 minSpawn = new(-10, -10);
    [SerializeField] private Vector2 maxSpawn = new(10, 10);
    [SerializeField] private float spawnTime = 5f; 
    [SerializeField] private int maxCoinsOnMap = 5;
    private int activeCoins = 0;


    [Header("Seed")]
    [SerializeField] private bool seededGeneration = true;
    [SerializeField] private int seed = 42;

    [Header("References")]
    [SerializeField] private CoinCounterScript coinCounterScript;

    [Header("Debug")]
    public KeyCode spawnKey = KeyCode.C;
    public bool spawnOnCommand = false;

    private System.Random rng;
    private float timer;

    private void Awake()
    {
        if (!seededGeneration)
        {
            seed = (int)System.DateTime.Now.Ticks;
        }
        rng = new System.Random(seed);
    }

    void Update()
    {
        // Coin Clusters spawning after a set time 
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            SpawnClusterCoin();
            timer = 0;
        }

        // Debug
        if (spawnOnCommand && Input.GetKeyDown(spawnKey))
        {
            SpawnClusterCoin();
        }
    }

    // Spawn clusters of coins by using chance
    void SpawnClusterCoin()
    {
        // No coin spawning if coins > maxCoins
        if (activeCoins >= maxCoinsOnMap) return;

        // Spawning Details
        Vector3 spawn_loc = new(Range(minSpawn.x, maxSpawn.x), Range(minSpawn.y, maxSpawn.y), 0f);

        // Clustering chances
        float cluster_chance = Range(0, 100);

        // Big Cluster
        if (cluster_chance > 90)
        {
            SpawnCoin(spawn_loc);
            SpawnCoin(spawn_loc + Vector3.left);
            SpawnCoin(spawn_loc + Vector3.right);
            SpawnCoin(spawn_loc + Vector3.down);
            SpawnCoin(spawn_loc + Vector3.up);
        }
        // Small Cluster
        else if (cluster_chance > 60)
        {
            SpawnCoin(spawn_loc);
            SpawnCoin(spawn_loc + Vector3.left);
            SpawnCoin(spawn_loc + Vector3.right);
        }
        // No Cluster
        else
        {
            SpawnCoin(spawn_loc);
        }

    }

    // Spawn a single coin at a location
    void SpawnCoin(Vector3 spawn_loc)
    {
        // Spawn the coin
        GameObject coin = Instantiate(coinPrefab, spawn_loc, Quaternion.identity);

        // Tell coin who spawned it
        if (coin.TryGetComponent<CoinCollectionScript>(out var coinScript))
        {
            coinScript.SetSpawner(this);
        }

        activeCoins++;
    }

    public void CoinCollected()
    {
        coinCounterScript.CoinsCollected();
        activeCoins--;
    }

    // Custom Range Function
    float Range(float min, float max)
    {
        return Mathf.Lerp(min, max, (float)rng.NextDouble());
    }

    public void ResetGameObject()
    {
        timer = 0f;

        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        foreach (GameObject coin in coins) Destroy(coin);

        activeCoins = 0;
    }
}
