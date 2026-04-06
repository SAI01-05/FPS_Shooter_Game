using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    [Header("Movement Settings")]
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;

    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.0f;

    void Start()
    {
        // Cache CharacterController component
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Check if player is on the ground
        isGrounded = controller.isGrounded;
    }

    /// <summary>
    /// Process player movement input
    /// </summary>
    /// <param name="input">Vector2 input from player (x = horizontal, y = vertical)</param>
    public void ProcessMove(Vector2 input)
    {
        // Build movement vector
        Vector3 moveDirection = new Vector3(input.x, 0f, input.y);

        // Move in world space based on player orientation
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);

        // Apply gravity
        playerVelocity.y += gravity * Time.deltaTime;

        // Reset velocity when grounded
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; // small negative to keep grounded
        }

        // Apply vertical velocity
        controller.Move(playerVelocity * Time.deltaTime);
    }

    /// <summary>
    /// Make player jump if grounded
    /// </summary>
    public void Jump()
    {
        if (isGrounded)
        {
            // Formula: v = sqrt(h * -2 * g)
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}