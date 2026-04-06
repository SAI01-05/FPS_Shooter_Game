using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    public PlayerInput.OnFootActions onFoot;

    private PlayerMotor motor;
    private PlayerLook look;

    void Awake()
    {
        // Initialize PlayerInput and OnFoot action map
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;

        // Cache motor and look components
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();

        // Bind jump action
        onFoot.Jump.performed += ctx =>
        {
            // Only jump if game is not over or paused
            if (!GameOverManager.isGameOver && !PauseManager.isPausedGlobal)
                motor.Jump();
        };
    }

    void FixedUpdate()
    {
        // Block movement if game over or paused
        if (GameOverManager.isGameOver || PauseManager.isPausedGlobal) return;

        // Process movement input
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    void LateUpdate()
    {
        // Block camera look if game over or paused
        if (GameOverManager.isGameOver || PauseManager.isPausedGlobal) return;

        // Process look input
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}