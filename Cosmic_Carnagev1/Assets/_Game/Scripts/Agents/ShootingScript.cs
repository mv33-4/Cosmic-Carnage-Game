using System.Collections.Generic;
using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 12f;
    public float fireCooldown = 0.75f;
    public float lastFireTime = 0f;

    [Header("References")]
    [SerializeField] private PlayerControllerScript ship;

    [HideInInspector] public float nextFireTime;
    private readonly List<Transform> muzzles = new();

    void Awake()
    {
        ship = GetComponent<PlayerControllerScript>();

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
        if (!ship.isControlled || Time.time - lastFireTime < fireCooldown) return;

        if (Input.GetMouseButton(0))
        {
            Shoot();
            lastFireTime = Time.time;
        }
    }

    public void Shoot()
    {
        if (!ship.isControlled || Time.time - lastFireTime < fireCooldown) return;

        foreach (Transform muzzle in muzzles)
        {
            GameObject proj = Instantiate(
                projectilePrefab,
                muzzle.position + muzzle.up * 0.5f,
                muzzle.rotation
            ); // Makes the end of the bullet touch the ship when spawning instead of being half inside the ship

            // Spawning in a way to avoid collision with the one who spawns it
            BulletBehaviour bullet = proj.GetComponent<BulletBehaviour>();
            bullet.Init(BulletBehaviour.OwnerType.Player, GetComponent<Collider2D>(), gameObject);

            Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
            rb.velocity = muzzle.up * projectileSpeed;
        }

        lastFireTime = Time.time;
    }
}
