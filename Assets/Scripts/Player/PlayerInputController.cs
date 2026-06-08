using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMovement>();
        playerShooting = GetComponent<PlayerShooting>();
    }

    private void OnEnable()
    {
        playerInput.onActionTriggered += OnActionTriggered;
    }

    private void OnDisable()
    {
        playerInput.onActionTriggered -= OnActionTriggered;
    }

    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        if (context.action.name == "Move")
        {
            playerMovement.Move(context);
        }
        if (context.action.name == "Sprint")
        {
            if (context.performed)
            {
                playerMovement.SetSprinting(true);
            }
            if (context.canceled)
            {
                playerMovement.SetSprinting(false);
            }
        }

        if (context.action.name == "Jump" && context.performed)
        {
            playerMovement.Jump();
        }

        if (context.action.name == "Shoot" && context.performed)
        {
            playerShooting.Shoot();
        }

        if (context.action.name == "Reload" && context.performed)
        {
            playerShooting.Reload();
        }
    }
}
