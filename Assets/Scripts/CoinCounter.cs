using UnityEngine;
using TMPro;

public class CoinCounter : MonoBehaviour
{
    public static CoinCounter Instance;

    [Header("UI")]
    public TMP_Text coinText;
    //public TMP_Text highScoreText; // Separate text field for High Score

    private int coins = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        coins = 0; // Starts at 0 each run so current score can beat the high score
        UpdateUI();
    }

    public void AddCoin(int amount)
    {
        coins += amount;

        // Check if current score beats the saved high score
      

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = $"{coins}";
        }

      
    }

    public int GetCoins()
    {
        return coins;
    }


}


