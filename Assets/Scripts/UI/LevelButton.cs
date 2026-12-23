using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text levelNumberText;

    [Header("Stars Display (Images)")]
    [SerializeField] private Image[] starImages; // 3 элемента: Star1, Star2, Star3
    [SerializeField] private Sprite starFilledSprite;  // Спрайт полной звезды ⭐
    [SerializeField] private Sprite starEmptySprite;   // Спрайт пустой звезды ☆ (опционально)

    [Header("Settings")]
    [SerializeField] private int levelIndex; // Номер уровня (1, 2, 3...)

    private bool isUnlocked = false;
    private int currentStars = 0;

    /// <summary>
    /// Инициализация кнопки при старте сцены
    /// </summary>
    public void Initialize(int index)
    {
        levelIndex = index;

        // Устанавливаем номер уровня на кнопке
        if (levelNumberText != null)
            levelNumberText.text = levelIndex.ToString();

        // Загружаем состояние из системы сохранений
        isUnlocked = ProgressManager.IsLevelUnlocked(levelIndex);
        currentStars = ProgressManager.GetLevelStars(levelIndex);

        // Настраиваем кнопку
        if (button != null)
        {
            button.interactable = isUnlocked;

            if (!isUnlocked)
            {
                var colors = button.colors;
                colors.normalColor = new Color(0.5f, 0.5f, 0.5f, 0.7f);
                button.colors = colors;
            }
        }

        // Отображаем звёзды
        UpdateStarsDisplay();
    }

    /// <summary>
    /// Обновление отображения звёзд через Images
    /// </summary>
    private void UpdateStarsDisplay()
    {
        if (starImages == null || starImages.Length == 0)
            return;

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null) continue;

            if (i < currentStars && isUnlocked)
            {
                // Показываем полную звезду
                if (starFilledSprite != null)
                    starImages[i].sprite = starFilledSprite;
                starImages[i].enabled = true;
                starImages[i].color = Color.white; // Убираем прозрачность
            }
            else
            {
                // Показываем пустую звезду ИЛИ скрываем
                if (starEmptySprite != null && isUnlocked)
                {
                    starImages[i].sprite = starEmptySprite;
                    starImages[i].enabled = true;
                    starImages[i].color = new Color(1f, 1f, 1f, 0.5f); // Полупрозрачная
                }
                else
                {
                    // Просто скрываем звезду
                    starImages[i].enabled = false;
                }
            }
        }
    }

    /// <summary>
    /// Вызывается при нажатии на кнопку уровня
    /// </summary>
    public void OnLevelSelected()
    {
        if (!isUnlocked) return;

        // levelIndex = 1 → BuildIndex = 2 (если Level_1 стоит вторым в списке сцен)
        int buildIndex = levelIndex + 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);

        // Очищаем аудио, если нужно
        var audioSource = GameObject.Find("Audio Source");
        if (audioSource != null)
            Destroy(audioSource);
    }

    /// <summary>
    /// Обновить звёзды после возврата из уровня (опционально)
    /// </summary>
    public void RefreshStars()
    {
        currentStars = ProgressManager.GetLevelStars(levelIndex);
        UpdateStarsDisplay();
    }
}