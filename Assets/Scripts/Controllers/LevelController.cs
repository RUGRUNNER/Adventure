using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    [Header("Level Info")]
    [SerializeField] private int totalCoinsOnLevel = 0;
    [SerializeField] private int totalEnemiesOnLevel = 0;

    private int enemiesDefeated = 0;
    private int coinsCollected = 0;
    private bool playerTookDamage = false;
    private bool levelCompleted = false;

    public static LevelController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        InitializeLevel();
    }

    public void InitializeLevel()
    {
        enemiesDefeated = 0;
        coinsCollected = 0;
        playerTookDamage = false;
        levelCompleted = false;

        // Автоподсчёт врагов, если не задан вручную
        if (totalEnemiesOnLevel == 0)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); // ← Проверьте тег!
            totalEnemiesOnLevel = enemies.Length;
            Debug.Log($"Всего врагов на уровне: {totalEnemiesOnLevel}");
        }

        if (Player.Instance != null)
        {
            Player.Instance.ResetCoinCounter();
            Player.Instance.TotalCoinsOnLevel = totalCoinsOnLevel;
        }
    }

    public void OnCoinCollected()
    {
        coinsCollected++;
        Debug.Log($"Монет собрано: {coinsCollected}/{totalCoinsOnLevel}");
    }

    public void EnemiesCount()
    {
        if (levelCompleted) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enemy");
        int enemiesOnScene = enemies.Length;
        enemiesDefeated = totalEnemiesOnLevel - enemiesOnScene;

        Debug.Log($"Врагов на сцене: {enemiesOnScene}, Убито: {enemiesDefeated}/{totalEnemiesOnLevel}");

        if (enemiesOnScene == 0 && totalEnemiesOnLevel > 0)
        {
            CompleteLevel();
        }
    }

    public void PlayerTookDamage()
    {
        playerTookDamage = true;
        Debug.Log("Игрок получил урон!");
    }

    private void CompleteLevel()
    {
        if (levelCompleted) return;
        levelCompleted = true;

        Debug.Log("=== УРОВЕНЬ ЗАВЕРШЁН! ===");

        // 1. Рассчитываем звёзды
        int stars = CalculateStars();
        Debug.Log($"Получено звёзд: {stars}/3");

        // 2. Определяем НОМЕР уровня из индекса сцены
        // BuildIndex: 2=Level_1, 3=Level_2 → levelNumber = buildIndex - 1
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
        int levelNumber = currentBuildIndex - 1; // ← Ключевая формула!

        Debug.Log($"[LevelController] Завершён уровень #{levelNumber} (BuildIndex: {currentBuildIndex})");

        // 3. Сохраняем прогресс (ОДИН РАЗ!)
        ProgressManager.SaveLevelCompletion(levelNumber, stars);

        // 4. Показываем панель победы
        if (WinPanel.Instance != null)
        {
            WinPanel.Instance.ShowPanel(stars);
        }
        else
        {
            Debug.LogError("⚠️ WinPanel не найден! Проверьте, что скрипт висит на активном GameObject в Canvas.");
        }

        // 5. Останавливаем игрока (опционально)
        if (Player.Instance != null)
        {
            Player.Instance.SetWinPanel(); // ← Уберите Invoke, если не нужна задержка
        }
    }

    private int CalculateStars()
    {
        int stars = 0;

        // ⭐ Звезда 1: Все враги убиты
        if (totalEnemiesOnLevel > 0 && enemiesDefeated >= totalEnemiesOnLevel)
            stars++;

        // ⭐ Звезда 2: Игрок не получал урона
        if (!playerTookDamage)
            stars++;

        // ⭐ Звезда 3: Все монеты собраны
        if (totalCoinsOnLevel > 0 && coinsCollected >= totalCoinsOnLevel)
            stars++;

        return Mathf.Clamp(stars, 0, 3); // Гарантируем диапазон 0-3
    }

    /// <summary>
    /// Публичный метод для возврата в меню выбора уровней (вызывается из WinPanel)
    /// </summary>
    public void ReturnToLevelSelector()
    {
        SceneManager.LoadScene("Levels"); // Или индекс 1, если "Levels" на позиции 1
    }
}