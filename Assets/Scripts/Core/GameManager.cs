using UnityEngine;
using System;
using UnityEngine.InputSystem;

/// <summary>
/// Main Game Manager - Controls overall game state and manages all other managers
/// </summary>
public class GameManager : Singleton<GameManager>
{
    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;

    [Header("Manager References")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private NPCManager npcManager;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private WeatherManager weatherManager;
    [SerializeField] private SaveLoadManager saveLoadManager;

    [Header("Game Settings")]
    [SerializeField] private GameSettings settings;

    // Properties
    public GameState CurrentState 
    { 
        get => currentState; 
        private set => currentState = value; 
    }

    public ResourceManager ResourceManager => resourceManager;
    public BuildingManager BuildingManager => buildingManager;
    public NPCManager NPCManager => npcManager;
    public QuestManager QuestManager => questManager;
    public TimeManager TimeManager => timeManager;
    public WeatherManager WeatherManager => weatherManager;
    public SaveLoadManager SaveLoadManager => saveLoadManager;
    public GameSettings Settings => settings;

    // Events
    public event Action<GameState> OnGameStateChanged;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        // Initialize managers if not assigned (optional - can be added manually)
        // These will be null if not added as components, which is fine
        if (resourceManager == null)
            resourceManager = GetComponent<ResourceManager>();
        if (buildingManager == null)
            buildingManager = GetComponent<BuildingManager>();
        if (npcManager == null)
            npcManager = GetComponent<NPCManager>();
        if (questManager == null)
            questManager = GetComponent<QuestManager>();
        if (timeManager == null)
            timeManager = GetComponent<TimeManager>();
        if (weatherManager == null)
            weatherManager = GetComponent<WeatherManager>();
        if (saveLoadManager == null)
            saveLoadManager = GetComponent<SaveLoadManager>();

        // Load settings if not assigned
        if (settings == null)
        {
            settings = LoadSettings();
        }

        // Set initial state
        ChangeState(GameState.MainMenu);
    }

    private void Start()
    {
        // Initialize all managers
        if (resourceManager != null) resourceManager.Initialize();
        if (buildingManager != null) buildingManager.Initialize();
        if (npcManager != null) npcManager.Initialize();
        if (questManager != null) questManager.Initialize();
        if (timeManager != null) timeManager.Initialize();
        if (weatherManager != null) weatherManager.Initialize();
        if (saveLoadManager != null) saveLoadManager.Initialize();
    }

    /// <summary>
    /// Change game state
    /// </summary>
    /// <param name="newState">New game state</param>
    public void ChangeState(GameState newState)
    {
        if (currentState == newState) return;

        GameState previousState = currentState;
        currentState = newState;

        Debug.Log($"Game State Changed: {previousState} -> {newState}");

        OnGameStateChanged?.Invoke(newState);
        
        // Only trigger event if EventManager exists
        if (EventManager.Instance != null)
        {
            EventManager.Instance.Trigger("GameStateChanged", newState);
        }
    }

    /// <summary>
    /// Start new game
    /// </summary>
    public void StartNewGame()
    {
        ChangeState(GameState.Playing);
        // Initialize game data
    }

    /// <summary>
    /// Pause game
    /// </summary>
    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
        }
    }

    /// <summary>
    /// Resume game
    /// </summary>
    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            ChangeState(GameState.Playing);
            Time.timeScale = 1f;
        }
    }

    /// <summary>
    /// Load game settings
    /// </summary>
    private GameSettings LoadSettings()
    {
        // Try to load from Resources or create default
        GameSettings loadedSettings = Resources.Load<GameSettings>("Settings/GameSettings");
        if (loadedSettings == null)
        {
            // Create default settings
            loadedSettings = ScriptableObject.CreateInstance<GameSettings>();
        }
        return loadedSettings;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Handle pause/unpause using new Input System
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (currentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }
}

/// <summary>
/// Game state enumeration
/// </summary>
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

