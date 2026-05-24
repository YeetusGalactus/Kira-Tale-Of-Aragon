using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NPC_Talk : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Animator interactionAnim;

    public List<DialogueSO> conversations;
    public DialogueSO currentConversation;


    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();


    }

    private void OnEnable() {
        rb.linearVelocity = Vector2.zero;
        //rb.bodyType = RigidbodyType2D.Static;
        anim.Play("Idle");
        interactionAnim.Play("Open");
    }

    private void OnDisable() {
        interactionAnim.Play("Close");
        //rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void Update() {
        if(Keyboard.current.fKey.wasPressedThisFrame) {
            if(GameManager.Instance.DialogueManager.isDialogueActive) {
                GameManager.Instance.DialogueManager.AdvanceDialogue();
            } else {
                CheckForNewConversation();
                GameManager.Instance.DialogueManager.StartDialogue(currentConversation);
            }
        }
    }

    private void CheckForNewConversation() {
        for(int i = 0; i < conversations.Count; i++) {

            var convo = conversations[i];

            if(convo != null && convo.IsConditionMet()) {

                currentConversation = convo;

                //Remove this if it's one-time only
                if(convo.removeAfterPlay) {
                    conversations.RemoveAt(i);
                }

                //remove other dialogues when quest is completed
                if(convo.removeTheseOnPlay != null && convo.removeTheseOnPlay.Count > 0) {
                    foreach( var toRemove in convo.removeTheseOnPlay) {
                        conversations.Remove(toRemove);
                    }
                }
                break;
            }
        }
    }
}
