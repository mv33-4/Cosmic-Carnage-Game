using UnityEngine;

public class CameraFollowScript : MonoBehaviour
{
    [SerializeField] private Transform target;   // Player / Ship
    [SerializeField] private float smoothTime = 1f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        target = null; // Remove this for the camera to follow the player

        if (target == null) return;

        Vector3 targetPosition = new(
            target.position.x,
            target.position.y,
            transform.position.z // keep camera Z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }

    // Setting the target for the Camera
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
