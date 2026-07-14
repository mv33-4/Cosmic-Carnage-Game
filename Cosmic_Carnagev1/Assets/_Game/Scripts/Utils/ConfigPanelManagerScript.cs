using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class ConfigPanelManagerScript : MonoBehaviour
{
    [Header("UI References")]
    public GameObject configPanel;

    // Slider variable for every user parameter
    public Slider aggroParamSlider;
    public Slider survivalParamSlider;
    public Slider greedyParamSlider;
    public Slider exploreParamSlider;
    public Slider precisionSlider;

    [Header("Settings")]
    public bool openOnStart = true;

    void Start()
    {
        if (openOnStart)
        {
            OpenMenu();
        }
        else
        {
            // Ensure game is running if menu is closed
            Time.timeScale = 1f;
            configPanel.SetActive(false);
        }
    }

    public void OpenMenu()
    {
        configPanel.SetActive(true);
        Time.timeScale = 0f; // FREEZE TIME
    }

    // Connect this function to your Button's OnClick event
    public void ApplyAndResume()
    {
        // Find all ships
        GameObject[] ships = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject shipObj in ships)
        {
            PlayerControllerScript controller = shipObj.GetComponent<PlayerControllerScript>();

            if (controller != null)
            {
                // Inject the values from the Sliders
                controller.aggroParam = (int)aggroParamSlider.value;
                controller.survivalParam = (int)survivalParamSlider.value;
                controller.greedyParam = (int)greedyParamSlider.value;
                controller.exploreParam = (int)exploreParamSlider.value;
                controller.precisionParam = (int)precisionSlider.value;

                // Update the Hyper params
                controller.UpdateHyperParams();
            }
        }

        // Resume Game
        configPanel.SetActive(false);
        Time.timeScale = 1f; // UNFREEZE TIME

        Debug.Log("Parameters Applied to " + ships.Length + " ships.");
    }
}
