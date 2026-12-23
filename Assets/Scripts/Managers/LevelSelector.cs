using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    [Header("Level Buttons")]
    [SerializeField] private LevelButton[] levelButtons;

    [Header("Settings")]
    [SerializeField] private int totalLevels = 12; // Общее количество уровней

    private void Start()
    {
        ProgressManager.Load();
        InitializeLevelButtons();
    }

    private void InitializeLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            // i=0 → уровень 1, i=1 → уровень 2, и т.д.
            int levelNumber = i + 1;
            levelButtons[i].Initialize(levelNumber);
        }
    }

    public void ToMenu()
    {
        SceneManager.LoadScene(0); // Главное меню
    }
}