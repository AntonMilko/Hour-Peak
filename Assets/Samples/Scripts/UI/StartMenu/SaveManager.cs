using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using HourPeak.Levels;
using HourPeak.Settings;

/// <summary>
/// Manages game save/load operations with file persistence.
/// Supports multiple save slots with DateTime metadata.
/// </summary>
public static class SaveManager
{
    #region Configuration

    private static int slotIndex = -1;
    private static TotalSaveData totalSaveData;

    /// <summary>
    /// Base directory for save files (relative to Application.persistentDataPath).
    /// </summary>
    private const string saveDirectoryName = "HourPeakSaves";

    /// <summary>
    /// File extension for save files.
    /// </summary>
    private const string fileExtension = ".json";

    /// <summary>
    /// Имя файла для хранения данных сохранения.
    /// </summary>
    private const string totalSaveName = "rush_hour_progress.json";

    #endregion

    #region Initialization

    static SaveManager()
    {
        string _saveDirectoryPath = Path.Combine(Application.persistentDataPath, saveDirectoryName);
        if (!Directory.Exists(_saveDirectoryPath))
        {
            Directory.CreateDirectory(_saveDirectoryPath);
        }
    }

    #endregion

    #region Save Operations

    public static TotalSaveData LoadSlots()
    {
        try
        {
            // Load total save data
            string totalSavePath = Path.Combine(Application.persistentDataPath, saveDirectoryName, totalSaveName);
            if (File.Exists(totalSavePath))
            {
                string json = File.ReadAllText(totalSavePath);
                totalSaveData = JsonUtility.FromJson<TotalSaveData>(json);
                return totalSaveData;
            }
            else
            {
                totalSaveData = new TotalSaveData();
                return totalSaveData;
            }
        }
        catch
        {
            Debug.LogError("Failed to load total save data.");
            totalSaveData = new TotalSaveData();
            return totalSaveData;
        }
    }

    /// <summary>
    /// Сохраняет данные игры в указанный слот.
    /// </summary>
    /// <param name="slotIndex">Индекс слота (от 0 до MaxSaveSlots-1).</param>
    /// <param name="saveData">Данные для сохранения.</param>
    /// <returns>True, если сохранение прошло успешно.</returns>
    public static bool SaveGame()
    {
        try
        {
            SaveData saveData = new SaveData();
            
            // Update metadata
            saveData.DifficultyLevel = (int)SettingDifficulty.CurrentDifficulty;

            // Save passed level
            saveData.MorningStars = LevelMenuManager._morningStars;
            saveData.EveningStars = LevelMenuManager._eveningStars;

            // Serialize to JSON
            string json = JsonUtility.ToJson(saveData, true);

            // Write to file
            string filePath = GetSaveFilePath(slotIndex);
            File.WriteAllText(filePath, json);
            DateTime[] dates = totalSaveData.GetDateTimes();
            dates[slotIndex] = DateTime.Now;
            totalSaveData.SetDateTimes(dates);
            string totalJson = JsonUtility.ToJson(totalSaveData, true);
            File.WriteAllText(Path.Combine(Application.persistentDataPath, saveDirectoryName, totalSaveName), totalJson);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving game: {slotIndex} {e.Message}");
            return false;
        }
    }

    #endregion

    #region Load Operations

    /// <summary>
    /// Загружает данные игры из указанного слота.
    /// </summary>
    /// <param name="slotIndex">Индекс слота (от 0 до MaxSaveSlots-1).</param>
    /// <returns>Загруженные данные или null, если не удалось.</returns>
    public static SaveData LoadGame(int slotIndex)
    {
        try
        {
            SaveManager.slotIndex = slotIndex;
            string filePath = GetSaveFilePath(slotIndex);
            
            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"No save file found at slot {slotIndex}.");
                return null;
            }

            // Read and deserialize
            string json = File.ReadAllText(filePath);
            var saveData = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Есть ли баги в SaveData" + saveData.MorningStars[0]);
            Debug.Log(filePath);

            if (saveData == null)
            {
                Debug.LogError($"Failed to parse save data from slot {slotIndex}.");
                return null;
            }

            ApplySaveData(saveData);
            return saveData;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load game from slot {slotIndex}: {e.Message}");
            return null;
        }
    }

    /// <summary>
    /// Applies loaded save data to current game state.
    /// </summary>
    private static void ApplySaveData(SaveData saveData)
    {
        SettingDifficulty.CurrentDifficulty = (DifficultyLevel)saveData.DifficultyLevel;

        // Импортируем прогресс Hour-Peak в LevelMenuManager
        
        LevelMenuManager._morningStars = saveData.MorningStars;
        LevelMenuManager._eveningStars = saveData.EveningStars;
    }

    #endregion

    #region Save Management

    /// <summary>
    /// Gets file path for a slot.
    /// </summary>
    private static string GetSaveFilePath(int slotIndex)
    {
        return Path.Combine(Application.persistentDataPath, saveDirectoryName, $"save_{slotIndex:00}{fileExtension}");
    }

    #endregion
}