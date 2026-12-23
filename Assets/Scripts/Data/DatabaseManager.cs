using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class DatabaseManager
{
    private static SQLiteConnection _db;
    private static bool _isReady;
    private static readonly object _lock = new object();

    private static string DbPath => Path.Combine(Application.persistentDataPath, "combat_dash.db");

    /// <summary>
    /// Безопасная инициализация БД. Вызывать явно один раз.
    /// </summary>
    public static void Initialize()
    {
        if (_isReady) return;

        lock (_lock)
        {
            if (_isReady) return;

            try
            {
                // Если файл есть, проверяем его целостность
                if (File.Exists(DbPath) && IsCorrupted(DbPath))
                {
                    Debug.LogWarning("[DatabaseManager] Обнаружена повреждённая БД. Создаю новую.");
                    File.Delete(DbPath);
                }

                _db = new SQLiteConnection(DbPath);
                _db.CreateTable<LevelProgressSql>();
                _db.CreateTable<GameSettingsSql>();
                _isReady = true;

                // Подписываемся на закрытие при выходе из Play Mode / приложения
                Application.quitting += DisposeConnection;

                Debug.Log($"[DatabaseManager] БД готова: {DbPath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[DatabaseManager] Критическая ошибка инициализации БД: {e.Message}");
                throw;
            }
        }
    }

    /// <summary>
    /// Проверяет, не повреждён ли файл SQLite
    /// </summary>
    private static bool IsCorrupted(string path)
    {
        try
        {
            using var test = new SQLiteConnection(path);
            test.Table<LevelProgressSql>().FirstOrDefault();
            return false;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>
    /// Закрывает соединение и освобождает файл
    /// </summary>
    private static void DisposeConnection()
    {
        lock (_lock)
        {
            if (_db != null)
            {
                try { _db.Close(); _db.Dispose(); } catch { }
                _db = null;
            }
            _isReady = false;
            Application.quitting -= DisposeConnection;
        }
    }

    private static SQLiteConnection Db
    {
        get
        {
            if (!_isReady) Initialize();
            return _db;
        }
    }

    #region Level Operations

    public static LevelProgressSql GetLevelProgress(int levelIndex)
    {
        lock (_lock)
        {
            var progress = Db.Table<LevelProgressSql>().FirstOrDefault(p => p.LevelIndex == levelIndex);
            if (progress == null)
            {
                progress = new LevelProgressSql(levelIndex);
                SaveLevelProgress(progress);
            }
            return progress;
        }
    }

    public static void SaveLevelProgress(LevelProgressSql progress)
    {
        lock (_lock)
        {
            progress.LastPlayed = DateTime.UtcNow;
            var existing = Db.Table<LevelProgressSql>().FirstOrDefault(p => p.LevelIndex == progress.LevelIndex);
            if (existing != null)
            {
                progress.Id = existing.Id;
                Db.Update(progress);
            }
            else
            {
                Db.Insert(progress);
            }
        }
    }

    public static void SaveLevelCompletion(int levelIndex, int starsEarned)
    {
        var progress = GetLevelProgress(levelIndex);
        if (starsEarned > progress.StarsEarned)
        {
            progress.StarsEarned = starsEarned;
            SaveLevelProgress(progress);
        }

        var next = GetLevelProgress(levelIndex + 1);
        if (!next.IsUnlocked)
        {
            next.IsUnlocked = true;
            SaveLevelProgress(next);
        }
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex == 1) return true;
        return GetLevelProgress(levelIndex).IsUnlocked;
    }

    public static int GetLevelStars(int levelIndex)
    {
        return GetLevelProgress(levelIndex).StarsEarned;
    }

    public static List<LevelProgressSql> GetAllUnlockedLevels()
    {
        lock (_lock)
        {
            return Db.Table<LevelProgressSql>().Where(p => p.IsUnlocked).OrderBy(p => p.LevelIndex).ToList();
        }
    }

    #endregion

    #region Settings & Migration

    public static void SaveSetting(string key, string value)
    {
        lock (_lock)
        {
            var setting = Db.Table<GameSettingsSql>().FirstOrDefault(s => s.Key == key);
            if (setting != null)
            {
                setting.Value = value;
                setting.UpdatedAt = DateTime.UtcNow;
                Db.Update(setting);
            }
            else
            {
                Db.Insert(new GameSettingsSql { Key = key, Value = value });
            }
        }
    }

    public static string GetSetting(string key, string defaultValue = "")
    {
        lock (_lock)
        {
            var setting = Db.Table<GameSettingsSql>().FirstOrDefault(s => s.Key == key);
            return setting?.Value ?? defaultValue;
        }
    }

    /// <summary>
    /// Безопасная миграция: выполняется только если в БД нет данных и есть JSON
    /// </summary>
    public static void MigrateFromJson()
    {
        // Если миграция уже выполнена или БД не пуста — пропускаем
        if (GetSetting("migrated_from_json", "0") == "1") return;
        if (GetAllUnlockedLevels().Count > 0)
        {
            SaveSetting("migrated_from_json", "1");
            return;
        }

        string jsonPath = Path.Combine(Application.persistentDataPath, "progress.json");
        if (!File.Exists(jsonPath))
        {
            SaveSetting("migrated_from_json", "1");
            return;
        }

        try
        {
            var json = File.ReadAllText(jsonPath);
            var data = JsonUtility.FromJson<ProgressData>(json);

            lock (_lock)
            {
                foreach (var lvl in data.levels)
                {
                    var sql = LevelProgressSql.FromJsonModel(lvl);
                    SaveLevelProgress(sql);
                }
                SaveSetting("level_reached", data.levelReached.ToString());
                SaveSetting("migrated_from_json", "1");
            }

            File.Move(jsonPath, jsonPath + ".backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Debug.Log("[DatabaseManager] ✅ Миграция завершена.");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[DatabaseManager] Миграция не удалась: {e.Message}. База создана заново.");
            SaveSetting("migrated_from_json", "1");
        }
    }

    public static void ResetDatabase()
    {
        lock (_lock)
        {
            DisposeConnection();
            if (File.Exists(DbPath)) File.Delete(DbPath);

            // Создаём чистую БД с открытым 1 уровнем
            _db = new SQLiteConnection(DbPath);
            _db.CreateTable<LevelProgressSql>();
            _db.CreateTable<GameSettingsSql>();
            SaveLevelProgress(new LevelProgressSql(1) { IsUnlocked = true });
            SaveSetting("migrated_from_json", "1");
            _isReady = true;
            Debug.Log("[DatabaseManager] 🗑️ БД сброшена.");
        }
    }

    public static string ExportToJson()
    {
        lock (_lock)
        {
            var levels = Db.Table<LevelProgressSql>().ToList();
            var result = new ProgressData();
            foreach (var sql in levels) result.levels.Add(sql.ToJsonModel());
            result.levelReached = int.TryParse(GetSetting("level_reached", "1"), out var r) ? r : 1;
            return JsonUtility.ToJson(result, true);
        }
    }

    #endregion
}