using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Базовый класс для всех игровых сущностей, поддерживающий систему жизней и гибель.
/// </summary>
public class Entity : MonoBehaviour
{
    /// <summary>
    /// Количество жизней сущности. Уменьшается при получении урона.
    /// </summary>
    protected int lives;
    public int Lives => lives;

    /// <summary>
    /// Применяет урон к сущности, уменьшая количество жизней на единицу.
    /// Если жизней становится меньше единицы, вызывается <see cref="Die"/>.
    /// </summary>
    public void GetDamage()
    {
        lives--;
        if (lives < 1)
            Die();
    }

    /// <summary>
    /// Выполняет логику гибели сущности: деактивирует объект, изменяет тег и уведомляет контроллер уровня.
    /// </summary>
    public virtual void Die()
    {
        Debug.Log($"Враг {gameObject.name} умирает!");

        // Деактивируем объект
        gameObject.SetActive(false);

        // Меняем тег
        gameObject.tag = "enemy_dead";

        // Уведомляем контроллер уровня
        if (LevelController.Instance != null)
        {
            LevelController.Instance.EnemiesCount();
            Debug.Log("Уведомлен LevelController о смерти врага");
        }
        else
        {
            Debug.LogError("LevelController.Instance равен null!");
        }
    }
}
