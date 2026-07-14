using UnityEngine;

public class ResetEnvironmentScript : MonoBehaviour
{
    [Header("References")]
    private GameObject atkShip;
    private ShootingScript atkShootingScript;
    private CoinSpawnerScript coinSpawner;
    private EnemySpawnerScript enemySpawnerScript;
    private CoinCounterScript coinCounterScript;
    private KillCounterScript killCounterScript;
    private TimerScript timerScript;

    public void ResetEnvironment()
    {
        // AttackerShip
        atkShip = GameObject.Find("Player_Attacker");
        atkShip.transform.localPosition = new(-5.690000057220459f, 3.6700000762939455f, 0.0f);
        if (atkShip.TryGetComponent<ShootingScript>(out var weapon)) weapon.lastFireTime = 0f;
        

        // Coins
        coinSpawner = FindObjectOfType<CoinSpawnerScript>();
        coinSpawner.ResetGameObject();
        
        // Coin Counter
        coinCounterScript = FindObjectOfType<CoinCounterScript>();
        coinCounterScript.ResetGameObject();

        // Kill Counter
        killCounterScript = FindObjectOfType<KillCounterScript>();
        killCounterScript.ResetGameObject();

        // Timer
        timerScript = FindObjectOfType<TimerScript>();
        timerScript.ResetGameObject();

        // Enemies
        enemySpawnerScript = FindObjectOfType<EnemySpawnerScript>();
        enemySpawnerScript.ResetGameObject();
    }
}
