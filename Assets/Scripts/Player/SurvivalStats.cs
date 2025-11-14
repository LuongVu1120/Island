using UnityEngine;
using System;

/// <summary>
/// Manages player survival statistics
/// Handles hunger, thirst, fatigue, health, and morale
/// </summary>
[System.Serializable]
public class SurvivalStats
{
    [Header("Stats")]
    [SerializeField] private float hunger = 100f;
    [SerializeField] private float thirst = 100f;
    [SerializeField] private float fatigue = 100f;
    [SerializeField] private float health = 100f;
    [SerializeField] private float morale = 100f;

    [Header("Decay Rates (per minute)")]
    [SerializeField] private float hungerDecayRate = 0.2f;
    [SerializeField] private float thirstDecayRate = 0.33f;
    [SerializeField] private float fatigueDecayRate = 0.5f;

    [Header("Thresholds")]
    [SerializeField] private float lowThreshold = 20f;
    [SerializeField] private float criticalThreshold = 10f; // Used in CheckThresholds method

    // Properties
    public float Hunger => hunger;
    public float Thirst => thirst;
    public float Fatigue => fatigue;
    public float Health => health;
    public float Morale => morale;

    // Events
    public event Action<float> OnHungerChanged;
    public event Action<float> OnThirstChanged;
    public event Action<float> OnFatigueChanged;
    public event Action<float> OnHealthChanged;
    public event Action<float> OnMoraleChanged;

    public event Action OnHungerLow;
    public event Action OnThirstLow;
    public event Action OnFatigueLow;
    public event Action OnHealthLow;
    public event Action OnMoraleLow;

    /// <summary>
    /// Update survival stats
    /// </summary>
    /// <param name="deltaTime">Time since last update</param>
    public void Update(float deltaTime)
    {
        // Decay stats
        float minutes = deltaTime / 60f;
        
        hunger -= hungerDecayRate * minutes;
        thirst -= thirstDecayRate * minutes;
        fatigue -= fatigueDecayRate * minutes;

        // Clamp values
        hunger = Mathf.Clamp(hunger, 0f, 100f);
        thirst = Mathf.Clamp(thirst, 0f, 100f);
        fatigue = Mathf.Clamp(fatigue, 0f, 100f);

        // Update health based on other stats
        UpdateHealth(deltaTime);

        // Check thresholds
        CheckThresholds();

        // Trigger events
        OnHungerChanged?.Invoke(hunger);
        OnThirstChanged?.Invoke(thirst);
        OnFatigueChanged?.Invoke(fatigue);
        OnHealthChanged?.Invoke(health);
    }

    /// <summary>
    /// Add hunger
    /// </summary>
    /// <param name="amount">Amount to add</param>
    public void AddHunger(float amount)
    {
        hunger = Mathf.Clamp(hunger + amount, 0f, 100f);
        OnHungerChanged?.Invoke(hunger);
    }

    /// <summary>
    /// Add thirst
    /// </summary>
    /// <param name="amount">Amount to add</param>
    public void AddThirst(float amount)
    {
        thirst = Mathf.Clamp(thirst + amount, 0f, 100f);
        OnThirstChanged?.Invoke(thirst);
    }

    /// <summary>
    /// Rest to recover fatigue
    /// </summary>
    /// <param name="amount">Amount to recover</param>
    public void Rest(float amount)
    {
        fatigue = Mathf.Clamp(fatigue + amount, 0f, 100f);
        OnFatigueChanged?.Invoke(fatigue);
    }

    /// <summary>
    /// Add health
    /// </summary>
    /// <param name="amount">Amount to add</param>
    public void AddHealth(float amount)
    {
        health = Mathf.Clamp(health + amount, 0f, 100f);
        OnHealthChanged?.Invoke(health);
    }

    /// <summary>
    /// Take damage
    /// </summary>
    /// <param name="amount">Damage amount</param>
    public void TakeDamage(float amount)
    {
        health = Mathf.Clamp(health - amount, 0f, 100f);
        OnHealthChanged?.Invoke(health);

        if (health <= 0f)
        {
            EventManager.Instance.Trigger(GameEvents.PLAYER_DIED, null);
        }
    }

    /// <summary>
    /// Add morale
    /// </summary>
    /// <param name="amount">Amount to add</param>
    public void AddMorale(float amount)
    {
        morale = Mathf.Clamp(morale + amount, 0f, 100f);
        OnMoraleChanged?.Invoke(morale);
    }

    /// <summary>
    /// Update health based on other stats
    /// </summary>
    private void UpdateHealth(float deltaTime)
    {
        float minutes = deltaTime / 60f;
        float healthLoss = 0f;

        // Health decreases if hunger/thirst is too low
        if (hunger < lowThreshold)
        {
            healthLoss += (lowThreshold - hunger) * 0.1f * minutes;
        }

        if (thirst < lowThreshold)
        {
            healthLoss += (lowThreshold - thirst) * 0.15f * minutes;
        }

        // Health regenerates slowly if all stats are good
        if (hunger > 50f && thirst > 50f && fatigue > 50f)
        {
            healthLoss -= 0.05f * minutes; // Slow regeneration
        }

        if (healthLoss != 0f)
        {
            health = Mathf.Clamp(health - healthLoss, 0f, 100f);
            OnHealthChanged?.Invoke(health);
        }
    }

    /// <summary>
    /// Check if stats are below thresholds
    /// </summary>
    private void CheckThresholds()
    {
        if (hunger <= lowThreshold && hunger > 0f)
        {
            OnHungerLow?.Invoke();
            EventManager.Instance.Trigger(GameEvents.HUNGER_LOW, hunger);
        }

        if (thirst <= lowThreshold && thirst > 0f)
        {
            OnThirstLow?.Invoke();
            EventManager.Instance.Trigger(GameEvents.THIRST_LOW, thirst);
        }

        if (fatigue <= lowThreshold && fatigue > 0f)
        {
            OnFatigueLow?.Invoke();
            EventManager.Instance.Trigger(GameEvents.FATIGUE_LOW, fatigue);
        }

        if (health <= lowThreshold && health > 0f)
        {
            OnHealthLow?.Invoke();
            EventManager.Instance.Trigger(GameEvents.HEALTH_LOW, health);
        }

        if (morale <= lowThreshold && morale > 0f)
        {
            OnMoraleLow?.Invoke();
            EventManager.Instance.Trigger(GameEvents.MORALE_LOW, morale);
        }
    }

    /// <summary>
    /// Get stat modifier based on current stats
    /// </summary>
    /// <returns>Modifier value (0-1)</returns>
    public float GetStatModifier()
    {
        float modifier = 1f;

        // Reduce modifier if stats are low
        if (hunger < 50f) modifier *= 0.9f;
        if (thirst < 50f) modifier *= 0.85f;
        if (fatigue < 50f) modifier *= 0.9f;
        if (health < 50f) modifier *= 0.75f;
        if (morale < 50f) modifier *= 0.85f;

        return modifier;
    }
}

