using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    private Slider healthSlider;
    private Entity entity;
    private Transform parentTransform;
    private Camera mainCamera;
    private Image fillImage; // Кэшируем ссылку на Image

    [Header("Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private bool faceCamera = true;
    [SerializeField] private bool hideWhenFull = false;
    [SerializeField] private float damageFlashDuration = 0.3f; // Увеличил для заметности

    private int lastValue;
    private bool isFlashing;
    private Color defaultColor;
    private bool isInitialized = false;

    private void Awake()
    {
        // 1. Ищем Slider среди дочерних объектов
        healthSlider = GetComponentInChildren<Slider>();
        if (healthSlider == null)
        {
            Debug.LogError($"[EnemyHealthBar] ❌ Не найден Slider в {gameObject.name}!");
            Destroy(this);
            return;
        }

        // 2. Кэшируем Image заполнения (ОБЯЗАТЕЛЬНО для визуального обновления!)
        if (healthSlider.fillRect != null)
            fillImage = healthSlider.fillRect.GetComponent<Image>();

        if (fillImage == null)
        {
            Debug.LogError($"[EnemyHealthBar] ❌ Не найден Image в fillRect слайдера! Проверьте иерархию Slider.");
            Destroy(this);
            return;
        }

        parentTransform = transform.parent;
        entity = parentTransform?.GetComponent<Entity>();
        mainCamera = Camera.main;

        if (entity == null)
        {
            Debug.LogError($"[EnemyHealthBar] ❌ На родителе не найден Entity!");
            Destroy(this);
            return;
        }

        defaultColor = fillImage.color;

        // 3. Фиксируем масштаб Canvas
        FixCanvasScale();

        // 4. Настраиваем слайдер (но НЕ инициализируем значения ещё!)
        healthSlider.interactable = false;
        healthSlider.wholeNumbers = true;
        healthSlider.gameObject.SetActive(true);

        // Отключаем Raycast Target
        var bgImage = healthSlider.GetComponent<Image>();
        if (bgImage != null) bgImage.raycastTarget = false;
    }

    private void Start()
    {
        // Инициализируем значения ТОЛЬКО в Start(), когда все враги уже готовы
        StartCoroutine(InitWithDelay());
    }

    private IEnumerator InitWithDelay()
    {
        // Ждём 1 кадр, чтобы все враги успели инициализировать lives
        yield return null;

        if (entity == null || healthSlider == null) yield break;

        int currentLives = entity.Lives;

        // Защита от 0 жизней
        if (currentLives <= 0)
        {
            Debug.LogWarning($"[EnemyHealthBar] ⚠️ У врага {entity.name} 0 жизней в Start! Ставлю 1.");
            currentLives = 1;
        }

        Debug.Log($"[EnemyHealthBar] ✅ Инициализация: Жизней={currentLives}");

        // Устанавливаем значения и ОБЯЗАТЕЛЬНО обновляем визуально
        healthSlider.maxValue = currentLives;
        healthSlider.value = currentLives;
        lastValue = currentLives;

        // Принудительное обновление визуала слайдера
        UpdateSliderVisuals();

        Debug.Log($"[EnemyHealthBar] Слайдер: Max={healthSlider.maxValue}, Value={healthSlider.value}, Fill={healthSlider.value / healthSlider.maxValue:P0}");

        isInitialized = true;
    }

    private void FixCanvasScale()
    {
        RectTransform rect = GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(120f, 15f);
            rect.localScale = Vector3.one * 0.01f;
            rect.anchoredPosition = Vector2.zero;
        }

        var scaler = GetComponent<CanvasScaler>();
        if (scaler != null) scaler.enabled = false;
    }

    /// <summary>
    /// Принудительно обновляет визуальное заполнение слайдера
    /// </summary>
    private void UpdateSliderVisuals()
    {
        if (healthSlider == null || fillImage == null) return;

        // Вычисляем процент заполнения
        float fillAmount = healthSlider.maxValue > 0
            ? healthSlider.value / healthSlider.maxValue
            : 0f;

        // Применяем к Image вручную (обход бага Unity)
        fillImage.fillAmount = fillAmount;

        Debug.Log($"[EnemyHealthBar] 🎨 Visual update: fillAmount={fillAmount:P0}");
    }

    private void LateUpdate()
    {
        if (!isInitialized || entity == null || healthSlider == null) return;

        int currentLives = entity.Lives;

        if (currentLives != lastValue)
        {
            Debug.Log($"[EnemyHealthBar] 🎯 HP: {lastValue} → {currentLives}");

            healthSlider.value = currentLives;

            // Принудительное обновление визуала
            UpdateSliderVisuals();

            // Проверка урона
            if (currentLives < lastValue && lastValue > 0)
            {
                Debug.Log($"[EnemyHealthBar] 🔴 УРОН! Мигание...");
                FlashDamage();
            }

            lastValue = currentLives;
        }

        // Позиционирование
        if (parentTransform != null)
        {
            transform.position = parentTransform.position + offset;

            if (faceCamera && mainCamera != null)
            {
                transform.forward = -mainCamera.transform.forward;
            }
        }
    }

    private void FlashDamage()
    {
        if (isFlashing || fillImage == null) return;
        isFlashing = true;

        // Сохраняем исходный цвет
        Color original = fillImage.color;

        // Мигание красным
        fillImage.color = Color.red;

        // Возврат цвета через корутину (надёжнее чем Invoke)
        StartCoroutine(ResetColorCoroutine(original));
    }

    private IEnumerator ResetColorCoroutine(Color targetColor)
    {
        yield return new WaitForSeconds(damageFlashDuration);

        if (fillImage != null)
            fillImage.color = targetColor;

        isFlashing = false;
    }
}