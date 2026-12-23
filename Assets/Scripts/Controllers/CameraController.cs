using UnityEngine;

/// <summary>
/// Управляет следованием камеры за игроком с заданным вертикальным смещением и плавным движением.
/// </summary>
public class CameraController : MonoBehaviour
{
    /// <summary>
    /// Ссылка на объект игрока, за которым следует камера.
    /// Если не установлена вручную, будет найдена автоматически.
    /// </summary>
    [SerializeField] private Transform player;

    /// <summary>
    /// Промежуточное значение позиции камеры.
    /// </summary>
    private Vector3 pos;

    /// <summary>
    /// Проверяет наличие ссылки на игрока и назначает её, если необходимо.
    /// </summary>
    private void Awake()
    {
        if (!player)
        {
            player = FindFirstObjectByType<Player>()?.transform;
        }
    }

    /// <summary>
    /// Обновляет позицию камеры каждый кадр, плавно следуя за игроком с небольшим смещением по Y.
    /// </summary>
    private void Update()
    {
        pos = player.position;
        pos.z = -10f;    // Фиксированная глубина для камеры
        pos.y += 3f;     // Смещение вверх, чтобы камера не была строго по центру

        transform.position = Vector3.Lerp(transform.position, pos, Time.deltaTime);
    }
}
