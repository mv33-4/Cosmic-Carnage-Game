using System.Collections;
using UnityEngine;

public class EnemyEntranceScript : MonoBehaviour
{
    private Vector3 targetPosition;
    private float speed = 10f;
    private EnemyControllerScript aiScript;
    private Collider2D shipCollider; 
    public float pauseDuration = 0.1f; // How long to wait (in seconds)
    private bool hasArrived = false; // Flag to prevent the code from running twice
    private Rigidbody2D rb;

    public void Initialize(Vector3 finalPos, float flySpeed)
    {
        targetPosition = finalPos;
        speed = flySpeed;
    }

    void Start()
    {
        // 1. Find the components we need to disable
        aiScript = GetComponent<EnemyControllerScript>(); // AI script
        shipCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        // 2. Turn them OFF so the ship is a "ghost"
        if (aiScript != null) aiScript.enabled = false;
        if (shipCollider != null) shipCollider.enabled = false;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.velocity = Vector2.zero;
        }
    }

    void Update()
    {
        if (hasArrived) return;

        // 3. Move towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // 4. Check if we have arrived (very small distance check)
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            hasArrived = true; // Lock the movement
            StartCoroutine(WaitAndActivate());
        }
    }

    IEnumerator WaitAndActivate()
    {
        // A. Snap to exact position
        transform.position = targetPosition;

        // B. Set velocity to 0 so that it does not carry momentum
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // C. Wait for some time
        yield return new WaitForSeconds(pauseDuration);

        // D. Turn everything back ON
        if (rb != null)
        {
            rb.isKinematic = false; // Turn physics back on so collisions work
            rb.velocity = Vector2.zero; // Double-check velocity is zero before AI starts
        }
        if (aiScript != null) aiScript.enabled = true;
        if (shipCollider != null) shipCollider.enabled = true;

        // E. Remove this script so the AI takes over completely
        Destroy(this);
    }
}