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

        animator.SetBool("isWalking", true);

        if(context.canceled) {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }


}
