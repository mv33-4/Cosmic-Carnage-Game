using UnityEngine;

public class ShipWeapons : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzle;
    public float fireCooldown = 0.25f;
    public float lastFireTime = 0f;

    public void Fire()
    {
        if (Time.time - lastFireTime < fireCooldown)
            return;

        if (bulletPrefab == null || muzzle == null)
            return;

        Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        lastFireTime = Time.time;
    }
}
