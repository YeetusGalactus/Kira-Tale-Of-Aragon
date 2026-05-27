using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // variables ---------------------------------------------------------
    [SerializeField] public float moveSpeed = 5f; // use to change player speed
    private Vector2 moveInput;

    //component references
    private Rigidbody2D rb;
    private Animator animator;

    private bool isKnockedBack; 
    // functions --------------------------------------------------------- 
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        isKnockedBack = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (isKnockedBack == false && !GameManager.Instance.DialogueManager.isDialogueActive) {

            rb.linearVelocity = moveInput * moveSpeed;
        }

        if(GameManager.Instance.DialogueManager.isDialogueActive) {
            animator.SetBool("isWalking", false);
            rb.linearVelocity = Vector2.zero;
        }

    }

    //movement
    public void Move(InputAction.CallbackContext context) {

        moveInput = context.ReadValue<Vector2>();
        
            if (moveInput != Vector2.zero) {
                animator.SetBool("isWalking", true);

                animator.SetFloat("InputX", moveInput.x);
                animator.SetFloat("InputY", moveInput.y);

                animator.SetFloat("LastInputX", moveInput.x);
                animator.SetFloat("LastInputY", moveInput.y);
            } else {
                animator.SetBool("isWalking", false);
            }
             
        
    }

    public void Knockback(Transform enemy, float force, float stunTime) {
        isKnockedBack = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.linearVelocity = direction * force;
        StartCoroutine(KnockbackCounter(stunTime));
    }

    IEnumerator KnockbackCounter(float stunTime) {
        yield return new WaitForSeconds(stunTime);
        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }
}
