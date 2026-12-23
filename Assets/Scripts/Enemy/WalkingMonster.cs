using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Монстр, который ходит туда-сюда по платформе, меняя направление при препятствии.
/// Наследуется от базового класса Entity.
/// </summary>
public class WalkingMonster : Entity
{
    #region Fields

    /// <summary>
    /// Скорость передвижения монстра.
    /// </summary>
    //private float speed = 0.1f;

    /// <summary>
    /// Текущее направление движения (вдоль локальной оси X).
    /// </summary>
    private Vector3 dir;

    /// <summary>
    /// Спррайт рендерер для поворота монстра лицом по направлению движения.
    /// </summary>
    private SpriteRenderer sprite;

    /// <summary>
    /// Rigidbody2D для физического контроля (не используется в текущей реализации).
    /// </summary>
    private Rigidbody2D rb;

    #endregion

    #region Unity Callbacks

    /// <summary>
    /// Инициализация компонентов монстра.
    /// </summary>
    private void Awake()
    {

        sprite = GetComponentInChildren<SpriteRenderer>();


        lives = 3;


        dir = transform.right;
    }

    private void Start()
    {

    }

    /// <summary>
    /// В каждом кадре выполняет логику передвижения.
    /// </summary>
    private void Update()
    {
        Move();
    }

    #endregion

    #region Movement

    /// <summary>
    /// Перемещает монстра в текущем направлении.
    /// Если на передней позиции обнаруживается коллайдер, направление инвертируется.
    /// </summary>
    private void Move()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + transform.up * 0.1f + transform.right * dir.x * 0.7f, -0.1f);
        if (colliders.Length > 0) dir *= -1;

        transform.position = Vector3.MoveTowards(transform.position, transform.position + dir, Time.deltaTime);
        sprite.flipX = dir.x > 0.0f;

    }

    #endregion

    #region Collision Handling

    /// <summary>
    /// Обрабатывает столкновение с другими объектами.
    /// Наносит урон игроку при контакте.
    /// </summary>
    /// <param name="collision">Информация о столкновении.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == Player.Instance.gameObject)
        {
            Player.Instance.GetDamage();
        }
    }

    #endregion
}
