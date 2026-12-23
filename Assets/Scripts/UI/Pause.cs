using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Управляет логикой паузы в игре: активация/деактивация панели паузы и переход в меню.
/// </summary>
public class Pause : MonoBehaviour
{
    /// <summary>
    /// Панель паузы, которая отображается при остановке игры.
    /// </summary>
    [SerializeField] private GameObject pausePanel;

    /// <summary>
    /// Инициализация компонента. Скрывает панель паузы при запуске.
    /// </summary>
    private void Awake()
    {
        pausePanel.SetActive(false);
    }

    /// <summary>
    /// Активирует режим паузы: останавливает время и отображает панель паузы.
    /// </summary>
    public void SetPause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    /// <summary>
    /// Отключает режим паузы: скрывает панель паузы и продолжает игру.
    /// </summary>
    public void PauseOff()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }

    /// <summary>
    /// Переходит в главное меню, загружая сцену с индексом 1.
    /// Также восстанавливает нормальное течение времени.
    /// </summary>
    public void ToMenu()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
    }
}
