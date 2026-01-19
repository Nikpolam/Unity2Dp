using UnityEngine;
using System.Collections;

public class Spike : MonoBehaviour
{
    [Header("Настройки респавна")]
    public Vector3 respawnPoint = new Vector3(0, 0, 0); // Точка респавна
    public float respawnDelay = 2f; // Время до респавна

    [Header("Анимация после респавна")]
    public string idleStateName = "Idle"; // Название стейта Idle в Animator

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что столкнулись с игроком
        if (collision.CompareTag("Player"))
        {
            Animator animator = collision.GetComponent<Animator>();
            HeroKnight hero = collision.GetComponent<HeroKnight>();

            // Запускаем анимацию смерти
            if (animator != null)
            {
                animator.SetTrigger("Death");
            }

            // Отключаем управление игроком
            if (hero != null)
            {
                hero.enabled = false;
            }

            // Запускаем респавн
            StartCoroutine(RespawnPlayer(collision.gameObject));
        }
    }

    private IEnumerator RespawnPlayer(GameObject player)
    {
        // Ждем указанное время перед респавном
        yield return new WaitForSeconds(respawnDelay);

        // Возвращаем игрока на точку респавна
        player.transform.position = respawnPoint;

        // Включаем управление
        HeroKnight hero = player.GetComponent<HeroKnight>();
        if (hero != null)
            hero.enabled = true;

        // Сбрасываем триггер Death и возвращаем анимацию в Idle
        Animator animator = player.GetComponent<Animator>();
        if (animator != null)
        {
            animator.ResetTrigger("Death");
            animator.Play(idleStateName); // Переходим в Idle
        }
    }
}
