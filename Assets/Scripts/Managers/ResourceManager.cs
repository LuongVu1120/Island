using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages all game resources
/// Handles resource collection, storage, and consumption
/// </summary>
public class ResourceManager : MonoBehaviour
{
    [Header("Resource Data")]
    [SerializeField] private Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();

    [Header("Storage")]
    [SerializeField] private List<Storage> storages = new List<Storage>();

    // Events
    public event Action<ResourceType, int> OnResourceChanged;
    public event Action<ResourceType> OnResourceDepleted;

    /// <summary>
    /// Initialize resource manager
    /// </summary>
    public void Initialize()
    {
        // Initialize all resource types to 0
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
        {
            if (!resources.ContainsKey(type))
            {
                resources[type] = 0;
            }
        }

        Debug.Log("ResourceManager initialized");
    }

    /// <summary>
    /// Add resource
    /// </summary>
    /// <param name="type">Resource type</param>
    /// <param name="amount">Amount to add</param>
    public void AddResource(ResourceType type, int amount)
    {
        if (amount <= 0) return;

        if (!resources.ContainsKey(type))
        {
            resources[type] = 0;
        }

        resources[type] += amount;
        OnResourceChanged?.Invoke(type, resources[type]);
        EventManager.Instance.Trigger(GameEvents.RESOURCE_ADDED, new ResourceEventData { Type = type, Amount = amount });

        Debug.Log($"Added {amount} {type}. Total: {resources[type]}");
    }

    /// <summary>
    /// Remove resource
    /// </summary>
    /// <param name="type">Resource type</param>
    /// <param name="amount">Amount to remove</param>
    /// <returns>True if successful, false if not enough resources</returns>
    public bool RemoveResource(ResourceType type, int amount)
    {
        if (amount <= 0) return true;

        if (!resources.ContainsKey(type) || resources[type] < amount)
        {
            Debug.LogWarning($"Not enough {type}. Required: {amount}, Available: {GetResource(type)}");
            return false;
        }

        resources[type] -= amount;
        OnResourceChanged?.Invoke(type, resources[type]);
        EventManager.Instance.Trigger(GameEvents.RESOURCE_REMOVED, new ResourceEventData { Type = type, Amount = amount });

        // Check if depleted
        if (resources[type] <= 0)
        {
            OnResourceDepleted?.Invoke(type);
            EventManager.Instance.Trigger(GameEvents.RESOURCE_DEPLETED, type);
        }

        Debug.Log($"Removed {amount} {type}. Remaining: {resources[type]}");
        return true;
    }

    /// <summary>
    /// Get current amount of resource
    /// </summary>
    /// <param name="type">Resource type</param>
    /// <returns>Current amount</returns>
    public int GetResource(ResourceType type)
    {
        return resources.ContainsKey(type) ? resources[type] : 0;
    }

    /// <summary>
    /// Check if has enough resource
    /// </summary>
    /// <param name="type">Resource type</param>
    /// <param name="amount">Required amount</param>
    /// <returns>True if has enough</returns>
    public bool HasResource(ResourceType type, int amount)
    {
        return GetResource(type) >= amount;
    }

    /// <summary>
    /// Check if has all required resources
    /// </summary>
    /// <param name="costs">List of resource costs</param>
    /// <returns>True if has all resources</returns>
    public bool HasResources(List<ResourceCost> costs)
    {
        foreach (var cost in costs)
        {
            if (!HasResource(cost.Type, cost.Amount))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Remove multiple resources at once
    /// </summary>
    /// <param name="costs">List of resource costs</param>
    /// <returns>True if all resources were removed successfully</returns>
    public bool RemoveResources(List<ResourceCost> costs)
    {
        // First check if we have all resources
        if (!HasResources(costs))
        {
            return false;
        }

        // Remove all resources
        foreach (var cost in costs)
        {
            RemoveResource(cost.Type, cost.Amount);
        }

        return true;
    }

    /// <summary>
    /// Get all resources as dictionary
    /// </summary>
    /// <returns>Dictionary of all resources</returns>
    public Dictionary<ResourceType, int> GetAllResources()
    {
        return new Dictionary<ResourceType, int>(resources);
    }
}

/// <summary>
/// Resource type enumeration
/// </summary>
public enum ResourceType
{
    // Basic Resources
    Wood,
    Stone,
    Metal,
    
    // Food Resources
    Food,
    Water,
    Meat,
    Fish,
    Vegetables,
    
    // Special Resources
    Herbs,
    Seeds,
    Cloth,
    Rope,
    
    // Advanced Resources
    Leather,
    Bone,
    Gem
}

/// <summary>
/// Resource cost structure
/// </summary>
[System.Serializable]
public class ResourceCost
{
    public ResourceType Type;
    public int Amount;

    public ResourceCost(ResourceType type, int amount)
    {
        Type = type;
        Amount = amount;
    }
}

/// <summary>
/// Resource event data
/// </summary>
public class ResourceEventData
{
    public ResourceType Type;
    public int Amount;
}

/// <summary>
/// Storage class for storing resources
/// </summary>
[System.Serializable]
public class Storage
{
    public string Name;
    public int MaxCapacity;
    public Dictionary<ResourceType, int> StoredResources = new Dictionary<ResourceType, int>();

    public Storage(string name, int maxCapacity)
    {
        Name = name;
        MaxCapacity = maxCapacity;
    }
}

