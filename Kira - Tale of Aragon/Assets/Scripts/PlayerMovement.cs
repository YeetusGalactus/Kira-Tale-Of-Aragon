using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // variables ---------------------------------------------------------
    [SerializeField] private float moveSpeed = 5f;
    private Vector2 moveInput;

    //component references
    private Rigidbody2D rb;
    private Animator animator;

    // functions --------------------------------------------------------- 
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {

        rb.linearVelocity = moveInput * moveSpeed;
        
    }

    //movement
    public void Move(InputAction.CallbackContext context) {

        moveInput = context.ReadValue<Vector2>();

        if(moveInput != Vector2.zero) {
            animator.SetBool("isWalking", true);

            animator.SetFloat("InputX", moveInput.x);
            animator.SetFloat("InputY", moveInput.y);

            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
        else {
            animator.SetBool("isWalking", false);
        }
        
        
    }


}
