using System.Collections.Generic;
using UnityEngine;

public class ShootingScriptEnemy : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float fireRate = 0.75f;

    [Header("References")]
    [SerializeField] private EnemyControllerScript ship;

    [HideInInspector] public float nextFireTime;
    private readonly List<Transform> muzzles = new();

    void Awake()
    {
        ship = GetComponent<EnemyControllerScript>();

        // Find all muzzles automatically
        Transform[] allChildren = GetComponentsInChildren<Transform>(true);

        foreach (Transform t in allChildren)
        {
            if (t.name == "Muzzle")
            {
                muzzles.Add(t);
            }
        }
    }

    void Update()
    {

    }

    public void Shoot()
    {
        foreach (Transform muzzle in muzzles)
        {
            GameObject proj = Instantiate(
                projectilePrefab,
                muzzle.position + muzzle.up * 0.5f,
                muzzle.rotation
            ); // Makes the end of the bullet touch the ship when spawning instead of being half inside the ship

            // Spawning in a way to avoid collision with the one who spawns it
            BulletBehaviour bullet = proj.GetComponent<BulletBehaviour>();
            bullet.Init(BulletBehaviour.OwnerType.Enemy, GetComponent<Collider2D>());

            Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
            rb.velocity = muzzle.up * projectileSpeed;
        }

        nextFireTime = Time.time + fireRate;
    }
}
