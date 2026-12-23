using SQLite;
using System;
using System.Collections.Generic;

/// <summary>
/// Модель уровня для SQLite (заменяет LevelProgress)
/// </summary>
[Table("level_progress")]
public class LevelProgressSql
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public int LevelIndex { get; set; }  // Номер уровня: 1, 2, 3...

    public int StarsEarned { get; set; } = 0;  // 0-3

    public bool IsUnlocked { get; set; } = false;

    public string CollectedCoinsJson { get; set; } = "[]";  // JSON-массив для списков

    public DateTime LastPlayed { get; set; } = DateTime.UtcNow;

    // Конструкторы
    public LevelProgressSql() { }

    public LevelProgressSql(int levelIndex)
    {
        LevelIndex = levelIndex;
        IsUnlocked = (levelIndex == 1);  // Уровень 1 открыт по умолчанию
    }

    // Конвертация из старой модели
    public static LevelProgressSql FromJsonModel(LevelProgress jsonModel)
    {
        return new LevelProgressSql(jsonModel.levelIndex)
        {
            StarsEarned = jsonModel.starsEarned,
            IsUnlocked = jsonModel.isUnlocked,
            CollectedCoinsJson = UnityEngine.JsonUtility.ToJson(jsonModel.collectedCoins),
            LastPlayed = DateTime.UtcNow
        };
    }

    // Конвертация в старую модель (для обратной совместимости)
    public LevelProgress ToJsonModel()
    {
        var coins = string.IsNullOrEmpty(CollectedCoinsJson)
            ? new List<string>()
            : UnityEngine.JsonUtility.FromJson<List<string>>(CollectedCoinsJson);

        return new LevelProgress(LevelIndex)
        {
            starsEarned = StarsEarned,
            isUnlocked = IsUnlocked,
            collectedCoins = coins
        };
    }
}

/// <summary>
/// Глобальные настройки игры (опционально)
/// </summary>
[Table("game_settings")]
public class GameSettingsSql
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Key { get; set; }  // Например: "music_volume", "last_level"

    public string Value { get; set; }  // Значение в строковом формате

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}