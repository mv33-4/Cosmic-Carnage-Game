using UnityEngine;

public class DamageScript : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            
            if (collision.gameObject.TryGetComponent<ShipStats>(out var ship))
            {
                ship.TakeDamage(damageAmount);
            }
        }
    }
}
