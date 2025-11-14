using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Building class - Represents a building in the game
/// </summary>
public class Building : MonoBehaviour
{
    [Header("Building Data")]
    [SerializeField] private BuildingData data;
    [SerializeField] private BuildingType type;
    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    [SerializeField] private bool isCompleted = false;
    [SerializeField] private float constructionProgress = 0f;

    [Header("Visual")]
    [SerializeField] private GameObject constructionModel;
    [SerializeField] private GameObject completedModel;

    // Properties
    public BuildingType Type => type;
    public float Health => health;
    public float MaxHealth => maxHealth;
    public bool IsCompleted => isCompleted;
    public float ConstructionProgress => constructionProgress;

    // Events
    public event Action OnConstructionCompleted;
    public event Action<float> OnHealthChanged;
    public event Action OnDestroyed;

    /// <summary>
    /// Initialize building with data
    /// </summary>
    public void Initialize(BuildingData buildingData)
    {
        data = buildingData;
        type = buildingData.Type;
        maxHealth = buildingData.MaxHealth;
        health = maxHealth;

        // Setup visual models
        if (constructionModel != null)
        {
            constructionModel.SetActive(true);
        }
        if (completedModel != null)
        {
            completedModel.SetActive(false);
        }
    }

    /// <summary>
    /// Start construction
    /// </summary>
    public void StartConstruction()
    {
        if (isCompleted) return;

        StartCoroutine(ConstructionCoroutine());
    }

    /// <summary>
    /// Construction coroutine
    /// </summary>
    private System.Collections.IEnumerator ConstructionCoroutine()
    {
        float constructionTime = data.ConstructionTime;
        float elapsedTime = 0f;

        while (elapsedTime < constructionTime)
        {
            elapsedTime += Time.deltaTime;
            constructionProgress = elapsedTime / constructionTime;
            
            // Update visual progress (could show progress bar, etc.)
            yield return null;
        }

        CompleteConstruction();
    }

    /// <summary>
    /// Complete construction
    /// </summary>
    private void CompleteConstruction()
    {
        isCompleted = true;
        constructionProgress = 1f;

        // Switch models
        if (constructionModel != null)
        {
            constructionModel.SetActive(false);
        }
        if (completedModel != null)
        {
            completedModel.SetActive(true);
        }

        OnConstructionCompleted?.Invoke();
        EventManager.Instance.Trigger(GameEvents.BUILDING_COMPLETED, this);
    }

    /// <summary>
    /// Take damage
    /// </summary>
    public void TakeDamage(float damage)
    {
        health = Mathf.Clamp(health - damage, 0f, maxHealth);
        OnHealthChanged?.Invoke(health);
        EventManager.Instance.Trigger(GameEvents.BUILDING_DAMAGED, this);

        if (health <= 0f)
        {
            DestroyBuilding();
        }
    }

    /// <summary>
    /// Repair building
    /// </summary>
    public void Repair(float amount)
    {
        health = Mathf.Clamp(health + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(health);
    }

    /// <summary>
    /// Destroy building
    /// </summary>
    private void DestroyBuilding()
    {
        OnDestroyed?.Invoke();
        EventManager.Instance.Trigger(GameEvents.BUILDING_DESTROYED, this);
        GameManager.Instance.BuildingManager.DestroyBuilding(this);
    }
}

/// <summary>
/// Building type enumeration
/// </summary>
public enum BuildingType
{
    // Housing
    Tent,
    SmallHouse,
    LargeHouse,
    StrongHouse,

    // Infrastructure
    Kitchen,
    Storage,
    Toilet,
    Bathhouse,

    // Production
    Forge,
    Workshop,
    Garden,
    AnimalPen,

    // Defense
    Fence,
    Watchtower,

    // Special
    MeetingHall,
    EntertainmentArea
}

/// <summary>
/// Building data structure
/// </summary>
[System.Serializable]
public class BuildingData
{
    public BuildingType Type;
    public GameObject Prefab;
    public List<ResourceCost> Costs;
    public float ConstructionTime;
    public int MaxHealth;
    public string Name;
    public string Description;
}

