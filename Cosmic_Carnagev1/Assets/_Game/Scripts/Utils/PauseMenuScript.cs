using UnityEngine;

public class PauseMenuScript : MonoBehaviour
{
    [SerializeField] private LevelManagerScript levelManagerScript;
    [SerializeField] private GameObject pauseMenu;

    void Awake()
    {
        levelManagerScript = gameObject.GetComponent<LevelManagerScript>();
        if (levelManagerScript == null) Debug.LogError("No reference to LevelManagerScript");
    }

    void Start()
    {
        pauseMenu = GameObject.Find("PauseMenu");
        if (pauseMenu == null) Debug.LogError("No reference to the Pause Menu");
        else pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (levelManagerScript.isGameRunning)
            {
                Time.timeScale = 0.0f;
                pauseMenu.SetActive(true);
                levelManagerScript.isGameRunning = false;
            }
            else
            {
                ResumeGame();
            }
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1.0f;
        pauseMenu.SetActive(false);
        levelManagerScript.isGameRunning = true;
    }
}
