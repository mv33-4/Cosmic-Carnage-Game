using UnityEngine;

public class HealingScript : MonoBehaviour
{
    [Header("Field Settings")]
    public float healRadius = 5.0f;
    public float healAmount = 1.0f;        // How much HP to restore
    public float selfHealFactor = 0.3f;    // How much of heal is self heal
    public float tickRate = 0.1f;     // Seconds between heals (lower = faster)
    public bool healSelf = false;     // Should the healer heal itself?

    [Header("Visuals")]
    public GameObject healEffectPrefab; // Optional: Particle system to spawn when healing

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tickRate)
        {
            PerformHealing();
            timer = 0f;
        }
    }

    void PerformHealing()
    {
        // 1. Create a detection circle
        Collider2D[] shipsInRange = Physics2D.OverlapCircleAll(transform.position, healRadius);

        foreach (Collider2D col in shipsInRange)
        {
            // 2. Filter: Only heal teammates (Same Tag)
            if (col.CompareTag(gameObject.tag))
            {
                float healVal = healAmount;

                // Skip self if disabled
                if (col.gameObject ==  gameObject)
                {
                    if (healSelf) healVal *= selfHealFactor;
                    else continue;
                }

                // 3. Find the Health Script (CHANGE 'ShipHealth' to your actual script name!)
                ShipStats healthScript = col.GetComponent<ShipStats>();

                // 4. Heal them
                if (healthScript != null)
                {
                    healthScript.Heal(healVal);

                    // Optional: Debug line to show who is being healed
                    Debug.DrawLine(transform.position, col.transform.position, Color.green, 0.2f);
                }
            }
        }
    }

    // Draw the circle in the Editor so you can see the range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f); // Semi-transparent Green
        Gizmos.DrawWireSphere(transform.position, healRadius);
    }
}