using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonControlScript : MonoBehaviour
{
    [SerializeField] private GameObject openingCanvas;
    [SerializeField] private GameObject levelsCanvas;

    public void Awake()
    {
        bool openLevels = PlayerPrefs.GetInt("OpenLevels", 0) == 1;

        openingCanvas.SetActive(!openLevels);
        levelsCanvas.SetActive(openLevels);

        PlayerPrefs.SetInt("OpenLevels", 0);
    }

    public void GotoLevelCanvas()
    {
        openingCanvas.SetActive(false);
        levelsCanvas.SetActive(true);
    }

    public void GotoLevel(int levelNo)
    {
        string sceneName = "Level" + levelNo.ToString();
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
