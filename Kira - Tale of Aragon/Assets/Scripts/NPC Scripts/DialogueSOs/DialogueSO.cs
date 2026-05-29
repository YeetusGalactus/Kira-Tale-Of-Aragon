using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSO", menuName = "Dialogue/DialogueNode")]
public class DialogueSO : ScriptableObject
{
    public DialogueLine[] lines;
    public DialogueOption[] options;
    public DialogueReward[] rewards;

    [Header("Conditional Requirements (Optional)")]
    //actors
    public ActorSO[] requiredNPCs;


    //items
    public ItemSO[] requiredItems;

    //location
    public LocationSO[] requiredLocations;

    [Header("Control Flags")]
    public bool removeAfterPlay;
    public List<DialogueSO> removeTheseOnPlay;

    public bool IsConditionMet() {
        if(requiredNPCs.Length > 0) {
            foreach (var npc in requiredNPCs) {
                if(!GameManager.Instance.DialogueHistoryTracker.HasSpokenWith(npc))
                    return false;
            }
        }

        if(requiredLocations.Length > 0) {
            foreach(var location in requiredLocations) {
                if(!GameManager.Instance.LocationHistoryTracker.HasVisited(location)) {
                    return false;
                }
            }
        }

        if(requiredItems.Length > 0) {
            foreach (var item in requiredItems) {
                if(!InventoryManager.Instance.HasItem(item)) {
                return false;
                }
            }
        }

        return true;
    }
}

[System.Serializable]
public class DialogueLine
{
    public ActorSO speaker;
    [TextArea(3,5)] public string text;
}

[System.Serializable]
public class DialogueOption
{
    public string optionText;
    public DialogueSO nextDialogue;
}

[System.Serializable]
public class DialogueReward
{
    public ItemSO item;
    public int quantity;
}
