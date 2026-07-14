using UnityEngine;
using TMPro;

public class CoinCounterScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI coinCounterText;
    public int coinsCollected = 0;

    [Header("Debug")]
    public KeyCode addKey = KeyCode.C;
    public bool addOnCommand = false;

    void Update()
    {
        // Update the text of coins collected from the int
        coinCounterText.text = coinsCollected.ToString();

        // Replace the code with actually collecting the coins
        if (Input.GetKeyDown(addKey))
        {
            coinsCollected++;
        }
    }

    public void CoinsCollected(int coins = 1)
    {
        coinsCollected += coins;
    }

    public void ResetGameObject()
    {
        coinsCollected = 0;
    }
}
