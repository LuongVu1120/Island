using UnityEngine;
using System;

/// <summary>
/// Manages weather system - Rain, storms, etc.
/// </summary>
public class WeatherManager : MonoBehaviour
{
    [Header("Weather Settings")]
    [SerializeField] private WeatherType currentWeather = WeatherType.Sunny;
    [SerializeField] private float weatherDuration = 300f; // 5 minutes default
    [SerializeField] private float weatherTimer = 0f;

    [Header("Weather Probabilities")]
    [SerializeField] private float sunnyProbability = 0.6f;
    [SerializeField] private float lightRainProbability = 0.25f;
    [SerializeField] private float heavyRainProbability = 0.1f;
    [SerializeField] private float stormProbability = 0.05f;

    [Header("Season Modifiers")]
    [SerializeField] private float stormProbabilityInStormSeason = 0.3f;

    // Properties
    public WeatherType CurrentWeather => currentWeather;
    public float WeatherDuration => weatherDuration;
    public float WeatherTimer => weatherTimer;

    // Events
    public event Action<WeatherType> OnWeatherChanged;

    private TimeManager timeManager;

    /// <summary>
    /// Initialize weather manager
    /// </summary>
    public void Initialize()
    {
        timeManager = GameManager.Instance.TimeManager;
        currentWeather = WeatherType.Sunny;
        weatherTimer = weatherDuration;
        
        Debug.Log("WeatherManager initialized");
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
            return;

        weatherTimer -= Time.deltaTime;

        if (weatherTimer <= 0f)
        {
            ChangeWeather();
        }
    }

    /// <summary>
    /// Change weather randomly based on probabilities
    /// </summary>
    private void ChangeWeather()
    {
        WeatherType newWeather = GetRandomWeather();
        
        // Don't change if it's the same
        if (newWeather == currentWeather)
        {
            weatherTimer = weatherDuration;
            return;
        }

        WeatherType previousWeather = currentWeather;
        currentWeather = newWeather;
        weatherDuration = GetWeatherDuration(newWeather);
        weatherTimer = weatherDuration;

        Debug.Log($"Weather changed: {previousWeather} -> {currentWeather}");

        OnWeatherChanged?.Invoke(currentWeather);
        EventManager.Instance.Trigger(GameEvents.WEATHER_CHANGED, currentWeather);

        // Trigger storm events
        if (currentWeather == WeatherType.Storm)
        {
            EventManager.Instance.Trigger(GameEvents.STORM_STARTED, null);
        }
        else if (previousWeather == WeatherType.Storm)
        {
            EventManager.Instance.Trigger(GameEvents.STORM_ENDED, null);
        }
    }

    /// <summary>
    /// Get random weather based on probabilities
    /// </summary>
    private WeatherType GetRandomWeather()
    {
        float random = UnityEngine.Random.Range(0f, 1f);
        float cumulative = 0f;

        // Adjust probabilities based on season
        float stormProb = stormProbability;
        if (timeManager != null && timeManager.CurrentSeasonEnum == Season.Storm)
        {
            stormProb = stormProbabilityInStormSeason;
        }

        // Calculate adjusted probabilities
        float totalProb = sunnyProbability + lightRainProbability + heavyRainProbability + stormProb;
        float adjSunny = sunnyProbability / totalProb;
        float adjLightRain = lightRainProbability / totalProb;
        float adjHeavyRain = heavyRainProbability / totalProb;
        float adjStorm = stormProb / totalProb;

        cumulative += adjSunny;
        if (random <= cumulative) return WeatherType.Sunny;

        cumulative += adjLightRain;
        if (random <= cumulative) return WeatherType.LightRain;

        cumulative += adjHeavyRain;
        if (random <= cumulative) return WeatherType.HeavyRain;

        return WeatherType.Storm;
    }

    /// <summary>
    /// Get weather duration based on type
    /// </summary>
    private float GetWeatherDuration(WeatherType weather)
    {
        switch (weather)
        {
            case WeatherType.Sunny:
                return UnityEngine.Random.Range(600f, 1800f); // 10-30 minutes
            case WeatherType.LightRain:
                return UnityEngine.Random.Range(300f, 900f); // 5-15 minutes
            case WeatherType.HeavyRain:
                return UnityEngine.Random.Range(600f, 1200f); // 10-20 minutes
            case WeatherType.Storm:
                return UnityEngine.Random.Range(1800f, 3600f); // 30-60 minutes
            default:
                return 600f;
        }
    }

    /// <summary>
    /// Set weather (for testing or loading)
    /// </summary>
    public void SetWeather(WeatherType weather)
    {
        currentWeather = weather;
        weatherDuration = GetWeatherDuration(weather);
        weatherTimer = weatherDuration;
        OnWeatherChanged?.Invoke(currentWeather);
    }
}

/// <summary>
/// Weather type enumeration
/// </summary>
public enum WeatherType
{
    Sunny,
    LightRain,
    HeavyRain,
    Storm
}

