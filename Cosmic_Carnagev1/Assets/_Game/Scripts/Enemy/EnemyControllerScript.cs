using UnityEngine;

public class EnemyControllerScript : MonoBehaviour
{
    private ShipController shipController;
    private Rigidbody2D rb;
    private ShootingScriptEnemy weapons;
    private ShipStats stats;

    public bool isAgentControlled = false;
    public bool debug = false;

    [Header("Agent Movement")]
    public float tickSpeed = 20.0f; // Ticks / second
    public float tickPeriod; // Seconds / tick
    private float tickTimer;
    public float randomness = 0.2f;
    public Vector2 movingDir = Vector2.zero;

    [Header("Agent Shoot")]
    public float shootRandomness = 0.001f;

    [Header("Hyper Parameters")]
    [Range(-2, 5)] public float enemyParam = 1.0f;              // How much greedy for enemies
    //[Range(-2, 2)] public float coinParam = 1.0f;             // How much greedy for much
    [Range(-2, 2)] public float asteroidParam = 1.0f;           // Avoid Asteroid by dodging
    [Range(-2, 2)] public float bulletParam = 1.0f;             // Avoid bullets by dodging
    [Range(-2, 2)] public float motherShipParam = 1.0f;         // Staying close to mothership, x-axis
    [Range(-2, 5)] public float tankMotherParam = 1.0f;         // Staying infront of mothership, y-axis
    [Range(-2, 5)] public float retentivity = 1.0f;             // How much momentum to retain
    [Range(-2, 2)] public float stayHomeParam = 0.0f;           // Home location where mothership will be round
    [Range(-2, 3)] public float rngParam = 1.0f;                // How much rng in movement
    [Range(-2, 5)] public float accuracyParam = 1.0f;           // How much precise the shooting is

    [Header("User Parameters")]
    [Range(-5, 5)] public int aggroParam = 0;
    [Range(-5, 5)] public int survivalParam = 0;
    [Range(-5, 5)] public int greedyParam = 0;
    [Range(-5, 5)] public int exploreParam = 0;
    [Range(-5, 5)] public int precisionParam = 0;

     void Awake()
    {
        shipController = GetComponent<ShipController>();
        rb = GetComponent<Rigidbody2D>();
        weapons = GetComponent<ShootingScriptEnemy>();
        stats = GetComponent<ShipStats>();

        tickPeriod = 1 / tickSpeed;
        randomness = 0.2f;

        // Params Init - update hyper params using normal params

        // === Aggro ===
        enemyParam += 0.3f * aggroParam;
        retentivity -= 0.2f * aggroParam;
        rngParam -= 0.05f * aggroParam;

        // === Survival ===
        asteroidParam += 0.2f * survivalParam;
        bulletParam += 0.3f * survivalParam;
        motherShipParam += 0.2f * survivalParam;
        retentivity -= 0.2f * survivalParam;
        rngParam -= 0.05f * survivalParam;

        // === Explore ===
        retentivity += 0.3f * exploreParam;
        motherShipParam -= 0.2f * exploreParam;
        tankMotherParam -= 0.1f * exploreParam;
        rngParam += 0.2f * exploreParam;

        // === Precision ===
        accuracyParam += 0.2f * precisionParam;
    }

    void Update()
    {
        if (isAgentControlled)
        {
            AgentMove();
            AgentShoot();
        }
    }

