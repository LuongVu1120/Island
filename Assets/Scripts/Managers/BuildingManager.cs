using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages building system - Construction, placement, etc.
/// </summary>
public class BuildingManager : MonoBehaviour
{
    [Header("Building Data")]
    [SerializeField] private List<Building> buildings = new List<Building>();
    [SerializeField] private Dictionary<BuildingType, BuildingData> buildingDatabase = new Dictionary<BuildingType, BuildingData>();

    [Header("Building Queue")]
    [SerializeField] private Queue<BuildingTask> buildingQueue = new Queue<BuildingTask>();

    // Events
    public event Action<Building> OnBuildingCompleted;
    public event Action<Building> OnBuildingDestroyed;
    public event Action<Building> OnBuildingStarted;

    private ResourceManager resourceManager;

    /// <summary>
    /// Initialize building manager
    /// </summary>
    public void Initialize()
    {
        resourceManager = GameManager.Instance.ResourceManager;
        LoadBuildingDatabase();
        
        Debug.Log("BuildingManager initialized");
    }

    /// <summary>
    /// Load building database (would load from ScriptableObject in full implementation)
    /// </summary>
    private void LoadBuildingDatabase()
    {
        // TODO: Load from ScriptableObject
        // For now, create some default building data
    }

    /// <summary>
    /// Check if can build at position
    /// </summary>
    public bool CanBuild(BuildingType type, Vector3 position)
    {
        if (!buildingDatabase.ContainsKey(type))
        {
            Debug.LogWarning($"Building type {type} not found in database");
            return false;
        }

        BuildingData data = buildingDatabase[type];

        // Check if has resources
        if (!resourceManager.HasResources(data.Costs))
        {
            return false;
        }

        // Check if position is valid (not overlapping, not on water, etc.)
        if (!IsValidPosition(position, data))
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Start building
    /// </summary>
    public Building StartBuilding(BuildingType type, Vector3 position)
    {
        if (!CanBuild(type, position))
        {
            Debug.LogWarning($"Cannot build {type} at {position}");
            return null;
        }

        BuildingData data = buildingDatabase[type];

        // Remove resources
        if (!resourceManager.RemoveResources(data.Costs))
        {
            Debug.LogWarning("Failed to remove resources for building");
            return null;
        }

        // Create building
        GameObject buildingObject = new GameObject($"Building_{type}");
        buildingObject.transform.position = position;
        Building building = buildingObject.AddComponent<Building>();
        building.Initialize(data);

        buildings.Add(building);
        OnBuildingStarted?.Invoke(building);
        EventManager.Instance.Trigger(GameEvents.BUILDING_STARTED, building);

        // Start construction
        building.StartConstruction();

        return building;
    }

    /// <summary>
    /// Check if position is valid for building
    /// </summary>
    private bool IsValidPosition(Vector3 position, BuildingData data)
    {
        // Check if position is on ground
        RaycastHit hit;
        if (!Physics.Raycast(position + Vector3.up * 10f, Vector3.down, out hit, 20f))
        {
            return false;
        }

        // Check if not overlapping with other buildings
        foreach (var building in buildings)
        {
            if (Vector3.Distance(building.transform.position, position) < 2f)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Destroy building
    /// </summary>
    public void DestroyBuilding(Building building)
    {
        if (buildings.Contains(building))
        {
            buildings.Remove(building);
            OnBuildingDestroyed?.Invoke(building);
            EventManager.Instance.Trigger(GameEvents.BUILDING_DESTROYED, building);
            Destroy(building.gameObject);
        }
    }

    /// <summary>
    /// Get all buildings
    /// </summary>
    public List<Building> GetAllBuildings()
    {
        return new List<Building>(buildings);
    }
}

/// <summary>
/// Building task for queue
/// </summary>
[System.Serializable]
public class BuildingTask
{
    public BuildingType Type;
    public Vector3 Position;
    public float Priority;
}

