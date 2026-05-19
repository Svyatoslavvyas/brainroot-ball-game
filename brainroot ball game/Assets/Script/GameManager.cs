using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coins = 0;
    public int totalCoins = 10;

    // UI
    public Text coinText;
    public Text timerText;
    public Text levelCompleteText;

    // Победа
    public int coinsRequiredToWin = 10;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        totalCoins = FindObjectsOfType<CoinPickup>().Length;
        coinsRequiredToWin = totalCoins;

        UpdateCoinUI();

        if (levelCompleteText != null)
        {
            levelCompleteText.gameObject.SetActive(false);
        }
    }

    public void AddCoin(int amount)
    {
        coins += amount;

        UpdateCoinUI();

        if (coins >= coinsRequiredToWin)
        {
            if (levelCompleteText != null)
            {
                levelCompleteText.gameObject.SetActive(true);
                levelCompleteText.text = "YOU WIN!";
            }

            Time.timeScale = 0f;
        }
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = coins + "/" + totalCoins;
        }
    }
}