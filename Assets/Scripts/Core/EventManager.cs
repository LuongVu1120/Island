using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Event Manager for handling game events
/// Uses Observer Pattern for decoupled communication
/// </summary>
public class EventManager : Singleton<EventManager>
{
    private Dictionary<string, Action<object>> events = new Dictionary<string, Action<object>>();

    /// <summary>
    /// Subscribe to an event
    /// </summary>
    /// <param name="eventName">Name of the event</param>
    /// <param name="callback">Callback function</param>
    public void Subscribe(string eventName, Action<object> callback)
    {
        if (!events.ContainsKey(eventName))
        {
            events[eventName] = null;
        }
        events[eventName] += callback;
    }

    /// <summary>
    /// Unsubscribe from an event
    /// </summary>
    /// <param name="eventName">Name of the event</param>
    /// <param name="callback">Callback function</param>
    public void Unsubscribe(string eventName, Action<object> callback)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName] -= callback;
        }
    }

    /// <summary>
    /// Trigger an event
    /// </summary>
    /// <param name="eventName">Name of the event</param>
    /// <param name="data">Data to pass with the event</param>
    public void Trigger(string eventName, object data = null)
    {
        if (events.ContainsKey(eventName))
        {
            events[eventName]?.Invoke(data);
        }
    }

    /// <summary>
    /// Clear all events (useful for cleanup)
    /// </summary>
    public void Clear()
    {
        events.Clear();
    }
}

/// <summary>
/// Static class containing all game event names
/// </summary>
public static class GameEvents
{
    // Resource Events
    public const string RESOURCE_CHANGED = "ResourceChanged";
    public const string RESOURCE_DEPLETED = "ResourceDepleted";
    public const string RESOURCE_ADDED = "ResourceAdded";
    public const string RESOURCE_REMOVED = "ResourceRemoved";

    // Building Events
    public const string BUILDING_STARTED = "BuildingStarted";
    public const string BUILDING_COMPLETED = "BuildingCompleted";
    public const string BUILDING_DESTROYED = "BuildingDestroyed";
    public const string BUILDING_DAMAGED = "BuildingDamaged";

    // NPC Events
    public const string NPC_SPAWNED = "NPCSpawned";
    public const string NPC_DIED = "NPCDied";
    public const string NPC_TASK_COMPLETED = "NPCTaskCompleted";
    public const string NPC_TASK_ASSIGNED = "NPCTaskAssigned";

    // Quest Events
    public const string QUEST_STARTED = "QuestStarted";
    public const string QUEST_COMPLETED = "QuestCompleted";
    public const string QUEST_FAILED = "QuestFailed";
    public const string QUEST_OBJECTIVE_UPDATED = "QuestObjectiveUpdated";

    // Survival Events
    public const string HUNGER_LOW = "HungerLow";
    public const string THIRST_LOW = "ThirstLow";
    public const string FATIGUE_LOW = "FatigueLow";
    public const string HEALTH_LOW = "HealthLow";
    public const string MORALE_LOW = "MoraleLow";
    public const string PLAYER_DIED = "PlayerDied";

    // Time Events
    public const string DAY_CHANGED = "DayChanged";
    public const string SEASON_CHANGED = "SeasonChanged";
    public const string TIME_OF_DAY_CHANGED = "TimeOfDayChanged";

    // Weather Events
    public const string WEATHER_CHANGED = "WeatherChanged";
    public const string STORM_STARTED = "StormStarted";
    public const string STORM_ENDED = "StormEnded";
}

