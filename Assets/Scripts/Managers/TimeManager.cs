using UnityEngine;
using System;

/// <summary>
/// Manages game time - Day/Night cycle, seasons, etc.
/// </summary>
public class TimeManager : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float dayDuration = 1200f; // 20 minutes in seconds
    [SerializeField] private int daysPerSeason = 30;

    [Header("Current Time")]
    [SerializeField] private float currentTime = 0f;
    [SerializeField] private int currentDay = 1;
    [SerializeField] private int currentSeason = 0;

    // Properties
    public float CurrentTime => currentTime;
    public int CurrentDay => currentDay;
    public int CurrentSeason => currentSeason;
    public TimeOfDay TimeOfDay { get; private set; }
    public Season CurrentSeasonEnum => (Season)currentSeason;

    // Time ratios
    public float TimeOfDayRatio => currentTime / dayDuration;
    public float DayProgress => (currentDay % daysPerSeason) / (float)daysPerSeason;

    // Events
    public event Action<int> OnDayChanged;
    public event Action<int> OnSeasonChanged;
    public event Action<TimeOfDay> OnTimeOfDayChanged;

    /// <summary>
    /// Initialize time manager
    /// </summary>
    public void Initialize()
    {
        currentTime = 0f;
        currentDay = 1;
        currentSeason = 0;
        TimeOfDay = GetTimeOfDay();
        
        Debug.Log("TimeManager initialized");
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
            return;

        currentTime += Time.deltaTime;

        // Check if day passed
        if (currentTime >= dayDuration)
        {
            currentTime = 0f;
            currentDay++;
            OnDayChanged?.Invoke(currentDay);
            EventManager.Instance.Trigger(GameEvents.DAY_CHANGED, currentDay);

            // Check if season changed
            if (currentDay >= daysPerSeason)
            {
                currentDay = 0;
                currentSeason++;
                OnSeasonChanged?.Invoke(currentSeason);
                EventManager.Instance.Trigger(GameEvents.SEASON_CHANGED, currentSeason);
            }
        }

        // Update time of day
        TimeOfDay newTimeOfDay = GetTimeOfDay();
        if (newTimeOfDay != TimeOfDay)
        {
            TimeOfDay = newTimeOfDay;
            OnTimeOfDayChanged?.Invoke(TimeOfDay);
            EventManager.Instance.Trigger(GameEvents.TIME_OF_DAY_CHANGED, TimeOfDay);
        }
    }

    /// <summary>
    /// Get current time of day based on time ratio
    /// </summary>
    private TimeOfDay GetTimeOfDay()
    {
        float timeRatio = currentTime / dayDuration;

        if (timeRatio < 0.25f) return TimeOfDay.Night;
        if (timeRatio < 0.5f) return TimeOfDay.Morning;
        if (timeRatio < 0.75f) return TimeOfDay.Day;
        return TimeOfDay.Evening;
    }

    /// <summary>
    /// Set time (for testing or loading)
    /// </summary>
    public void SetTime(float time, int day, int season)
    {
        currentTime = time;
        currentDay = day;
        currentSeason = season;
        TimeOfDay = GetTimeOfDay();
    }

    /// <summary>
    /// Get time string for display
    /// </summary>
    public string GetTimeString()
    {
        int hours = Mathf.FloorToInt(TimeOfDayRatio * 24f);
        int minutes = Mathf.FloorToInt((TimeOfDayRatio * 24f - hours) * 60f);
        return $"{hours:00}:{minutes:00}";
    }
}

/// <summary>
/// Time of day enumeration
/// </summary>
public enum TimeOfDay
{
    Night,      // 0:00 - 6:00
    Morning,    // 6:00 - 12:00
    Day,        // 12:00 - 18:00
    Evening     // 18:00 - 24:00
}

/// <summary>
/// Season enumeration
/// </summary>
public enum Season
{
    Dry,        // Mùa khô
    Rainy,      // Mùa mưa
    Storm       // Mùa bão
}

