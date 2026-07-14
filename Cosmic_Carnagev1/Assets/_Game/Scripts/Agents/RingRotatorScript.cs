using UnityEngine;

public class RingRotationScript : MonoBehaviour
{
    [Header("Motion")]
    public float rotateSpeed = -90f; // Negative spins clockwise

    [Header("Pulsing")]
    public bool usePulse = true;
    public float pulseSpeed = 2f;
    public float minScale = 0.65f;
    public float maxScale = 0.75f;

    private Vector3 baseScale;

    void Start()
    {
        // Remember the size you set in the editor
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 1. Rotate
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);

        // 2. Pulse (Scale Up and Down)
        if (usePulse)
        {
            // Calculate a scale factor between 0 and 1
            float pulseFactor = Mathf.PingPong(Time.time * pulseSpeed, 1f);

            // Linear Interpolation (Lerp) between min and max
            float currentScale = Mathf.Lerp(minScale, maxScale, pulseFactor);

            // Apply to X and Y only (keep Z as 1)
            transform.localScale = new Vector3(currentScale, currentScale, 1f);
        }
    }
}