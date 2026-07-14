using UnityEngine;

public class CoinCollectionScript : MonoBehaviour
{
    [Header("References")]
    private CoinSpawnerScript spawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Agent call
            if (collision.TryGetComponent<AttackerAgent>(out var agent))
            {
                agent.RewardCoinCollected();
            }

            if (spawner)
            {
                spawner.CoinCollected();
            }
            Destroy(gameObject);
        }
    }

    public void SetSpawner(CoinSpawnerScript coinSpawner)
    {
        spawner = coinSpawner;
    }
}
