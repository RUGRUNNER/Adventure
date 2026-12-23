using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : MonoBehaviour
{
    #region Singleton
    public static WinPanel Instance { get; private set; }

    private void Awake()
    {
        // Гарантируем единственный экземпляр
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Скрываем панель, но НЕ отключаем GameObject!
        // Это позволяет Awake() выполниться, а Instance инициализироваться.
        gameObject.SetActive(false);
    }
    #endregion

    #region Fields
    [Header("UI Elements")]
    [SerializeField] private Image[] starImages;
    [SerializeField] private Sprite starEmpty;
    [SerializeField] private Sprite starFull;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button nextLevelButton;
    #endregion

    #region UI Methods
    public void ShowPanel(int starsEarned)
    {
        gameObject.SetActive(true);
        ShowStars(starsEarned);

        // Блокируем кнопку "Дальше", если это последний уровень
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextLevelButton != null)
            nextLevelButton.interactable = (next < SceneManager.sceneCountInBuildSettings);
    }

    public void ShowStars(int stars)
    {
        stars = Mathf.Clamp(stars, 0, 3);
        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i].sprite = (i < stars) ? starFull : starEmpty;
            starImages[i].enabled = true;
        }
    }

    public void HideStars()
    {
        foreach (var star in starImages)
            star.enabled = false;
    }
    #endregion

    #region Button Actions
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void ToMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(next);
            Time.timeScale = 1;
        }
    }
    #endregion
}