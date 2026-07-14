using UnityEngine;

[RequireComponent(typeof(ShipController))]
[RequireComponent(typeof(ShipWeapons))]
public class EnemyController : MonoBehaviour
{
    ShipController controller;
    ShipWeapons weapons;
    Transform target;

    public float shootRange = 20f;

    void Awake()
    {
        controller = GetComponent<ShipController>();
        weapons = GetComponent<ShipWeapons>();
    }

    void Start()
    {
        // Later we will improve target selection using EnemyManager
        target = FindClosestPlayer();
    }

    Transform FindClosestPlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        float minDist = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject p in players)
        {
            float dist = Vector2.Distance(transform.position, p.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = p.transform;
            }
        }

        return closest;
    }

    void Update()
    {
        if (target == null) return;

        // Move toward target
        Vector2 direction = (target.position - transform.position).normalized;
        controller.Move(direction);

        // Shoot when in range
        if (Vector2.Distance(transform.position, target.position) < shootRange)
        {
            weapons.Fire();
        }
    }
}
