using UnityEngine;

/// <summary>
/// Game Settings ScriptableObject
/// Contains all game configuration settings
/// </summary>
[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Settings/GameSettings")]
public class GameSettings : ScriptableObject
{
    [Header("Time Settings")]
    [Tooltip("Duration of one day in seconds")]
    public float dayDuration = 1200f; // 20 minutes

    [Tooltip("Number of days per season")]
    public int daysPerSeason = 30;

    [Header("Survival Settings")]
    [Tooltip("Hunger decay rate per minute")]
    public float hungerDecayRate = 0.2f;

    [Tooltip("Thirst decay rate per minute")]
    public float thirstDecayRate = 0.33f;

    [Tooltip("Fatigue decay rate per minute")]
    public float fatigueDecayRate = 0.5f;

    [Header("Resource Settings")]
    [Tooltip("Default resource respawn time in days")]
    public float defaultRespawnTime = 7f;

    [Header("Building Settings")]
    [Tooltip("Default building construction speed multiplier")]
    public float buildingSpeedMultiplier = 1f;

    [Header("Save Settings")]
    [Tooltip("Auto save interval in seconds")]
    public float autoSaveInterval = 300f; // 5 minutes

    [Tooltip("Enable auto save")]
    public bool enableAutoSave = true;
}

