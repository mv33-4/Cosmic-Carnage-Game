using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManagerScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject levelCompleteCanvas;
    [SerializeField] private TimerScript timerScript;
    private bool levelCompleted = false;
    [SerializeField] private CoinCounterScript coinCounterScript;
    [SerializeField] private TMP_Text scoreText;

    [Header("Scoring")]
    public float timeWeight = 100.0f;
    public float coinWeight = 50.0f;
    public float healthWeight = 10.0f;
    public float shipWeight = 500.0f;
    public float motherShipWeight = 1000.0f;

    [Header("Game")]
    public bool isGameRunning = true;

    [Header("Dev")]
    [SerializeField] private bool isDebug = false;
    [SerializeField] private float devScore = 0.0f;

    private void Awake()
    {
        isGameRunning = true;    
    }

    void Start()
    {
        if (levelCompleteCanvas == null)
            levelCompleteCanvas = GameObject.Find("LevelCompleteScreen");
        if (levelCompleteCanvas != null)
        {
            levelCompleteCanvas.SetActive(false);
            GameObject winScreen = levelCompleteCanvas.transform.GetChild(0).gameObject;
            if (winScreen != null)
            {
                scoreText = winScreen.transform.GetChild(6).gameObject.GetComponent<TMP_Text>();
            }
            if (scoreText == null) Debug.LogError("ScoreText not found!");
        }
        else
        {
            Debug.LogError("levelCompleteScreen not found!");
        }

        if (timerScript == null)
            timerScript = GameObject.Find("Overlay").GetComponent<TimerScript>();
        else
            Debug.LogError("TimerScript not found!");
        if (coinCounterScript == null)
            coinCounterScript = GameObject.Find("Overlay").GetComponentInChildren<CoinCounterScript>();
        else
            Debug.LogError("CoinCounterScript not found!");

        devScore = 0.0f;
    }

    void Update()
    {
        if (levelCompleted) return;

        // Check if any enemies remain
        // Win Condition
        if (GameObject.FindGameObjectsWithTag("Enemy").Length + GameObject.FindGameObjectsWithTag("Enemy_Spawner").Length == 0)
        {
            LevelComplete(0);
            scoreText.text = GetScore().ToString("F0");
        }
        // Lose Condition
        else if (timerScript.remainingTime <= 0.0f || GameObject.Find("Player_MotherShip") == null)
        {
            LevelComplete(1);
        }

        // Debug mode
        if (isDebug && Input.GetKey(KeyCode.Escape) && Input.GetKey(KeyCode.Q) && Input.GetKey(KeyCode.P))
        {
            devScore = 10000.0f;
        }
    }

    // Activates the Win Canvas
    void LevelComplete(int idx)
    {
        levelCompleted = true;

        // Stop the time of the game
        Time.timeScale = 0.0f;
        isGameRunning = false;

        // Enable the parent Level Complete canvas
        levelCompleteCanvas.SetActive(true);

        // Disable all children first (safety)
        for (int i = 0; i < levelCompleteCanvas.transform.childCount; i++)
        {
            levelCompleteCanvas.transform.GetChild(i).gameObject.SetActive(false);
        }

        // Enable win/lose (0/1) canvas 
        levelCompleteCanvas.transform.GetChild(idx).gameObject.SetActive(true);
    }

    // Functions for Level Complete Screen
    public void HomeButton()
    {
        SceneManager.LoadScene("StartingScreen");
    }

    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OtherLevelsButton()
    {
        PlayerPrefs.SetInt("OpenLevels", 1);
        SceneManager.LoadScene("StartingScreen");

    }

    public int GetScore()
    {
        float score = 0;

        // Remaining time
        score += timerScript.remainingTime * timeWeight;

        // Coins collected
        score += coinCounterScript.coinsCollected * coinWeight;

        // Remaining Health
        score += GetRemainingHealth() * healthWeight;

        // Remaining Ships
        score += GetRemainingShipsScore();

        // Dev mode
        score += devScore;

        return (int)score;
    }

    private float GetRemainingHealth()
    {
        float remHealth = 0.0f;

        // Find all ships with the script
        GameObject[] allShips = GameObject.FindGameObjectsWithTag("Player");

        // Iterate through every ship
        foreach (var ship in allShips)
        {
            ShipStats shipStats = ship.GetComponent<ShipStats>();
            remHealth += shipStats.currentHP;
        }

        return remHealth;
    }

    private float GetRemainingShipsScore()
    {
        float totalScore = 0;

        // Find all ships with the script
        GameObject[] allShips = GameObject.FindGameObjectsWithTag("Player");

        // Iterate through every ship
        foreach (var ship in allShips)
        {
            if (ship.name == "Player_MotherShip")
                totalScore += motherShipWeight;
            else
                totalScore += shipWeight;
        }

        return totalScore;
    }
}
