using UnityEngine;

/// <summary>
/// Платформа, уничтожающая любые объекты, наследуемые от <see cref="Entity"/>, при столкновении.
/// Обычно используется как "смертельная" зона (например, яма).
/// </summary>
public class LosePlatform : MonoBehaviour
{
    /// <summary>
    /// Обрабатывает столкновение с другими объектами.
    /// Если объект наследуется от <see cref="Entity"/>, вызывает его метод <c>Die()</c>.
    /// </summary>
    /// <param name="collision">Данные о столкновении.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Entity entity = collision.gameObject.GetComponent<Entity>();
        if (entity != null)
        {
            entity.Die();
        }
    }
}
