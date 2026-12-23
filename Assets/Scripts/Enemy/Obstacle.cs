using UnityEngine;

/// <summary>
/// Препятствие, от которого игрок получает урон при столкновении.
/// Наследуется от базового класса Entity.
/// </summary>
public class Obstacle : Entity
{
    #region Unity Callbacks

    /// <summary>
    /// Инициализация: задаёт начальное количество жизней препятствию.
    /// </summary>
    private void Awake()
    {
        lives = 2;
    }



    #endregion

    #region Collision Handling

    /// <summary>
    /// Обрабатывает столкновение с другими объектами.
    /// Если объект — игрок, наносит ему урон.
    /// Если жизни препятствия опустились ниже 1, вызывает его уничтожение.
    /// </summary>
    /// <param name="collision">Информация о столкновении.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == Player.Instance.gameObject)
        {
            Player.Instance.GetDamage();
        }

        if (lives < 1)
        {
            Die();
        }
    }

    #endregion
}
