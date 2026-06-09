using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Transform groundCheck;
    public float moveSpeed = 5f;
    public float sprintSpeed = 10f;
    public float jumpForce = 5f;
    public PlayerStates currentState;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isSprinting;
    private bool canJump;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentState = PlayerStates.Idle;
    }

    private void Update()
    {
        canJump = Physics2D.OverlapCircle(groundCheck.position, 0.1f, LayerMask.GetMask("Ground"));
    }

    private void FixedUpdate()
    {
        float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput.x * currentSpeed, rb.linearVelocity.y);

        if (moveInput.x != 0)
            currentState = isSprinting ? PlayerStates.Sprinting : PlayerStates.Walking;
        else
            currentState = PlayerStates.Idle;

        float scaleX = transform.localScale.x;
        if (moveInput.x < 0f)
            scaleX = -Mathf.Abs(transform.localScale.x);
        else if (moveInput.x > 0f)
            scaleX = Mathf.Abs(transform.localScale.x);

        transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Jump()
    {
        if (canJump)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            canJump = false;
        }
    }

    public void SetSprinting(bool sprinting)
    {
        isSprinting = sprinting;
    }
}