using UnityEngine;
using UnityEngine.UI; // Для обычного Text
// using TMPro; // Раскомментировать, если используешь TextMeshPro

public class PlayerCollectUI : MonoBehaviour
{
    public int coins = 0; // счетчик монет
    public Text coinText; // Для обычного Text
    // public TMP_Text coinText; // Для TextMeshPro

    private void Start()
    {
        UpdateCoinText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            coins++;
            Destroy(collision.gameObject);
            UpdateCoinText();
        }
    }

    void UpdateCoinText()
    {
        coinText.text = "Монеты: " + coins;
    }
}
