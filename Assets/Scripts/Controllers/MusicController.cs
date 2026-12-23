using UnityEngine;

/// <summary>
/// Управляет воспроизведением музыки между сценами.
/// Использует паттерн Singleton для предотвращения дублирования и сохраняется при смене сцен.
/// </summary>
public class MusicController : MonoBehaviour
{
    /// <summary>
    /// Статическая ссылка на единственный экземпляр MusicController.
    /// </summary>
    private static MusicController instance;

    /// <summary>
    /// Проверяет наличие другого экземпляра и либо уничтожает текущий, либо сохраняет его между сценами.
    /// </summary>
    private void Awake()
    {
        // Если экземпляр уже существует, уничтожаем новый дубликат
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            // Назначаем себя и сохраняем между сценами
            instance = this;
            DontDestroyOnLoad(transform.gameObject);
        }
    }
}
