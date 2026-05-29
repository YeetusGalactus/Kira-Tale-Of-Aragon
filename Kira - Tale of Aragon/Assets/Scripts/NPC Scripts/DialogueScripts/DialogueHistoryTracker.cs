using UnityEngine;
using System.Collections.Generic;
public class DialogueHistoryTracker : MonoBehaviour
{
  
    private readonly HashSet<ActorSO> spokenNPCs = new HashSet<ActorSO>();

    private readonly HashSet<DialogueSO> rewardedDialogues = new HashSet<DialogueSO>();


    public void RecordNPC(ActorSO actorSO) {
        spokenNPCs.Add(actorSO);

        Debug.Log("Just spoke to: " + actorSO.actorName);
    }

    public bool HasSpokenWith(ActorSO actorSO) {
        return spokenNPCs.Contains(actorSO);
    }



    public void RecordReward(DialogueSO dialogueSO) {
        rewardedDialogues.Add(dialogueSO);
    }

    public bool HasRecievedReward(DialogueSO dialogueSO) {
        return rewardedDialogues.Contains(dialogueSO);
    }
}
