using UnityEngine;
using TMPro;
using NUnit.Framework.Internal;

public class CoinCounter : MonoBehaviour
{
    public static CoinCounter Instance;

    [Header("UI")]
    private TextMeshProUGUI coinText;
    //public TMP_Text highScoreText; // Separate text field for High Score

    private int coins = 0;
    public int coinMultiplier;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        coinMultiplier = 1;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount * coinMultiplier;
        UpdateUI();
    }

    private void UpdateUI()
    {
        UIManager.instance.coinCounterText.text = coins.ToString();
    }
}


