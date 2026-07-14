using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipController : MonoBehaviour
{
    Rigidbody2D rb;
    public float moveSpeed = 5f;
    Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // For the orientation of the ships based on friend or enemy
        float startOrientation; 
        if (CompareTag("Player")) startOrientation = -90f;
        else startOrientation = 90f;

        // To make the ship face the correct direction
        transform.rotation = Quaternion.Euler(0f, 0f, startOrientation);
    }

    // Called by RL Agent or Enemy AI
    public void Move(Vector2 direction)
    {
        moveInput = direction.normalized;
    }

    void FixedUpdate()
    {
        rb.velocity = Vector2.Lerp(rb.velocity, moveInput * moveSpeed, 0.15f);
    }
}
