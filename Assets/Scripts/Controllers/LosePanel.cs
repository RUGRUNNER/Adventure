using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Обработчик кнопок панели проигрыша (Lose Panel).
/// Позволяет перезапустить уровень или вернуться в главное меню.
/// </summary>
public class LosePanel : MonoBehaviour
{
    /// <summary>
    /// Перезапускает текущий уровень.
    /// Загружает текущую активную сцену заново и восстанавливает нормальное время игры.
    /// </summary>
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    /// <summary>
    /// Переход в главное меню.
    /// Загружает сцену с индексом 0 и восстанавливает нормальное время игры.
    /// </summary>
    public void ToMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }
}
