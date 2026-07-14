using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

[RequireComponent(typeof(ShipController))]
[RequireComponent(typeof(Rigidbody2D))]
public class AttackerAgent : Agent
{
    [Header("References")]
    public Transform motherShip;
    public string enemyTag = "Enemy";
    public string coinTag = "Coin";
    public string asteroidTag = "Asteroid";
    private ResetEnvironmentScript resetEnvironmentScript;

    [Header("Arena")]
    public float arenaRadius = 12f; //Chosen after measuring the maximum distance in the arena + with some margin

    [Header("Enemy counting")]
    // Used to normalize enemies-alive count into [-1,1] and this needs to be set according to the level design
    public int maxEnemiesExpected = 10;

    [Header("Episode Timing")]
    public float maxEpisodeTime = 60f;

    ShipController controller;
    Rigidbody2D rb;
    ShootingScript weapons;
    ShipStats stats;
    float episodeTimer;

    float survivalTimer = 0f;

    void Awake()
    {
        controller = GetComponent<ShipController>();
        rb = GetComponent<Rigidbody2D>();
        weapons = GetComponent<ShootingScript>();
        stats = GetComponent<ShipStats>();
        resetEnvironmentScript = FindObjectOfType<ResetEnvironmentScript>();
    }

    void FixedUpdate()
    {
        if (!IsAlive()) return;

        // Reward for Survival
        survivalTimer += Time.fixedDeltaTime;

        episodeTimer += Time.fixedDeltaTime;

        if (survivalTimer >= 0.5f)
        {
            RewardSurvival();
            survivalTimer = 0f;
        }

        // TIME LIMIT REACHED
        if (episodeTimer >= maxEpisodeTime)
        {
            Debug.Log("TIME LIMIT HIT — ENDING EPISODE");
            PenalizeWastingTime();   // penalty for being slow
            EndEpisode();
        }
    }


