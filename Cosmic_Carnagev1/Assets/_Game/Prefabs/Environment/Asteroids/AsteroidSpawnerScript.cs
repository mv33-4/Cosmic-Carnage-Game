using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using UnityEngine;

public class Asteroids : MonoBehaviour
{
    [Header("Asteroid Prefab")]
    public GameObject asteroid_prefab;

    [Header("Spawn Timing")]
    public float frequency = 1.2f; // in sec

    [Header("Spawn Area")]
    public Vector2 min_spawn = new(-10, -10);
    public Vector2 max_spawn = new(10, 10);

    private float timer;


    void Start()
    {
    
    }

    void Update()
    {
        // Timer
        timer += Time.deltaTime;
        if (timer >= frequency)
        {
            SpawnAsteroid(Vector3.zero); // Place holder until we get actual player position
            timer = 0;
        }
    }

    void SpawnAsteroid(Vector3 playerPos)
    {
        // Spawning Details
        Vector3 spawn_loc = new(Random.Range(min_spawn.x, max_spawn.x), Random.Range(min_spawn.y, max_spawn.y), 0f);
        
        while ((spawn_loc - playerPos).magnitude < 3)
        {
            spawn_loc = new(Random.Range(min_spawn.x, max_spawn.x), Random.Range(min_spawn.y, max_spawn.y), 0f);
        }

        // Spawn the asteroid
        Instantiate(asteroid_prefab, spawn_loc, Quaternion.identity);
    }
}
