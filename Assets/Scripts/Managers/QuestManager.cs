using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages quests - Main quests, side quests, etc.
/// </summary>
public class QuestManager : MonoBehaviour
{
    [Header("Quest Data")]
    [SerializeField] private List<Quest> activeQuests = new List<Quest>();
    [SerializeField] private List<Quest> completedQuests = new List<Quest>();
    [SerializeField] private Dictionary<string, QuestData> questDatabase = new Dictionary<string, QuestData>();

    // Events
    public event Action<Quest> OnQuestStarted;
    public event Action<Quest> OnQuestCompleted;
    public event Action<Quest> OnQuestFailed;

    /// <summary>
    /// Initialize quest manager
    /// </summary>
    public void Initialize()
    {
        LoadQuestDatabase();
        
        Debug.Log("QuestManager initialized");
    }

    /// <summary>
    /// Load quest database
    /// </summary>
    private void LoadQuestDatabase()
    {
        // TODO: Load from ScriptableObject
    }

    /// <summary>
    /// Start quest
    /// </summary>
    public void StartQuest(string questId)
    {
        if (!questDatabase.ContainsKey(questId))
        {
            Debug.LogWarning($"Quest {questId} not found in database");
            return;
        }

        QuestData data = questDatabase[questId];
        Quest quest = new Quest(data);
        activeQuests.Add(quest);
        
        OnQuestStarted?.Invoke(quest);
        EventManager.Instance.Trigger(GameEvents.QUEST_STARTED, quest);
    }

    /// <summary>
    /// Update quest objective
    /// </summary>
    public void UpdateQuest(string questId, QuestObjective objective)
    {
        Quest quest = activeQuests.Find(q => q.Id == questId);
        if (quest != null)
        {
            quest.UpdateObjective(objective);
            EventManager.Instance.Trigger(GameEvents.QUEST_OBJECTIVE_UPDATED, quest);

            if (quest.IsCompleted())
            {
                CompleteQuest(quest);
            }
        }
    }

    /// <summary>
    /// Complete quest
    /// </summary>
    private void CompleteQuest(Quest quest)
    {
        activeQuests.Remove(quest);
        completedQuests.Add(quest);

        // Give rewards
        GiveRewards(quest.Rewards);

        OnQuestCompleted?.Invoke(quest);
        EventManager.Instance.Trigger(GameEvents.QUEST_COMPLETED, quest);
    }

    /// <summary>
    /// Give quest rewards
    /// </summary>
    private void GiveRewards(QuestReward rewards)
    {
        // Give resources
        if (rewards.Resources != null)
        {
            foreach (var resource in rewards.Resources)
            {
                GameManager.Instance.ResourceManager.AddResource(resource.Type, resource.Amount);
            }
        }

        // Give items, experience, etc.
        // TODO: Implement
    }

    /// <summary>
    /// Get active quests
    /// </summary>
    public List<Quest> GetActiveQuests()
    {
        return new List<Quest>(activeQuests);
    }
}

/// <summary>
/// Quest class
/// </summary>
[System.Serializable]
public class Quest
{
    public string Id;
    public string Name;
    public string Description;
    public QuestType Type;
    public List<QuestObjective> Objectives;
    public QuestReward Rewards;
    private bool isCompleted;

    public Quest(QuestData data)
    {
        Id = data.Id;
        Name = data.Name;
        Description = data.Description;
        Type = data.Type;
        Objectives = new List<QuestObjective>(data.Objectives);
        Rewards = data.Rewards;
        isCompleted = false;
    }

    public bool IsCompleted()
    {
        foreach (var objective in Objectives)
        {
            if (!objective.IsCompleted)
            {
                return false;
            }
        }
        isCompleted = true;
        return true;
    }

    public void UpdateObjective(QuestObjective updatedObjective)
    {
        foreach (var objective in Objectives)
        {
            if (objective.Id == updatedObjective.Id)
            {
                objective.CurrentProgress = updatedObjective.CurrentProgress;
                // IsCompleted is a computed property, so we don't need to set it
                // It will automatically be calculated from CurrentProgress >= TargetAmount
                break;
            }
        }
    }
}

/// <summary>
/// Quest Data structure
/// </summary>
[System.Serializable]
public class QuestData
{
    public string Id;
    public string Name;
    public string Description;
    public QuestType Type;
    public List<QuestObjective> Objectives;
    public QuestReward Rewards;
}

/// <summary>
/// Quest Type enumeration
/// </summary>
public enum QuestType
{
    Main,
    Side,
    Daily
}

/// <summary>
/// Quest Objective
/// </summary>
[System.Serializable]
public class QuestObjective
{
    public string Id;
    public string Description;
    public ObjectiveType Type;
    public int TargetAmount;
    public int CurrentProgress;
    public bool IsCompleted => CurrentProgress >= TargetAmount;
}

public enum ObjectiveType
{
    Collect,
    Build,
    Kill,
    Talk,
    GoTo
}

/// <summary>
/// Quest Reward
/// </summary>
[System.Serializable]
public class QuestReward
{
    public List<ResourceCost> Resources;
    public int Experience;
    // Add more reward types as needed
}