    public override void CollectObservations(VectorSensor sensor)
    {
        List<float> obs = new();
        //SELF
        // 1)Position (x,y) is normalized by arenaRadius
        Vector2 pos = transform.position;
        float nx = SafeDivClamp(pos.x, arenaRadius);
        float ny = SafeDivClamp(pos.y, arenaRadius);
        obs.Add(nx);
        obs.Add(ny);

        // 2)Velocity (x,y) is normalized by speed seen in shipcontroller bcoz for different ship roles speed is different
        float speedNorm = (controller != null) ? controller.moveSpeed : 5f;
        Vector2 vel = rb != null ? rb.velocity : Vector2.zero;
        float vx = Mathf.Clamp(vel.x / speedNorm, -1f, 1f);
        float vy = Mathf.Clamp(vel.y / speedNorm, -1f, 1f);
        obs.Add(vx);
        obs.Add(vy);

        // 3)HP normalized first to [0,1] then to [-1,1] if stats available, else 1 (full)
        float hpNorm = 1f;
        if (stats != null)
        {
            float cur = stats.currentHP;
            float max = Mathf.Max(1f, stats.maxHP);
            hpNorm = Mathf.Clamp01(cur / max);
        }
        obs.Add(hpNorm * 2f - 1f);

        // 4)Fire availability normalized to [0,1] then to [-1,1]
        float fireReady01 = 1f;
        if (weapons != null)
        {
            // lastFireTime is now public on ShootingScript
            float lastFireTime = weapons.lastFireTime;
            float elapsed = Time.time - lastFireTime;
            fireReady01 = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, weapons.fireCooldown));
        }
        obs.Add(fireReady01 * 2f - 1f);

        // 5) Relative vectors (dx,dy) normalized by arenaRadius and clamped to [-1,1]
        // MotherShip (use assigned reference; if missing then zero)
        Vector2 relMother = Vector2.zero;
        if (motherShip != null) relMother = (Vector2)(motherShip.position - transform.position);
        obs.Add(SafeDivClamp(relMother.x, arenaRadius));
        obs.Add(SafeDivClamp(relMother.y, arenaRadius));

        // Nearest enemy
        Transform nearestEnemy = FindClosestByTag(enemyTag);
        Vector2 relEnemy = Vector2.zero;
        if (nearestEnemy != null) relEnemy = (Vector2)(nearestEnemy.position - transform.position);
        obs.Add(SafeDivClamp(relEnemy.x, arenaRadius));
        obs.Add(SafeDivClamp(relEnemy.y, arenaRadius));

        // Nearest coin
        Transform nearestCoin = FindClosestByTag(coinTag);
        Vector2 relCoin = Vector2.zero;
        if (nearestCoin != null) relCoin = (Vector2)(nearestCoin.position - transform.position);
        obs.Add(SafeDivClamp(relCoin.x, arenaRadius));
        obs.Add(SafeDivClamp(relCoin.y, arenaRadius));

        // Nearest asteroid
        Transform nearestAst = FindClosestByTag(asteroidTag);
        Vector2 relAst = Vector2.zero;
        if (nearestAst != null) relAst = (Vector2)(nearestAst.position - transform.position);
        obs.Add(SafeDivClamp(relAst.x, arenaRadius));
        obs.Add(SafeDivClamp(relAst.y, arenaRadius));

        // 6)Count enemies alive (scalar) normalized to [-1,1] using maxEnemiesExpected
        int enemiesAlive = GameObject.FindGameObjectsWithTag(enemyTag).Length;
        float enemiesNorm = Mathf.Clamp01((float)enemiesAlive / Mathf.Max(1, maxEnemiesExpected));
        obs.Add(enemiesNorm * 2f - 1f);

        // Validate finite values and replace NaNs or infinite(in case) with 0
        for (int i = 0; i < obs.Count; i++)
        {
            float v = obs[i];
            if (float.IsNaN(v) || float.IsInfinity(v))
            {
                Debug.LogWarning($"AttackerAgent: observation at index {i} was non-finite. Replaced with 0.");
                obs[i] = 0f;
            }
            // Clamp to [-1,1] (in case)
            obs[i] = Mathf.Clamp(obs[i], -1f, 1f);
        }

        // Log observation size
        Debug.Log($"AttackerAgent: observation vector size = {obs.Count}");

        // Push observations to the sensor
        foreach (float f in obs) sensor.AddObservation(f);
    }

    public override void OnEpisodeBegin()
    {
        // Reset Timers
        survivalTimer = 0f;
        episodeTimer = 0f;

        // Reset Environment
        resetEnvironmentScript.ResetEnvironment();
    }


    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        // Continuous movement
        float moveX = ApplyDeadZone(
            Mathf.Clamp(actionBuffers.ContinuousActions[0], -1f, 1f));
        float moveY = ApplyDeadZone(
            Mathf.Clamp(actionBuffers.ContinuousActions[1], -1f, 1f));


        if (controller != null)
        {
            controller.Move(new Vector2(moveX, moveY));
        }

        // Discrete fire action
        int fire = actionBuffers.DiscreteActions[0];
        if (fire == 1 && weapons != null)
        {
            weapons.Shoot();
        }

        // Debug
        Debug.Log(
            $"Action: ({actionBuffers.ContinuousActions[0]}, " +
            $"{actionBuffers.ContinuousActions[1]}), Fire: {actionBuffers.DiscreteActions[0]}"
        );
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuous = actionsOut.ContinuousActions;
        var discrete = actionsOut.DiscreteActions;

        // WASD movement
        
        continuous[0] = 0f;
        continuous[1] = 0f;

        if (Input.GetKey(KeyCode.A)) continuous[0] -= 1f;
        if (Input.GetKey(KeyCode.D)) continuous[0] += 1f;
        if (Input.GetKey(KeyCode.W)) continuous[1] += 1f;
        if (Input.GetKey(KeyCode.S)) continuous[1] -= 1f;

        // Fire with mouse button
        discrete[0] = Input.GetMouseButton(0) ? 1 : 0;
    }

    // Find closest transform by tag
    Transform FindClosestByTag(string tag)
    {
        // Search only within arenaRadius instead of the whole world
        Collider2D[] results = new Collider2D[20];
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, arenaRadius, results);

        Transform closest = null;
        float minDist = float.PositiveInfinity;
        Vector2 myPos = transform.position;

        for (int i = 0; i < count; i++)
        {
            if (results[i].CompareTag(tag))
            {
                float d = Vector2.SqrMagnitude((Vector2)results[i].transform.position - myPos);
                if (d < minDist)
                {
                    minDist = d;
                    closest = results[i].transform;
                }
            }
        }
        return closest;
    }

    // Safe division of value by denom, then clamp to [-1,1]. If denom is zero, returns 0.
    static float SafeDivClamp(float value, float denom)
            
    {
        if (Mathf.Approximately(denom, 0f)) return 0f;
        float r = value / denom;
        return Mathf.Clamp(r, -1f, 1f);
    }

    // Returns a 0 if Absolute (value) < threshold
    static float ApplyDeadZone(float v, float deadZone = 0.15f)
    {
        return Mathf.Abs(v) < deadZone ? 0f : v;
    }

    // Helps to remove reward for survival after death if checked before giving reward
    bool IsAlive()
    {
        return stats != null && stats.currentHP > 0;
    }


    // ===== REWARD HELPERS =====

    public void RewardEnemyHit()
    {
        AddReward(0.05f);
    }

    public void RewardEnemyKill()
    {
        AddReward(1.0f);
    }

    public void RewardCoinCollected()
    {
        AddReward(0.2f);
    }

    public void PenalizeAsteroidHit()
    {
        AddReward(-0.2f);
    }

    public void PenalizeFriendlyFire()
    {
        AddReward(-0.3f);
    }

    public void PenalizeDeath()
    {
        AddReward(-1.0f);
        EndEpisode();
    }

    public void PenalizeWastingBullets()
    {
        AddReward(-0.02f);
    }

    public void RewardSurvival()
    {
        AddReward(0.05f);
    }

    public void PenalizeWastingTime()
    {
        AddReward(-0.5f);
    }
}