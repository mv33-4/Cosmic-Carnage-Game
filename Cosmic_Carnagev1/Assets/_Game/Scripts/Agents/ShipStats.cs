using UnityEngine;

public class ShipStats : MonoBehaviour
{
    [Header("Ship Health")]
    public float maxHP = 100f;
    public float currentHP;

    [Header("Death Settings")]
    private bool isDead = false; // Prevents Double Death
    public GameObject deathEffect; // optional explosion VFX

    [Header("References")]
    [SerializeField] private HealthBarScript healthBar;

    private EnemySpawnerScript spawner;
    private GameObject hitShip; // Ship that this ship got hit from

    void Awake()
    {
        healthBar = GetComponentInChildren<HealthBarScript>(true);

        currentHP = maxHP; // Set max hp at the start
    }
    void Start()
    {
        // Set initial values
        if (healthBar != null) healthBar.SetHealth(currentHP);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHP -= amount;

        // Update your Health Bar UI 
        if (healthBar != null) healthBar.SetHealth(currentHP);

        // Kill ship if no HP
        if (currentHP <= 0)
        {
            Die();
        }
    }
    public void Heal(float amount)
    {
        currentHP += amount;

        // Clamp so it don't go over max health
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }

    // If reset == true then it will trigger death for enemy ships differently (not counting for kills and so on)
    public void Die(bool reset = false)
    {
        if (isDead) return;
        isDead = true;

        // Play explosion if assigned
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        // Opponent Agent call
        if (hitShip && hitShip.TryGetComponent<AttackerAgent>(out var agentEnemy))
        {
            agentEnemy.RewardEnemyKill();
        }

        // Self Agent call
        if (gameObject.TryGetComponent<AttackerAgent>(out var agent))
        {
            agent.PenalizeDeath();
        }

        // Only for Enemies
        if (spawner) spawner.EnemyDied(reset); // Tell spawner the enemy dies (and how) before killing

        Destroy(gameObject);
    }

    // Only for Enemies
    public void SetSpawner(EnemySpawnerScript enemySpawner, EnemyType eType)
    {
        // Set spawner to be called again when dead
        spawner = enemySpawner;

        // Set type for death purposes (MotherShip kills all others)
        type = eType;
    }

    // Setting the Agent that hit ship and rewarding it later
    public void SetShip(GameObject ship)
    {
        hitShip = ship;
    }
}
