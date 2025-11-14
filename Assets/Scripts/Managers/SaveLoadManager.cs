using System.IO;
using UnityEngine;
using System;

/// <summary>
/// Manages save and load system
/// </summary>
public class SaveLoadManager : MonoBehaviour
{
    private string savePath;
    private GameSettings settings;

    /// <summary>
    /// Initialize save/load manager
    /// </summary>
    public void Initialize()
    {
        savePath = Application.persistentDataPath + "/saves/";
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }

        settings = GameManager.Instance.Settings;

        // Setup auto save if enabled
        if (settings != null && settings.enableAutoSave)
        {
            InvokeRepeating(nameof(AutoSave), settings.autoSaveInterval, settings.autoSaveInterval);
        }

        Debug.Log("SaveLoadManager initialized");
    }

    /// <summary>
    /// Save game
    /// </summary>
    public void SaveGame(string saveName)
    {
        try
        {
            GameSaveData saveData = new GameSaveData();
            saveData.SaveName = saveName;
            saveData.SaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Save all game data
            saveData.PlayerData = SavePlayerData();
            saveData.ResourceData = SaveResourceData();
            saveData.BuildingData = SaveBuildingData();
            saveData.NPCData = SaveNPCData();
            saveData.QuestData = SaveQuestData();
            saveData.TimeData = SaveTimeData();
            saveData.WeatherData = SaveWeatherData();

            // Serialize and save
            string json = JsonUtility.ToJson(saveData, true);
            string filePath = savePath + saveName + ".json";
            File.WriteAllText(filePath, json);

            Debug.Log($"Game saved: {filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save game: {e.Message}");
        }
    }

    /// <summary>
    /// Load game
    /// </summary>
    public void LoadGame(string saveName)
    {
        try
        {
            string filePath = savePath + saveName + ".json";

            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"Save file not found: {filePath}");
                return;
            }

            string json = File.ReadAllText(filePath);
            GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);

            // Load all game data
            LoadPlayerData(saveData.PlayerData);
            LoadResourceData(saveData.ResourceData);
            LoadBuildingData(saveData.BuildingData);
            LoadNPCData(saveData.NPCData);
            LoadQuestData(saveData.QuestData);
            LoadTimeData(saveData.TimeData);
            LoadWeatherData(saveData.WeatherData);

            Debug.Log($"Game loaded: {filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load game: {e.Message}");
        }
    }

    /// <summary>
    /// Auto save
    /// </summary>
    private void AutoSave()
    {
        if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            SaveGame("autosave");
        }
    }

    // Save methods
    private PlayerSaveData SavePlayerData()
    {
        // TODO: Implement
        return new PlayerSaveData();
    }

    private ResourceSaveData SaveResourceData()
    {
        var data = new ResourceSaveData();
        data.Resources = new System.Collections.Generic.List<ResourceEntry>();
        
        var allResources = GameManager.Instance.ResourceManager.GetAllResources();
        foreach (var resource in allResources)
        {
            data.Resources.Add(new ResourceEntry { Type = resource.Key, Amount = resource.Value });
        }
        
        return data;
    }

    private BuildingSaveData SaveBuildingData()
    {
        // TODO: Implement
        return new BuildingSaveData();
    }

    private NPCSaveData SaveNPCData()
    {
        // TODO: Implement
        return new NPCSaveData();
    }

    private QuestSaveData SaveQuestData()
    {
        // TODO: Implement
        return new QuestSaveData();
    }

    private TimeSaveData SaveTimeData()
    {
        var timeManager = GameManager.Instance.TimeManager;
        return new TimeSaveData
        {
            CurrentTime = timeManager.CurrentTime,
            CurrentDay = timeManager.CurrentDay,
            CurrentSeason = timeManager.CurrentSeason
        };
    }

    private WeatherSaveData SaveWeatherData()
    {
        var weatherManager = GameManager.Instance.WeatherManager;
        return new WeatherSaveData
        {
            CurrentWeather = weatherManager.CurrentWeather,
            WeatherTimer = weatherManager.WeatherTimer
        };
    }

    // Load methods
    private void LoadPlayerData(PlayerSaveData data)
    {
        // TODO: Implement
    }

    private void LoadResourceData(ResourceSaveData data)
    {
        if (data?.Resources != null)
        {
            foreach (var resource in data.Resources)
            {
                GameManager.Instance.ResourceManager.AddResource(resource.Type, resource.Amount);
            }
        }
    }

    private void LoadBuildingData(BuildingSaveData data)
    {
        // TODO: Implement
    }

    private void LoadNPCData(NPCSaveData data)
    {
        // TODO: Implement
    }

    private void LoadQuestData(QuestSaveData data)
    {
        // TODO: Implement
    }

    private void LoadTimeData(TimeSaveData data)
    {
        if (data != null)
        {
            GameManager.Instance.TimeManager.SetTime(data.CurrentTime, data.CurrentDay, data.CurrentSeason);
        }
    }

    private void LoadWeatherData(WeatherSaveData data)
    {
        if (data != null)
        {
            GameManager.Instance.WeatherManager.SetWeather(data.CurrentWeather);
        }
    }
}

// Save Data Structures
[System.Serializable]
public class GameSaveData
{
    public PlayerSaveData PlayerData;
    public ResourceSaveData ResourceData;
    public BuildingSaveData BuildingData;
    public NPCSaveData NPCData;
    public QuestSaveData QuestData;
    public TimeSaveData TimeData;
    public WeatherSaveData WeatherData;
    public string SaveName;
    public string SaveTime;
}

[System.Serializable]
public class PlayerSaveData
{
    public Vector3 Position;
    public Quaternion Rotation;
    public float Hunger;
    public float Thirst;
    public float Fatigue;
    public float Health;
    public float Morale;
}

[System.Serializable]
public class ResourceSaveData
{
    public System.Collections.Generic.List<ResourceEntry> Resources;
}

[System.Serializable]
public class ResourceEntry
{
    public ResourceType Type;
    public int Amount;
}

[System.Serializable]
public class BuildingSaveData
{
    public System.Collections.Generic.List<BuildingEntry> Buildings;
}

[System.Serializable]
public class BuildingEntry
{
    public BuildingType Type;
    public Vector3 Position;
    public Quaternion Rotation;
    public float Health;
    public bool IsCompleted;
}

[System.Serializable]
public class NPCSaveData
{
    // TODO: Implement
}

[System.Serializable]
public class QuestSaveData
{
    // TODO: Implement
}

[System.Serializable]
public class TimeSaveData
{
    public float CurrentTime;
    public int CurrentDay;
    public int CurrentSeason;
}

[System.Serializable]
public class WeatherSaveData
{
    public WeatherType CurrentWeather;
    public float WeatherTimer;
}