    // Makes the Agent the move ship
    void AgentMove()
    {
        tickTimer += Time.deltaTime;

        if (tickTimer > tickPeriod)
        {
            tickTimer = 0;

            Vector2 dir = DecideDirection();
            shipController.Move(dir);

            //Debug
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 1.0f);
            Debug.DrawRay(transform.position, dir * 2, Color.green);

            return;
        }
    }

    // Makes the Agent shoot on a random basis if the weapon is ready for fire
    void AgentShoot()
    {
        // Makes the weapon shoot more often if enemy is closer to line of sight
        float probabilityIncrease = GetVerticalAlignmentWeight(rb.position.y, GetClosestDir("Enemy").y);
        float randomness = shootRandomness * (1 + probabilityIncrease);
        float randomVal = Random.Range(0.0f, 1.0f);

        if (randomVal < randomness && Time.time > weapons.nextFireTime)
        {
            weapons.Shoot();
        }
    }

    // Gives a higher value when enemy is in LOS
    float GetVerticalAlignmentWeight(float selfY, float enemyY)
    {
        float yDiff = Mathf.Abs(selfY - enemyY);
        //float maxDetectionRange = 10.0f; // How far away before the value hits 0

        // Clamp the value between 0 and 1
        // Result is 1.0 when yDiff is 0, and 0.0 when yDiff >= maxDetectionRange
        float weight = 2.0f * accuracyParam * Mathf.Exp(-accuracyParam * (yDiff - 2));

        return weight;
    }

    // Gets the direction of one object with the tag
    Vector2 GetDir(string tag)
    {
        GameObject obj = GameObject.FindWithTag(tag);

        if (obj == null)
            return Vector2.zero;

        return ((Vector2)obj.transform.position - rb.position).normalized;
    }

    Vector2 GetSeparationVector(float radius)
    {
        Vector2 separation = Vector2.zero;
        // Find all colliders within the specified radius
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (var hit in hitColliders)
        {
            // 1. Don't push away from yourself
            // 2. Only push away from other ships (change "Player" to your ship's tag)
            if (hit.gameObject != gameObject && hit.CompareTag("Enemy"))
            {
                Vector2 diff = (Vector2)transform.position - (Vector2)hit.transform.position;

                // Weight the force: the closer the neighbor, the harder the push.
                // We divide by magnitude so the force gets much stronger as distance approaches 0.
                float distance = diff.magnitude;
                if (distance > 0)
                {
                    separation += diff.normalized / distance;
                }
            }
        }

        return separation;
    }

    Vector2 GetClosestDir(string tag)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);

        if (objects.Length == 0)
            return Vector2.zero;

        GameObject closest = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector2 currentPos = rb.position; // Use rb.position for physics consistency

        foreach (GameObject obj in objects)
        {
            // Calculate vector to object
            Vector2 directionToObject = (Vector2)obj.transform.position - currentPos;
            float dSqr = directionToObject.sqrMagnitude;

            // Check if this is the closest one found so far
            if (dSqr < closestDistanceSqr)
            {
                closestDistanceSqr = dSqr;
                closest = obj;
            }
        }

        if (closest != null)
        {
            // Return the normalized vector pointing toward the closest object
            return ((Vector2)closest.transform.position - currentPos).normalized;
        }

        return Vector2.zero;
    }

    // Decides the resultant direction of the all the vector / variables affecting its movement
    Vector2 DecideDirection()
    {
        // Makes the ship move in LOS of enemy for shooting instead of moving towards the enemy
        Vector2 enemyDir = new Vector2(0, GetClosestDir("Player").y).normalized * enemyParam;

        //Vector2 coinDir = GetClosestDir("Coin") * coinParam;

        Vector2 avoidAst = -GetClosestDir("Asteroid") * asteroidParam;

        // Makes the ship move sideways instead of directly away from the bullet
        Vector2 avoidBlt = new Vector2(0, -GetClosestDir("Bullet_Friendly").y).normalized * bulletParam;

        Vector2 mothDir = GetDirectionToMothership(false);
        float offset = 5 - 2 * motherShipParam;
        Vector2 motherDir = new Vector2(mothDir.x - offset, 0).normalized * motherShipParam;

        Vector2 lastDir = movingDir * retentivity;

        Vector2 avoidShips = GetSeparationVector(2.0f);

        Vector2 stayHome = (new Vector2(6.5f, 0.0f) - (Vector2)transform.position) * stayHomeParam;

        Vector2 motherTankDir = new Vector2(0, mothDir.y).normalized * tankMotherParam;

        // Random vector
        Vector2 random = Random.insideUnitCircle * rngParam;

        Vector2 final =
            enemyDir +
            // coinDir +
            avoidAst +
            avoidBlt +
            motherDir +
            lastDir +
            avoidShips +
            stayHome +
            motherTankDir +
            random;

        // Debug
        if (debug) if (gameObject.name == "Player_Attacker") Debug.Log(enemyDir.ToString("F2") + motherDir.ToString("F2"));

        // Return the final direction
        movingDir = final.normalized;
        return movingDir;
    }

    Vector2 GetDirectionToMothership(bool normalize = true)
    {
        GameObject motherShip = GameObject.Find("Enemy_MotherShip 1(Clone)");

        if (motherShip == null) return Vector2.zero;

        Vector2 distance = (Vector2)motherShip.transform.position - rb.position;

        if (normalize) return distance.normalized;
        return distance;
    }

    //MoveAction PickRandomAction()
    //{
    //    float total = 0f;

    //    foreach (var a in actions)
    //        total += a.weight;

    //    float r = Random.Range(0f, total);

    //    float running = 0f;

    //    foreach (var a in actions)
    //    {
    //        running += a.weight;

    //        if (r <= running)
    //            return a.action;
    //    }

    //    return actions[0].action; // fallback
    //}

    //void DoMove(MoveAction action)
    //{
    //    Vector2 dir = action switch
    //    {
    //        MoveAction.Up => Vector2.up,
    //        MoveAction.Down => Vector2.down,
    //        MoveAction.Left => Vector2.left,
    //        MoveAction.Right => Vector2.right,

    //        MoveAction.UpLeft => new Vector2(-1, 1).normalized,
    //        MoveAction.UpRight => new Vector2(1, 1).normalized,
    //        MoveAction.DownLeft => new Vector2(-1, -1).normalized,
    //        MoveAction.DownRight => new Vector2(1, -1).normalized,

    //        _ => Vector2.zero
    //    };

    //    shipController.Move(dir);
    //}

}
