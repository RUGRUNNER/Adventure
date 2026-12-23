using Pathfinding;
using UnityEngine;

/// <summary>
/// Враг, который летает и преследует игрока, используя AIPath из пакета A* Pathfinding.
/// Наследуется от базового класса Entity.
/// </summary>
public class FlyingMonster : Entity
{
    #region Fields

    /// <summary>
    /// Спррайт рендерер для отражения вектора скорости (флип по X).
    /// </summary>
    private SpriteRenderer sprite;

    /// <summary>
    /// Компонент AIPath, отвечающий за движение монстра по установленному графу.
    /// </summary>
    [SerializeField] private AIPath aiPath;

    #endregion

    #region Unity Callbacks

    /// <summary>
    /// Инициализирует ссылки на компоненты и задаёт начальное количество жизней.
    /// </summary>
    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        lives = 5;
    }

    /// <summary>
    /// Обновляет состояние каждого кадра: переворачивает спрайт по направлению движения.
    /// </summary>
    private void Update()
    {
        // Флип по горизонтали, когда скорость по X отрицательная или близка к нулю
        sprite.flipX = aiPath.desiredVelocity.x <= 0.01f;
    }

    #endregion

    #region Collision Handling

    /// <summary>
    /// Обрабатывает столкновения монстра с другими объектами.
    /// Если это игрок, наносит ему урон.
    /// Если жизни монстра меньше 1, вызывает его смерть.
    /// </summary>
    /// <param name="collision">Информация о столкновении.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Если столкнулись с игроком, наносим урон
        if (collision.gameObject == Player.Instance.gameObject)
        {
            Player.Instance.GetDamage();
        }

        // Если у монстра закончились жизни — умираем
        if (lives < 1)
        {
            Die();
        }
    }

    #endregion
}
