using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;
    private Rigidbody2D rb;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        playerMovement = GetComponent<PlayerMovement>();
        playerShooting = GetComponent<PlayerShooting>();
    }

    void Update()
    {
        float speed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", speed);

        PlayerStates currentState = playerMovement.currentState;

        bool isSprinting = currentState == PlayerStates.Sprinting && speed > 0.1f;
        animator.SetBool("IsSprinting", isSprinting);
    }
}
