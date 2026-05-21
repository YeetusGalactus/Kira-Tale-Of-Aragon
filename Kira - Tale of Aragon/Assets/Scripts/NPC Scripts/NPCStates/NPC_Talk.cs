using UnityEngine;
using UnityEngine.InputSystem;

public class NPC_Talk : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Animator interactionAnim;
    public DialogueSO dialogueSO;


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
            if(DialogueManager.Instance.isDialogueActive) {
                DialogueManager.Instance.AdvanceDialogue();
            } else {
                DialogueManager.Instance.StartDialogue(dialogueSO);
            }
        }
    }
}
