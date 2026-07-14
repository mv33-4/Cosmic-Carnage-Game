using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BulletBehaviour : MonoBehaviour
{
    [Header("Attributes")]
    public float speed = 15f;
    public float lifetime = 3f;
    public float damage = 10f;
    [SerializeField] private float knockbackForce = 500f;

    public enum OwnerType { Player, Enemy }
    private OwnerType owner;

    private Rigidbody2D rb;
    private Collider2D col;
    private GameObject ship;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    public void Init(OwnerType ownerType, Collider2D ownerCollider, GameObject parentObject)
    {
        owner = ownerType;
        ship = parentObject;

        // Ignore collision with the shooter
        if (ownerCollider != null)
        {
            Physics2D.IgnoreCollision(col, ownerCollider);
        }
    }

    void Start()
    {
        rb.velocity = transform.up * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Obstacle Collision
        if (other.CompareTag("Obstacle") || other.CompareTag("Asteroid"))
        {
            if (ship.TryGetComponent<AttackerAgent>(out var agent))
            {
                agent.PenalizeWastingBullets();
            }

            Destroy(gameObject);
        }

        // Player Bullet
        if (owner == OwnerType.Player)
        {
            if (other.CompareTag("Enemy"))
            {
                // Opponent call
                if (other.TryGetComponent<ShipStats>(out var enemyShip))
                {
                    enemyShip.SetShip(ship);
                }
                
                DealDamage(other, damage);

                // Owner Agent call
                if (ship.TryGetComponent<AttackerAgent>(out var agent))
                {
                    agent.RewardEnemyHit();
                }
            }
            else if (other.CompareTag("Player")) 
            { 
                TransferMomentum(other); // Transfer Momentum only - No Damage

                // Agent call
                if (ship.TryGetComponent<AttackerAgent>(out var agent))
                {
                    agent.PenalizeFriendlyFire();
                }
            } 
        }

        // Enemy Bullet
        else if (owner == OwnerType.Enemy)
        {
            if (other.CompareTag("Player"))
            {
                // Opponent call
                if (other.TryGetComponent<ShipStats>(out var enemyShip))
                {
                    enemyShip.SetShip(ship);
                }

                DealDamage(other, damage);

                // Owner Agent call
                if (ship.TryGetComponent<AttackerAgent>(out var agent))
                {
                    agent.RewardEnemyHit();
                }
            }
            else if (other.CompareTag("Enemy"))
            {
                TransferMomentum(other); // Transfer Momentum only - No Damage

                // Agent call
                if (ship.TryGetComponent<AttackerAgent>(out var agent))
                {
                    agent.PenalizeFriendlyFire();
                }
            }
        }
    }

    void DealDamage(Collider2D other, float dmg)
    {
        if (other.TryGetComponent<ShipStats>(out var stats))
        {
            stats.TakeDamage(dmg);
        }

        TransferMomentum(other);
        Destroy(gameObject);
    }

    void TransferMomentum(Collider2D other, bool isPenetrating = false)
    {
        Rigidbody2D targetRb = other.GetComponentInParent<Rigidbody2D>();

        if (targetRb != null)
        {
            Vector2 direction = rb.velocity.normalized;

            targetRb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
        }

        if (!isPenetrating) Destroy(gameObject);
    }
}
