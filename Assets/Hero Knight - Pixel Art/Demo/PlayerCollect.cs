using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
    public int coins = 0; // Счетчик монет

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что столкнулись с объектом, который имеет тег "Coin"
        if (collision.CompareTag("Coin"))
        {
            coins++; // Увеличиваем счетчик
            Debug.Log("Монеты: " + coins);
            Destroy(collision.gameObject); // Удаляем монету
        }
    }
}
