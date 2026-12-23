using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Данные прогресса отдельного уровня.
/// </summary>
[System.Serializable]
public class LevelProgress
{
    public int levelIndex;      // Номер уровня (1, 2, 3...)
    public int starsEarned;     // Звёзды (0-3)
    public bool isUnlocked;     // Открыт ли уровень
    public List<string> collectedCoins = new List<string>();

    public LevelProgress(int index)
    {
        levelIndex = index;
        starsEarned = 0;
        isUnlocked = false;
    }
}

/// <summary>
/// Глобальные данные сохранения прогресса.
/// </summary>
[System.Serializable]
public class ProgressData
{
    /// <summary>
    /// Последний достигнутый уровень (для обратной совместимости и быстрого доступа).
    /// Обновляется автоматически при сохранении прохождения.
    /// </summary>
    public int levelReached = 1;

    /// <summary>
    /// Детальный прогресс по каждому уровню
    /// </summary>
    public List<LevelProgress> levels = new List<LevelProgress>();

    public LevelProgress GetLevelProgress(int levelIndex)
    {
        var progress = levels.Find(p => p.levelIndex == levelIndex);
        if (progress == null)
        {
            progress = new LevelProgress(levelIndex);
            levels.Add(progress);
        }
        return progress;
    }

    /// <summary>
    /// Обновляет levelReached на основе разблокированных уровней.
    /// Вызывается после сохранения прогресса.
    /// </summary>
    public void UpdateLevelReached()
    {
        int maxUnlocked = 1; // Уровень 1 всегда открыт
        foreach (var lvl in levels)
        {
            if (lvl.isUnlocked && lvl.levelIndex > maxUnlocked)
                maxUnlocked = lvl.levelIndex;
        }
        levelReached = maxUnlocked;
    }
}

/// <summary>
/// Адаптер для обратной совместимости.
/// Перенаправляет вызовы из старого JSON-кода в новый SQLite-менеджер.
/// </summary>
public static class ProgressManager
{
    private static bool _isInitialized = false;
    private static readonly object _lock = new object();

    public static ProgressDataProxy Data { get; } = new ProgressDataProxy();

    /// <summary>
    /// Явная инициализация. Вызывать в Awake() первого менеджера сцены.
    /// </summary>
    public static void Load()
    {
        lock (_lock)
        {
            if (_isInitialized) return;
            _isInitialized = true;
        }

        try
        {
            DatabaseManager.Initialize();
            DatabaseManager.MigrateFromJson();
            Debug.Log("[ProgressManager] Система сохранений готова (SQLite)");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[ProgressManager] Ошибка инициализации: {e.Message}\n{e.StackTrace}");
            DatabaseManager.ResetDatabase();
        }
    }

    public static void Save() { } // SQLite сохраняет автоматически

    public static void SaveLevelCompletion(int levelIndex, int starsEarned)
    {
        EnsureInit();
        DatabaseManager.SaveLevelCompletion(levelIndex, starsEarned);
    }

    public static int GetLevelStars(int levelIndex)
    {
        EnsureInit();
        return DatabaseManager.GetLevelStars(levelIndex);
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        EnsureInit();
        return DatabaseManager.IsLevelUnlocked(levelIndex);
    }

    public static void ResetProgress()
    {
        EnsureInit();
        DatabaseManager.ResetDatabase();
        Debug.Log("[ProgressManager] Прогресс сброшен");
    }

    private static void EnsureInit()
    {
        if (!_isInitialized) Load();
    }

#if UNITY_EDITOR
    public static void ExportForSQLite()
    {
        string json = DatabaseManager.ExportToJson();
        string path = System.IO.Path.Combine(Application.persistentDataPath, "export_from_sqlite.json");
        System.IO.File.WriteAllText(path, json);
        Debug.Log($"✅ Экспорт: {path}");
    }
#endif
}

public class ProgressDataProxy
{
    public int levelReached
    {
        get => int.TryParse(DatabaseManager.GetSetting("level_reached", "1"), out var r) ? r : 1;
        set => DatabaseManager.SaveSetting("level_reached", value.ToString());
    }

    public List<LevelProgress> levels
    {
        get
        {
            var sqlLevels = DatabaseManager.GetAllUnlockedLevels();
            var result = new List<LevelProgress>();
            foreach (var sql in sqlLevels) result.Add(sql.ToJsonModel());
            return result;
        }
    }
}