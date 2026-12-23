using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
        ProgressManager.Load();
    }

    public void PlayCurrentLevel()
    {
        ProgressManager.Load();

        // Находим последний разблокированный уровень
        int lastUnlockedLevel = 1; // Уровень 1 всегда открыт
        for (int i = 2; i <= 15; i++) // Проверяем уровни 2-15
        {
            if (ProgressManager.IsLevelUnlocked(i))
                lastUnlockedLevel = i;
            else
                break; // Если уровень заблокирован, следующие тоже закрыты
        }

        // Конвертируем номер уровня в индекс сцены
        // Level_1 = BuildIndex 2, Level_2 = BuildIndex 3, и т.д.
        int buildIndex = lastUnlockedLevel + 1;

        Debug.Log($"[MainMenu] Загрузка уровня #{lastUnlockedLevel} (BuildIndex: {buildIndex})");
        SceneManager.LoadScene(buildIndex);
    }

    public void OpenLevelList()
    {
        SceneManager.LoadScene(1); // "Levels" сцена на позиции 1
    }

    public void DeleteAllSaves()
    {
        ProgressManager.ResetProgress();
        Debug.Log("✅ Сохранения сброшены. Уровень 1 открыт.");
    }
}