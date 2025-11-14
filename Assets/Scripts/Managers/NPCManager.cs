using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages NPCs - Spawning, tasks, relationships
/// </summary>
public class NPCManager : MonoBehaviour
{
    [Header("NPC Data")]
    [SerializeField] private List<NPC> npcs = new List<NPC>();
    [SerializeField] private Dictionary<string, NPCData> npcDatabase = new Dictionary<string, NPCData>();

    // Events
    public event Action<NPC> OnNPCSpawned;
    public event Action<NPC> OnNPCDied;

    /// <summary>
    /// Initialize NPC manager
    /// </summary>
    public void Initialize()
    {
        LoadNPCDatabase();
        
        Debug.Log("NPCManager initialized");
    }

    /// <summary>
    /// Load NPC database
    /// </summary>
    private void LoadNPCDatabase()
    {
        // TODO: Load from ScriptableObject
    }

    /// <summary>
    /// Spawn NPC
    /// </summary>
    public NPC SpawnNPC(string npcId, Vector3 position)
    {
        if (!npcDatabase.ContainsKey(npcId))
        {
            Debug.LogWarning($"NPC {npcId} not found in database");
            return null;
        }

        NPCData data = npcDatabase[npcId];
        GameObject npcObject = Instantiate(data.Prefab, position, Quaternion.identity);
        NPC npc = npcObject.GetComponent<NPC>();
        
        if (npc == null)
        {
            npc = npcObject.AddComponent<NPC>();
        }

        npc.Initialize(data);
        npcs.Add(npc);
        
        OnNPCSpawned?.Invoke(npc);
        EventManager.Instance.Trigger(GameEvents.NPC_SPAWNED, npc);

        return npc;
    }

    /// <summary>
    /// Assign task to NPC
    /// </summary>
    public void AssignTask(NPC npc, Task task)
    {
        if (npcs.Contains(npc))
        {
            npc.AssignTask(task);
            EventManager.Instance.Trigger(GameEvents.NPC_TASK_ASSIGNED, task);
        }
    }

    /// <summary>
    /// Update all NPCs
    /// </summary>
    private void Update()
    {
        foreach (var npc in npcs)
        {
            if (npc != null)
            {
                npc.UpdateNPC(Time.deltaTime);
            }
        }
    }

    /// <summary>
    /// Get all NPCs
    /// </summary>
    public List<NPC> GetAllNPCs()
    {
        return new List<NPC>(npcs);
    }
}

/// <summary>
/// NPC class (placeholder - would be fully implemented)
/// </summary>
public class NPC : MonoBehaviour
{
    private NPCData data;
    private Task currentTask;

    public void Initialize(NPCData npcData)
    {
        data = npcData;
    }

    public void AssignTask(Task task)
    {
        currentTask = task;
    }

    public void UpdateNPC(float deltaTime)
    {
        // Update NPC behavior
        if (currentTask != null)
        {
            // Work on task
        }
    }
}

/// <summary>
/// NPC Data structure
/// </summary>
[System.Serializable]
public class NPCData
{
    public string Id;
    public string Name;
    public NPCType Type;
    public GameObject Prefab;
    public SurvivalStats BaseStats;
}

/// <summary>
/// NPC Type enumeration
/// </summary>
public enum NPCType
{
    Blacksmith,     // Ông Minh
    Doctor,         // Bác sĩ Lan
    Teacher,        // Cô Hương
    Singer,         // Anh Tuấn
    Farmer,         // Chị Mai
    Carpenter,      // Anh Dũng
    Student,        // Em Hoa
    Fisherman       // Ông Sơn
}

/// <summary>
/// Task class (placeholder)
/// </summary>
public class Task
{
    public string Name;
    public TaskType Type;
    public float Progress;
    public bool IsCompleted;
}

public enum TaskType
{
    Gather,
    Build,
    Craft,
    Farm,
    Fish,
    Hunt
}

