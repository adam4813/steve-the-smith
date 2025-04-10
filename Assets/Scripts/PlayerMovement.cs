using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of the player
    [SerializeField] private float jumpForce = 5f; // Jump force of the player
    [SerializeField] private float wallJumpForce = 5f; // Wall jump force
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private LayerMask groundLayer; // Layer for ground detection
    [SerializeField] private float groundCheckDistance = 0.1f; // Distance for ground check
    [SerializeField] private float wallCheckDistance = 0.1f; // Distance for wall check

    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private PlayerInput playerInput; // Reference to the PlayerInput component
    private InputAction moveAction; // Reference to the Move action
    private InputAction jumpAction; // Reference to the Jump action

    private Vector2 moveInput; // Store movement input
    private bool isGrounded; // Check if the player is grounded
    private bool isTouchingWall; // Check if the player is touching a wall
    private bool facingRight = true; // Check if the player is facing right

    private void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;
        jumpAction.performed += OnJump;
    }

    private void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;
        jumpAction.performed -= OnJump;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        switch (moveInput.x)
        {
            case > 0 when !facingRight:
            case < 0 when facingRight:
                Flip();
                break;
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        var scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpSound.Play();
        }
        else if (isTouchingWall)
        {
            // Wall jump logic
            var wallJumpDirection = facingRight ? Vector2.left : Vector2.right;
            rb.AddForce((Vector2.up + wallJumpDirection) * wallJumpForce, ForceMode2D.Impulse);
            jumpSound.Play();

            if ((facingRight && wallJumpDirection == Vector2.left) ||
                (!facingRight && wallJumpDirection == Vector2.right))
            {
                Flip();
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Move the player
        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);

        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
        var direction = facingRight ? Vector2.right : Vector2.left;
        isTouchingWall = Physics2D.Raycast(transform.position, direction, wallCheckDistance, groundLayer);
    }

    public bool IsFacingRight()
    {
        return facingRight;
    }
}