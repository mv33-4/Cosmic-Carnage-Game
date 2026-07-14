using System.Collections.Generic;
using UnityEngine;

public class ShipChangerScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject shipChangerUI;

    private PlayerControllerScript currentShip;
    private CameraFollowScript cameraFollow;

    private List<GameObject> ships;

    void Awake()
    {
        // Turning the ship changer UI off
        shipChangerUI = GameObject.Find("ShipChanger");
        shipChangerUI.SetActive(false);

        cameraFollow = Camera.main.GetComponent<CameraFollowScript>();

        // Finding all the ships on the map
        ships = new()
        {
            GameObject.Find("Player_Attacker"),
            GameObject.Find("Player_Healer"),
            GameObject.Find("Player_MotherShip"),
            GameObject.Find("Player_Speedster"),
            GameObject.Find("Player_Tank")
        };

        // Disabling all the ships for safety (isControlled = false)
        for (int i = 0; i < ships.Count; i++)
        {
            GameObject ship = ships[i];
            if (!ship) continue;
            PlayerControllerScript playerControllerScript = ship.GetComponent<PlayerControllerScript>();
            playerControllerScript.isControlled = false;
        }

        // Eneabling MotherShip as the starting ship
        SelectShipByNumber(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (shipChangerUI.activeInHierarchy)
            {
                CloseUI(); // Close the UI if pressed again
                return;
            }

            shipChangerUI.SetActive(true);
        }
    }

    public void SelectShip(PlayerControllerScript newShip)
    {
        if (newShip == null) return;

        // Disable old ship and enable auto-pilot (AI)
        if (currentShip != null)
        {
            currentShip.isControlled = false;
            currentShip.isAIControlled = true;
            currentShip.GetComponent<Rigidbody2D>().velocity = Vector2.zero;

            GameObject ringObjectOld = currentShip.transform.Find("TechnoRing").gameObject;
            ringObjectOld.SetActive(false);
        }

        // Enable new ship
        currentShip = newShip;
        currentShip.isControlled = true;
        currentShip.isAIControlled = false;

        GameObject ringObjectNew = currentShip.transform.Find("TechnoRing").gameObject;
        ringObjectNew.SetActive(true);

        // Close the UI
        CloseUI();
    }

    public void SelectShipByNumber(int shipIndex)
    {
        if (shipIndex >= ships.Count) return;

        GameObject ship = ships[shipIndex];
        if (ship == null) return;

        PlayerControllerScript playerControllerScript = ship.GetComponent<PlayerControllerScript>();
        SelectShip(playerControllerScript);
    }

    public void CloseUI()
    {
        shipChangerUI.SetActive(false);
        currentShip.isControlled = true;
    }
}
