using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid1 : MonoBehaviour
{
    private Rigidbody2D rb;
    private float timer;

    [Header("Movement")]
    public float min_speed = -5.0f;
    public float max_speed = 5.0f;
    public float min_ang_speed = -90f;
    public float max_ang_speed = 90f;

    [Header("Lifespan")]
    public float lifespan = 2.4f;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Get the random speed with which the asteroid will move (each axis)
        float speedX = Random.Range(min_speed, max_speed);
        float speedY = Random.Range(min_speed, max_speed);
        rb.velocity = new Vector2(speedX, speedY);

        // Get the random angular speed with which the asteroid will rotate
        float ang_speed = Random.Range(min_ang_speed, max_ang_speed);
        rb.angularVelocity = ang_speed;
    }

    void Start()
    {
        
    }

    void Update()
    {
        // Timer to destroy;
        timer += Time.deltaTime;
        if (timer >= lifespan)
        {
            Destroy(gameObject);
        }
    }
}
