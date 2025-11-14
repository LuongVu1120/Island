# TECHNICAL DESIGN DOCUMENT
## Game: Đảo Hoang - Cuộc Sinh Tồn

---

## 📋 MỤC LỤC

1. [Tổng quan Kiến trúc](#1-tổng-quan-kiến-trúc)
2. [Kiến trúc Hệ thống](#2-kiến-trúc-hệ-thống)
3. [Database và Data Structure](#3-database-và-data-structure)
4. [Hệ thống Lưu trữ (Save/Load)](#4-hệ-thống-lưu-trữ-saveload)
5. [Hệ thống Sự kiện (Event System)](#5-hệ-thống-sự-kiện-event-system)
6. [Cấu trúc Code và Folder Structure](#6-cấu-trúc-code-và-folder-structure)
7. [Performance và Optimization](#7-performance-và-optimization)
8. [Công nghệ và Tools](#8-công-nghệ-và-tools)

---

## 1. TỔNG QUAN KIẾN TRÚC

### 1.1. Kiến trúc tổng thể
- **Pattern:** Singleton + Manager Pattern + Observer Pattern
- **Framework:** Unity 2022.3 LTS hoặc mới hơn
- **Language:** C#
- **Architecture:** Modular, Scalable, Maintainable

### 1.2. Nguyên tắc thiết kế
- **Separation of Concerns:** Mỗi hệ thống độc lập
- **Single Responsibility:** Mỗi class có một trách nhiệm
- **Dependency Injection:** Giảm coupling
- **Event-Driven:** Sử dụng events để giao tiếp giữa các hệ thống

---

## 2. KIẾN TRÚC HỆ THỐNG

### 2.1. Core Managers

#### **GameManager (Singleton)**
```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    // Game State
    public GameState CurrentState { get; private set; }
    
    // References to other managers
    public ResourceManager ResourceManager { get; private set; }
    public BuildingManager BuildingManager { get; private set; }
    public NPCManager NPCManager { get; private set; }
    public QuestManager QuestManager { get; private set; }
    public TimeManager TimeManager { get; private set; }
    public WeatherManager WeatherManager { get; private set; }
    public SaveLoadManager SaveLoadManager { get; private set; }
    
    // Game Settings
    public GameSettings Settings { get; private set; }
    
    // Events
    public event Action<GameState> OnGameStateChanged;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Initialize()
    {
        // Initialize all managers
        ResourceManager = GetComponent<ResourceManager>();
        BuildingManager = GetComponent<BuildingManager>();
        NPCManager = GetComponent<NPCManager>();
        QuestManager = GetComponent<QuestManager>();
        TimeManager = GetComponent<TimeManager>();
        WeatherManager = GetComponent<WeatherManager>();
        SaveLoadManager = GetComponent<SaveLoadManager>();
        
        // Load settings
        Settings = LoadSettings();
        
        // Set initial state
        ChangeState(GameState.MainMenu);
    }
    
    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }
}

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    Inventory,
    Dialogue,
    Building,
    GameOver
}
```

#### **ResourceManager**
```csharp
public class ResourceManager : MonoBehaviour
{
    // Resource Data
    private Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();
    
    // Storage
    private List<Storage> storages = new List<Storage>();
    
    // Events
    public event Action<ResourceType, int> OnResourceChanged;
    
    public void AddResource(ResourceType type, int amount)
    {
        if (!resources.ContainsKey(type))
            resources[type] = 0;
        
        resources[type] += amount;
        OnResourceChanged?.Invoke(type, resources[type]);
    }
    
    public bool RemoveResource(ResourceType type, int amount)
    {
        if (!resources.ContainsKey(type) || resources[type] < amount)
            return false;
        
        resources[type] -= amount;
        OnResourceChanged?.Invoke(type, resources[type]);
        return true;
    }
    
    public int GetResource(ResourceType type)
    {
        return resources.ContainsKey(type) ? resources[type] : 0;
    }
    
    public bool HasResource(ResourceType type, int amount)
    {
        return GetResource(type) >= amount;
    }
}

public enum ResourceType
{
    Wood,
    Stone,
    Metal,
    Food,
    Water,
    Herbs,
    Seeds,
    // ... more
}
```

#### **BuildingManager**
```csharp
public class BuildingManager : MonoBehaviour
{
    // Building Data
    private List<Building> buildings = new List<Building>();
    private Dictionary<BuildingType, BuildingData> buildingDatabase;
    
    // Building Queue
    private Queue<BuildingTask> buildingQueue = new Queue<BuildingTask>();
    
    // Events
    public event Action<Building> OnBuildingCompleted;
    public event Action<Building> OnBuildingDestroyed;
    
    public bool CanBuild(BuildingType type, Vector3 position)
    {
        // Check if position is valid
        // Check if has resources
        // Check if has space
        return true;
    }
    
    public Building StartBuilding(BuildingType type, Vector3 position)
    {
        if (!CanBuild(type, position))
            return null;
        
        BuildingData data = buildingDatabase[type];
        
        // Remove resources
        foreach (var cost in data.Costs)
        {
            GameManager.Instance.ResourceManager.RemoveResource(cost.Type, cost.Amount);
        }
        
        // Create building
        Building building = Instantiate(data.Prefab, position, Quaternion.identity);
        building.Initialize(data);
        buildings.Add(building);
        
        // Start construction
        building.StartConstruction();
        
        return building;
    }
}

[System.Serializable]
public class BuildingData
{
    public BuildingType Type;
    public GameObject Prefab;
    public List<ResourceCost> Costs;
    public float ConstructionTime;
    public int MaxHealth;
    // ... more
}
```

#### **NPCManager**
```csharp
public class NPCManager : MonoBehaviour
{
    // NPC Data
    private List<NPC> npcs = new List<NPC>();
    private Dictionary<string, NPCData> npcDatabase;
    
    // Task Assignment
    private TaskScheduler taskScheduler;
    
    // Events
    public event Action<NPC> OnNPCSpawned;
    public event Action<NPC> OnNPCDied;
    
    public void SpawnNPC(NPCType type, Vector3 position)
    {
        NPCData data = npcDatabase[type.ToString()];
        NPC npc = Instantiate(data.Prefab, position, Quaternion.identity);
        npc.Initialize(data);
        npcs.Add(npc);
        OnNPCSpawned?.Invoke(npc);
    }
    
    public void AssignTask(NPC npc, Task task)
    {
        npc.AssignTask(task);
    }
    
    public void UpdateNPCs()
    {
        foreach (var npc in npcs)
        {
            npc.Update();
        }
    }
}
```

#### **QuestManager**
```csharp
public class QuestManager : MonoBehaviour
{
    // Quest Data
    private List<Quest> activeQuests = new List<Quest>();
    private List<Quest> completedQuests = new List<Quest>();
    private Dictionary<string, QuestData> questDatabase;
    
    // Events
    public event Action<Quest> OnQuestStarted;
    public event Action<Quest> OnQuestCompleted;
    public event Action<Quest> OnQuestFailed;
    
    public void StartQuest(string questId)
    {
        if (questDatabase.ContainsKey(questId))
        {
            QuestData data = questDatabase[questId];
            Quest quest = new Quest(data);
            activeQuests.Add(quest);
            OnQuestStarted?.Invoke(quest);
        }
    }
    
    public void UpdateQuest(string questId, QuestObjective objective)
    {
        Quest quest = activeQuests.Find(q => q.Id == questId);
        if (quest != null)
        {
            quest.UpdateObjective(objective);
            if (quest.IsCompleted())
            {
                CompleteQuest(quest);
            }
        }
    }
    
    private void CompleteQuest(Quest quest)
    {
        activeQuests.Remove(quest);
        completedQuests.Add(quest);
        
        // Give rewards
        GiveRewards(quest.Rewards);
        
        OnQuestCompleted?.Invoke(quest);
    }
}
```

#### **TimeManager**
```csharp
public class TimeManager : MonoBehaviour
{
    // Time Settings
    [SerializeField] private float dayDuration = 1200f; // 20 minutes
    [SerializeField] private int daysPerSeason = 30;
    
    // Current Time
    public float CurrentTime { get; private set; }
    public int CurrentDay { get; private set; }
    public int CurrentSeason { get; private set; }
    
    // Time of Day
    public TimeOfDay TimeOfDay { get; private set; }
    
    // Events
    public event Action<int> OnDayChanged;
    public event Action<int> OnSeasonChanged;
    public event Action<TimeOfDay> OnTimeOfDayChanged;
    
    private void Update()
    {
        CurrentTime += Time.deltaTime;
        
        if (CurrentTime >= dayDuration)
        {
            CurrentTime = 0f;
            CurrentDay++;
            OnDayChanged?.Invoke(CurrentDay);
            
            if (CurrentDay >= daysPerSeason)
            {
                CurrentDay = 0;
                CurrentSeason++;
                OnSeasonChanged?.Invoke(CurrentSeason);
            }
        }
        
        // Update time of day
        TimeOfDay newTimeOfDay = GetTimeOfDay();
        if (newTimeOfDay != TimeOfDay)
        {
            TimeOfDay = newTimeOfDay;
            OnTimeOfDayChanged?.Invoke(TimeOfDay);
        }
    }
    
    private TimeOfDay GetTimeOfDay()
    {
        float timeRatio = CurrentTime / dayDuration;
        
        if (timeRatio < 0.25f) return TimeOfDay.Night;
        if (timeRatio < 0.5f) return TimeOfDay.Morning;
        if (timeRatio < 0.75f) return TimeOfDay.Day;
        return TimeOfDay.Evening;
    }
}

public enum TimeOfDay
{
    Night,
    Morning,
    Day,
    Evening
}
```

#### **WeatherManager**
```csharp
public class WeatherManager : MonoBehaviour
{
    // Weather Data
    private WeatherType currentWeather;
    private float weatherDuration;
    private float weatherTimer;
    
    // Weather Probabilities
    private Dictionary<WeatherType, float> weatherProbabilities;
    
    // Events
    public event Action<WeatherType> OnWeatherChanged;
    
    private void Update()
    {
        weatherTimer -= Time.deltaTime;
        
        if (weatherTimer <= 0f)
        {
            ChangeWeather();
        }
    }
    
    private void ChangeWeather()
    {
        WeatherType newWeather = GetRandomWeather();
        currentWeather = newWeather;
        weatherDuration = GetWeatherDuration(newWeather);
        weatherTimer = weatherDuration;
        
        OnWeatherChanged?.Invoke(newWeather);
    }
    
    private WeatherType GetRandomWeather()
    {
        // Calculate based on probabilities and season
        // ...
        return WeatherType.Sunny;
    }
}

public enum WeatherType
{
    Sunny,
    LightRain,
    HeavyRain,
    Storm
}
```

#### **SaveLoadManager**
```csharp
public class SaveLoadManager : MonoBehaviour
{
    private string savePath;
    
    private void Awake()
    {
        savePath = Application.persistentDataPath + "/saves/";
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
    }
    
    public void SaveGame(string saveName)
    {
        GameSaveData saveData = new GameSaveData();
        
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
        File.WriteAllText(savePath + saveName + ".json", json);
    }
    
    public void LoadGame(string saveName)
    {
        string filePath = savePath + saveName + ".json";
        
        if (File.Exists(filePath))
        {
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
        }
    }
}
```

### 2.2. Player Systems

#### **PlayerController**
```csharp
public class PlayerController : MonoBehaviour
{
    // Movement
    private CharacterController controller;
    private Vector3 velocity;
    private float speed = 5f;
    
    // Survival Stats
    public SurvivalStats Stats { get; private set; }
    
    // Inventory
    public Inventory Inventory { get; private set; }
    
    // Skills
    public SkillSystem Skills { get; private set; }
    
    private void Update()
    {
        HandleMovement();
        HandleInteraction();
        UpdateSurvivalStats();
    }
    
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.Move(move * speed * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);
    }
    
    private void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Interact with object
            TryInteract();
        }
    }
    
    private void UpdateSurvivalStats()
    {
        Stats.Update(Time.deltaTime);
    }
}
```

#### **SurvivalStats**
```csharp
[System.Serializable]
public class SurvivalStats
{
    [SerializeField] private float hunger = 100f;
    [SerializeField] private float thirst = 100f;
    [SerializeField] private float fatigue = 100f;
    [SerializeField] private float health = 100f;
    [SerializeField] private float morale = 100f;
    
    // Decay Rates
    private float hungerDecayRate = 0.2f; // per minute
    private float thirstDecayRate = 0.33f; // per minute
    private float fatigueDecayRate = 0.5f; // per minute
    
    public float Hunger => hunger;
    public float Thirst => thirst;
    public float Fatigue => fatigue;
    public float Health => health;
    public float Morale => morale;
    
    public void Update(float deltaTime)
    {
        // Decay stats
        hunger -= hungerDecayRate * deltaTime / 60f;
        thirst -= thirstDecayRate * deltaTime / 60f;
        fatigue -= fatigueDecayRate * deltaTime / 60f;
        
        // Clamp values
        hunger = Mathf.Clamp(hunger, 0f, 100f);
        thirst = Mathf.Clamp(thirst, 0f, 100f);
        fatigue = Mathf.Clamp(fatigue, 0f, 100f);
        
        // Update health based on other stats
        UpdateHealth(deltaTime);
    }
    
    public void AddHunger(float amount)
    {
        hunger = Mathf.Clamp(hunger + amount, 0f, 100f);
    }
    
    public void AddThirst(float amount)
    {
        thirst = Mathf.Clamp(thirst + amount, 0f, 100f);
    }
    
    public void Rest(float amount)
    {
        fatigue = Mathf.Clamp(fatigue + amount, 0f, 100f);
    }
    
    private void UpdateHealth(float deltaTime)
    {
        // Health decreases if hunger/thirst is too low
        if (hunger < 20f || thirst < 20f)
        {
            health -= 1f * deltaTime / 60f;
        }
        
        health = Mathf.Clamp(health, 0f, 100f);
    }
}
```

---

## 3. DATABASE VÀ DATA STRUCTURE

### 3.1. ScriptableObject Database

#### **ItemDatabase**
```csharp
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> Items = new List<ItemData>();
    
    public ItemData GetItem(string id)
    {
        return Items.Find(item => item.Id == id);
    }
}

[System.Serializable]
public class ItemData
{
    public string Id;
    public string Name;
    public string Description;
    public ItemType Type;
    public Sprite Icon;
    public int MaxStack;
    public float Weight;
    // ... more
}
```

#### **BuildingDatabase**
```csharp
[CreateAssetMenu(fileName = "BuildingDatabase", menuName = "Game/BuildingDatabase")]
public class BuildingDatabase : ScriptableObject
{
    public List<BuildingData> Buildings = new List<BuildingData>();
    
    public BuildingData GetBuilding(BuildingType type)
    {
        return Buildings.Find(b => b.Type == type);
    }
}
```

#### **NPCDatabase**
```csharp
[CreateAssetMenu(fileName = "NPCDatabase", menuName = "Game/NPCDatabase")]
public class NPCDatabase : ScriptableObject
{
    public List<NPCData> NPCs = new List<NPCData>();
    
    public NPCData GetNPC(string id)
    {
        return NPCs.Find(npc => npc.Id == id);
    }
}

[System.Serializable]
public class NPCData
{
    public string Id;
    public string Name;
    public NPCType Type;
    public GameObject Prefab;
    public SurvivalStats BaseStats;
    public List<SkillData> Skills;
    public List<DialogueData> Dialogues;
    // ... more
}
```

#### **QuestDatabase**
```csharp
[CreateAssetMenu(fileName = "QuestDatabase", menuName = "Game/QuestDatabase")]
public class QuestDatabase : ScriptableObject
{
    public List<QuestData> Quests = new List<QuestData>();
    
    public QuestData GetQuest(string id)
    {
        return Quests.Find(quest => quest.Id == id);
    }
}

[System.Serializable]
public class QuestData
{
    public string Id;
    public string Name;
    public string Description;
    public QuestType Type;
    public List<QuestObjective> Objectives;
    public QuestReward Rewards;
    // ... more
}
```

### 3.2. Data Structures

#### **GameSaveData**
```csharp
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
    public System.DateTime SaveTime;
}

[System.Serializable]
public class PlayerSaveData
{
    public Vector3 Position;
    public Quaternion Rotation;
    public SurvivalStats Stats;
    public InventoryData Inventory;
    public SkillSystemData Skills;
}

[System.Serializable]
public class ResourceSaveData
{
    public List<ResourceEntry> Resources;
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
    public List<BuildingEntry> Buildings;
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
```

---

## 4. HỆ THỐNG LƯU TRỮ (SAVE/LOAD)

### 4.1. Save System Architecture
- **Format:** JSON (dễ đọc, dễ debug)
- **Location:** `Application.persistentDataPath + "/saves/"`
- **Naming:** `save_YYYYMMDD_HHMMSS.json`

### 4.2. Save Data Structure
```csharp
// All saveable data should implement ISaveable interface
public interface ISaveable
{
    object Save();
    void Load(object data);
}
```

### 4.3. Auto Save
- Auto save mỗi 5 phút
- Auto save khi có sự kiện quan trọng
- Có thể tắt trong settings

---

## 5. HỆ THỐNG SỰ KIỆN (EVENT SYSTEM)

### 5.1. Event Manager
```csharp
public class EventManager : MonoBehaviour
{
    private Dictionary<string, Action<object>> events = new Dictionary<string, Action<object>>();
    
    public void Subscribe(string eventName, Action<object> callback)
    {
        if (!events.ContainsKey(eventName))
        {
            events[eventName] = null;
        }
        events[eventName] += callback;
    }
    
    public void Unsubscribe(string eventName, Action<object> callback)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName] -= callback;
        }
    }
    
    public void Trigger(string eventName, object data = null)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName]?.Invoke(data);
        }
    }
}
```

### 5.2. Event Types
```csharp
public static class GameEvents
{
    // Resource Events
    public const string RESOURCE_CHANGED = "ResourceChanged";
    public const string RESOURCE_DEPLETED = "ResourceDepleted";
    
    // Building Events
    public const string BUILDING_STARTED = "BuildingStarted";
    public const string BUILDING_COMPLETED = "BuildingCompleted";
    public const string BUILDING_DESTROYED = "BuildingDestroyed";
    
    // NPC Events
    public const string NPC_SPAWNED = "NPCSpawned";
    public const string NPC_DIED = "NPCDied";
    public const string NPC_TASK_COMPLETED = "NPCTaskCompleted";
    
    // Quest Events
    public const string QUEST_STARTED = "QuestStarted";
    public const string QUEST_COMPLETED = "QuestCompleted";
    public const string QUEST_FAILED = "QuestFailed";
    
    // Survival Events
    public const string HUNGER_LOW = "HungerLow";
    public const string THIRST_LOW = "ThirstLow";
    public const string HEALTH_LOW = "HealthLow";
    public const string PLAYER_DIED = "PlayerDied";
    
    // Time Events
    public const string DAY_CHANGED = "DayChanged";
    public const string SEASON_CHANGED = "SeasonChanged";
    public const string TIME_OF_DAY_CHANGED = "TimeOfDayChanged";
    
    // Weather Events
    public const string WEATHER_CHANGED = "WeatherChanged";
    public const string STORM_STARTED = "StormStarted";
}
```

---

## 6. CẤU TRÚC CODE VÀ FOLDER STRUCTURE

### 6.1. Folder Structure
```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs
│   │   ├── EventManager.cs
│   │   └── Singleton.cs
│   ├── Managers/
│   │   ├── ResourceManager.cs
│   │   ├── BuildingManager.cs
│   │   ├── NPCManager.cs
│   │   ├── QuestManager.cs
│   │   ├── TimeManager.cs
│   │   ├── WeatherManager.cs
│   │   └── SaveLoadManager.cs
│   ├── Player/
│   │   ├── PlayerController.cs
│   │   ├── SurvivalStats.cs
│   │   ├── Inventory.cs
│   │   └── SkillSystem.cs
│   ├── Building/
│   │   ├── Building.cs
│   │   ├── BuildingData.cs
│   │   └── BuildingType.cs
│   ├── NPC/
│   │   ├── NPC.cs
│   │   ├── NPCData.cs
│   │   ├── NPCController.cs
│   │   └── TaskSystem.cs
│   ├── Quest/
│   │   ├── Quest.cs
│   │   ├── QuestData.cs
│   │   └── QuestObjective.cs
│   ├── Resources/
│   │   ├── Resource.cs
│   │   ├── ResourceType.cs
│   │   └── ResourceSpawner.cs
│   ├── Crafting/
│   │   ├── CraftingSystem.cs
│   │   ├── Recipe.cs
│   │   └── RecipeData.cs
│   ├── UI/
│   │   ├── UIManager.cs
│   │   ├── InventoryUI.cs
│   │   ├── BuildingUI.cs
│   │   └── QuestUI.cs
│   └── Utils/
│       ├── Extensions.cs
│       └── Helpers.cs
├── Prefabs/
│   ├── Player/
│   ├── Buildings/
│   ├── NPCs/
│   └── Items/
├── ScriptableObjects/
│   ├── Databases/
│   │   ├── ItemDatabase.asset
│   │   ├── BuildingDatabase.asset
│   │   ├── NPCDatabase.asset
│   │   └── QuestDatabase.asset
│   └── Data/
├── Scenes/
│   ├── MainMenu.unity
│   └── Game.unity
├── Materials/
├── Textures/
└── Audio/
```

### 6.2. Naming Conventions
- **Classes:** PascalCase (e.g., `GameManager`)
- **Methods:** PascalCase (e.g., `StartGame()`)
- **Variables:** camelCase (e.g., `currentHealth`)
- **Constants:** UPPER_CASE (e.g., `MAX_HEALTH`)
- **Events:** PascalCase with "On" prefix (e.g., `OnGameStateChanged`)

---

## 7. PERFORMANCE VÀ OPTIMIZATION

### 7.1. Optimization Strategies
- **Object Pooling:** Cho items, particles, NPCs
- **LOD System:** Cho buildings, trees
- **Culling:** Chỉ render những gì trong view
- **Batching:** Combine meshes khi có thể
- **Async Loading:** Load assets không đồng bộ

### 7.2. Performance Targets
- **FPS:** 60 FPS trên PC, 30 FPS trên mobile
- **Memory:** < 2GB RAM
- **Load Time:** < 10 giây

### 7.3. Profiling
- Sử dụng Unity Profiler
- Monitor memory usage
- Check draw calls
- Optimize hot paths

---

## 8. CÔNG NGHỆ VÀ TOOLS

### 8.1. Unity Version
- **Unity Version:** 2022.3 LTS hoặc mới hơn
- **Render Pipeline:** URP (Universal Render Pipeline)
- **Input System:** New Input System

### 8.2. Third-party Tools
- **JSON:** Unity's JsonUtility hoặc Newtonsoft.Json
- **UI:** Unity UI (uGUI)
- **AI:** Unity NavMesh hoặc custom AI
- **Audio:** Unity Audio System

### 8.3. Version Control
- **Git:** Sử dụng Git cho version control
- **Git LFS:** Cho large files (models, textures)
- **.gitignore:** Properly configured

---

## 📊 CLASS DIAGRAM (Simplified)

```
GameManager
    ├── ResourceManager
    ├── BuildingManager
    ├── NPCManager
    ├── QuestManager
    ├── TimeManager
    ├── WeatherManager
    └── SaveLoadManager

PlayerController
    ├── SurvivalStats
    ├── Inventory
    └── SkillSystem

Building
    └── BuildingData

NPC
    ├── NPCData
    └── TaskSystem

Quest
    └── QuestData
```

---

## 🔧 IMPLEMENTATION PHASES

### Phase 1: Core Systems
1. GameManager và Singleton pattern
2. ResourceManager
3. Basic PlayerController
4. SurvivalStats

### Phase 2: Building & Crafting
1. BuildingManager
2. Building system
3. Crafting system
4. Inventory system

### Phase 3: NPC & Quest
1. NPCManager
2. NPC AI
3. QuestManager
4. Dialogue system

### Phase 4: Time & Weather
1. TimeManager
2. WeatherManager
3. Day/Night cycle
4. Weather effects

### Phase 5: Save/Load
1. SaveLoadManager
2. Save system
3. Load system
4. Auto save

---

## 📝 GHI CHÚ KỸ THUẬT

### Code Quality
- **Comments:** Code phải có comments rõ ràng
- **Documentation:** XML comments cho public APIs
- **Testing:** Unit tests cho core systems (nếu có thể)

### Scalability
- Code phải dễ mở rộng
- Sử dụng interfaces và abstract classes
- Dependency injection khi cần

### Maintainability
- Code clean và dễ đọc
- Follow SOLID principles
- Regular refactoring

---

**Kết thúc Technical Design Document**

