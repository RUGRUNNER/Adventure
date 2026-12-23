using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private AudioSource collectSound;
    [SerializeField] private string coinId;

    private bool isCollected = false;

    private void Awake()
    {
        if (collectSound == null)
            collectSound = GetComponent<AudioSource>();

        if (string.IsNullOrEmpty(coinId))
            coinId = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        // Проверяем тег игрока
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Монета подобрана!"); // Для отладки
            Collect();
        }
    }

    public void Collect()
    {
        if (isCollected) return;

        isCollected = true;

        // Проигрываем звук
        if (collectSound != null)
            collectSound.Play();

        // Уведомляем LevelController
        if (LevelController.Instance != null)
        {
            LevelController.Instance.OnCoinCollected();
            Debug.Log("Уведомлен LevelController о сборе монеты");
        }

        // Уведомляем Player
        if (Player.Instance != null)
        {
            Player.Instance.OnCoinCollected();
        }

        // Отключаем коллайдер и спрайт
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        // Уничтожаем объект
        Destroy(gameObject, 0.3f);
    }

    public string GetCoinId() => coinId;
}