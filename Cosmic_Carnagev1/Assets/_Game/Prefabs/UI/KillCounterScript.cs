using UnityEngine;
using TMPro;

public class KillCounterScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI killCounterText;
    public int kills = 0;

    [Header("Debug")]
    public KeyCode addKey = KeyCode.K;
    public bool addOnCommand = false;

    void Update()
    {
        // Update the text of coins collected from the int
        killCounterText.text = kills.ToString();

        // Replace the code with actually collecting the coins
        if (Input.GetKeyDown(addKey))
        {
            kills++;
        }
    }

    public void KillsObtained(int killsObtained = 1)
    {
        kills += killsObtained;
    }

    public void ResetGameObject()
    {
        kills = 0;
    }
}
