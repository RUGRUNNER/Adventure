using UnityEngine;

/// <summary>
/// Червь-противник, наносит урон игроку при столкновении и может умереть после получения урона.
/// Наследуется от базового класса Entity.
/// </summary>
public class Worm : Entity
{
    #region Unity Callbacks

    /// <summary>
    /// Инициализация: задаёт начальное количество жизней червю.
    /// </summary>
    private void Awake()
    {
        lives = 2;
    }



    /// <summary>
    /// Обрабатывает столкновение червя с другими объектами.
    /// Если это игрок, наносит ему урон, уменьшает собственные жизни и логирует оставшиеся жизни.
    /// Если жизни червя опускаются ниже 1, вызывает метод смерти <see cref="Die"/>.
    /// </summary>
    /// <param name="collision">Информация о столкновении.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Наносим урон игроку при столкновении
        if (collision.gameObject == Player.Instance.gameObject)
        {
            Player.Instance.GetDamage();
            lives--;
            Debug.Log("У червя осталось жизней: " + lives);
        }

        // Проверяем, не исчерпаны ли жизни червя
        if (lives < 1)
        {
            Die();
        }
    }

    #endregion
}
