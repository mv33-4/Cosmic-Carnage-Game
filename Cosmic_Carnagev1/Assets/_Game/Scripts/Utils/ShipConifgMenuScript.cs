using UnityEngine;
using UnityEngine.UI;
using TMPro; // Needed for TextMeshPro Dropdown
using System.Collections.Generic;

public class ShipConfigMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panelObj;
    public TMP_Dropdown shipSelector; // The dropdown to pick a ship
    public Image shipPreviewImage; // UI Image object
    public Button playButton;
    public Button resetButton;
    public TMP_Text buttonText;
    public GameObject cautionImage;

    [Header("Parameter Sliders")]
    public Slider aggroParamSlider;
    public Slider survivalParamSlider;
    public Slider greedyParamSlider;
    public Slider exploreParamSlider;
    public Slider precisionParamSlider;

    [Header("Value Labels")]
    public TMP_Text aggroParamText;
    public TMP_Text survivalParamText;
    public TMP_Text greedyParamText;
    public TMP_Text exploreParamText;
    public TMP_Text precisionParamText;

    // Internal list to keep track of our ships
    private List<PlayerControllerScript> allShips = new List<PlayerControllerScript>();
    private PlayerControllerScript currentShip; // The currently selected ship

    [Header("Fuel UI")]
    //public Image fuelFillImage;
    public TMP_Text fuelValueText;
    public TMP_Text noFuelText;

    [Header("Other References")]
    public LevelManagerScript levelManagerScript;

    private void Awake()
    {
        levelManagerScript = gameObject.GetComponent<LevelManagerScript>();
        if (levelManagerScript == null) Debug.LogError("No reference to LevelManagerScript");
    }

    void Start()
    {
        InitializeShips();

        // Setup the UI listeners
        shipSelector.onValueChanged.AddListener(OnShipChanged);

        // Setup Slider listeners (so dragging them updates the ship immediately)
        aggroParamSlider.onValueChanged.AddListener(val => UpdateParam("aggro", val));
        survivalParamSlider.onValueChanged.AddListener(val => UpdateParam("survival", val));
        greedyParamSlider.onValueChanged.AddListener(val => UpdateParam("greedy", val));
        exploreParamSlider.onValueChanged.AddListener(val => UpdateParam("explore", val));
        precisionParamSlider.onValueChanged.AddListener(val => UpdateParam("precision", val));

        // To change the text that renders the slider value
        aggroParamSlider.onValueChanged.AddListener(val => UpdateLabel(aggroParamText, val));
        survivalParamSlider.onValueChanged.AddListener(val => UpdateLabel(survivalParamText, val));
        greedyParamSlider.onValueChanged.AddListener(val => UpdateLabel(greedyParamText, val));
        exploreParamSlider.onValueChanged.AddListener(val => UpdateLabel(exploreParamText, val));
        precisionParamSlider.onValueChanged.AddListener(val => UpdateLabel(precisionParamText, val));

        // Open menu at start
        OpenMenu();

        // Update the Fuel UI to max value
        UpdateFuelUI();
        noFuelText.enabled = false;

        // Update every updatable thing - just in case
        UpdateButtonText();
        UpdateResetButton();
        UpdateDropdownVisuals();
        cautionImage.SetActive(false);
    }

    void InitializeShips()
    {
        // 1. Find all ships with the script
        var foundShips = FindObjectsOfType<PlayerControllerScript>();
        allShips.AddRange(foundShips);

        // 2. Sort them by name so the order is consistent (Ship 1, Ship 2...)
        allShips.Sort((a, b) => a.name.CompareTo(b.name));

        // 3. Clear and Populate Dropdown
        shipSelector.ClearOptions();
        List<string> names = new List<string>();
        foreach (var ship in allShips)
        {
            string niceName = GetCleanShipName(ship.name);
            names.Add(niceName);
        }
        shipSelector.AddOptions(names);

        // 4. Select the first ship by default
        if (allShips.Count > 0)
        {
            SelectShip(0);
        }
    }

    // Called when Dropdown value changes
    void OnShipChanged(int index)
    {
        SelectShip(index);
    }

    void SelectShip(int index)
    {
        currentShip = allShips[index];
        Debug.Log("Editing: " + currentShip.name);

        // Update Sliders to match the NEW ship's current values
        // We use 'SetValueWithoutNotify' so we don't trigger the update loop accidentally
        aggroParamSlider.SetValueWithoutNotify(currentShip.aggroParam);
        survivalParamSlider.SetValueWithoutNotify(currentShip.survivalParam);
        greedyParamSlider.SetValueWithoutNotify(currentShip.greedyParam);
        exploreParamSlider.SetValueWithoutNotify(currentShip.exploreParam);
        precisionParamSlider.SetValueWithoutNotify(currentShip.precisionParam);
        
        // Update Texts Manually to match the new ship 
        UpdateLabel(aggroParamText, currentShip.aggroParam);
        UpdateLabel(survivalParamText, currentShip.survivalParam);
        UpdateLabel(greedyParamText, currentShip.greedyParam);
        UpdateLabel(exploreParamText, currentShip.exploreParam);
        UpdateLabel(precisionParamText, currentShip.precisionParam);

        // Update the ship preview interface with current ship
        UpdateShipPreview(currentShip);

        // Update the Fuel for respective ship
        UpdateFuelUI();

        // Update the buttons
        UpdateButtonText();
        UpdateResetButton();
    }

    // Called when ANY slider moves
    void UpdateParam(string paramName, float value)
    {
        if (currentShip == null) return;

        switch (paramName)
        {
            case "aggro": currentShip.aggroParam = (int)value; break;
            case "survival": currentShip.survivalParam = (int)value; break;
            case "greedy": currentShip.greedyParam = (int)value; break;
            case "explore": currentShip.exploreParam = (int)value; break;
            case "precision": currentShip.precisionParam = (int)value; break;
        }

        // Update everything else after changing the params
        UpdateFuelUI();
        UpdateButtonText();
        UpdateResetButton();
        UpdateDropdownVisuals();
    }

    public void OpenMenu()
    {
        panelObj.SetActive(true);
        Time.timeScale = 0.0f;
        levelManagerScript.isGameRunning = false;
    }

    public void CloseMenu()
    {
        // Update the hyper params using user params
        foreach (var ship in allShips)
        {
            ship.UpdateHyperParams();
        }

        // Resume the game
        panelObj.SetActive(false);
        Time.timeScale = 1.0f;
        levelManagerScript.isGameRunning = true;
    }

    void UpdateShipPreview(PlayerControllerScript ship)
    {
        if (ship == null) return;

        // 1. Get the visual component from the ship
        // (We use GetComponentInChildren in case the sprite is on a child object)
        SpriteRenderer shipSprite = ship.GetComponentInChildren<SpriteRenderer>();

        if (shipSprite != null)
        {
            // 2. Assign the ship's sprite to the UI Image
            shipPreviewImage.sprite = shipSprite.sprite;

            // 3. IMPORTANT: Maintain the correct shape
            // This prevents a wide ship from looking squashed in a square box
            shipPreviewImage.preserveAspect = true;

            // Optional: Reset color to white (in case you tint your ships)
            shipPreviewImage.color = Color.white;
        }
        else
        {
            Debug.LogWarning($"Ship '{ship.name}' has no SpriteRenderer!");
        }
    }

    void UpdateLabel(TMP_Text label, float value)
    {
        if (label != null)
        {
            // "F0" formats it to 0 decimal places
            label.text = value.ToString("F0");
        }
    }
    string GetCleanShipName(string rawName)
    {
        // 1. Remove the "(Clone)" suffix if it exists (Unity adds this automatically)
        string cleanName = rawName.Replace("(Clone)", "").Trim();

        // 2. Remove the "Player_" prefix
        cleanName = cleanName.Replace("Player_", "");

        // 3. Optional: Replace underscores with spaces for better readability
        // e.g. "Mother_Ship" becomes "Mother Ship"
        cleanName = cleanName.Replace("_", " ");

        return cleanName;
    }

    void UpdateFuelUI()
    {
        if (currentShip == null) return;

        int currentFuel = currentShip.GetRemainingFuel();
        int maxFuel = currentShip.maxFuel;

        // 1. Update Text
        if (fuelValueText != null)
            fuelValueText.text = currentFuel.ToString("F0") + " / " + maxFuel.ToString("F0");

        // 2. Update Fill Bar (0 to 1 scale)
        //if (fuelFillImage != null)
        //    fuelFillImage.fillAmount = currentFuel / maxFuel;

        // Visual Feedback: Turn text red if out of fuel
        if (currentFuel < 0)
        {
            fuelValueText.color = Color.red;
            noFuelText.enabled = true;
        }
        else
        {
            fuelValueText.color = Color.black;
            noFuelText.enabled = false;
        }
    }

    public void ResetCurrentShip()
    {
        if (currentShip == null) return;

        // 1. Restore Values on the Ship
        currentShip.aggroParam = currentShip.initialAggroParam;
        currentShip.survivalParam = currentShip.initialSurvivalParam;
        currentShip.greedyParam = currentShip.initialGreedyParam;
        currentShip.exploreParam = currentShip.initialExploreParam;
        currentShip.precisionParam = currentShip.initialPrecisionParam;

        // 2. Update the Sliders visually (without triggering events if possible)
        aggroParamSlider.SetValueWithoutNotify(currentShip.aggroParam);
        survivalParamSlider.SetValueWithoutNotify(currentShip.survivalParam);
        greedyParamSlider.SetValueWithoutNotify(currentShip.greedyParam);
        exploreParamSlider.SetValueWithoutNotify(currentShip.exploreParam);
        precisionParamSlider.SetValueWithoutNotify(currentShip.precisionParam);

        // 3. Update the Text Labels
        UpdateLabel(aggroParamText, currentShip.aggroParam);
        UpdateLabel(survivalParamText, currentShip.survivalParam);
        UpdateLabel(greedyParamText, currentShip.greedyParam);
        UpdateLabel(exploreParamText, currentShip.exploreParam);
        UpdateLabel(precisionParamText, currentShip.precisionParam);

        // 4. Update Fuel
        UpdateFuelUI();

        // 5. Update Buttons
        UpdateButtonText();
        UpdateResetButton();

        // 6. Update DropDown
        UpdateDropdownVisuals();
    }

    public void UpdateButtonText()
    {
        bool allShipsValid = true;

        // Checking all ships if they have sufficient fuel
        foreach (var ship in allShips)
        {
            if (ship.GetRemainingFuel() < 0)
            {
                allShipsValid = false;
                break;
            }
        }
        playButton.interactable = allShipsValid;

        // Update the button based on the ships' fuel
        if (allShipsValid)
        {
            buttonText.text = "START";
            buttonText.color = Color.black;
            buttonText.fontSize = 50;
        }
        else
        {
            buttonText.text = "Insufficient Fuel!";
            buttonText.color = Color.red;
            buttonText.fontSize = 35;
            playButton.interactable = false;
        }

        // Show the caution sign if any ship has caution sign
        if (cautionImage != null)
        {
            cautionImage.SetActive(!allShipsValid);
        }
    }

    public void UpdateResetButton()
    {
        if (currentShip.GetRemainingFuel() == currentShip.maxFuel)
        {
            resetButton.interactable = false;
        }
        else
        {
            resetButton.interactable = true;
        }
    }
    void UpdateDropdownVisuals()
    {
        // 1. Loop through all ships
        for (int i = 0; i < allShips.Count; i++)
        {
            PlayerControllerScript ship = allShips[i];

            // 2. Calculate Fuel
            float fuel = ship.GetRemainingFuel();

            // 3. Get the Clean Name (using your existing function)
            string cleanName = GetCleanShipName(ship.name);

            // 4. Apply Rich Text Color if fuel is negative
            if (fuel < 0)
            {
                // Text becomes Red
                shipSelector.options[i].text = $"<color=red>{cleanName} !</color>";
            }
            else
            {
                // Text stays standard
                shipSelector.options[i].text = cleanName;
            }
        }

        // 5. IMPORTANT: Refresh the label currently shown on the closed dropdown
        shipSelector.RefreshShownValue();
    }
}