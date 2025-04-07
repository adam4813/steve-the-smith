using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of the player
    [SerializeField] private float jumpForce = 5f; // Jump force of the player
    [SerializeField] private AudioSource jumpSound;
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private PlayerInput playerInput; // Reference to the PlayerInput component
    private InputAction moveAction; // Reference to the Move action
    private InputAction jumpAction; // Reference to the Jump action

    private Vector2 moveInput; // Store movement input
    private bool isGrounded; // Check if the player is grounded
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
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = collision.contacts[0].normal.y > 0.5f;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f;
    }

    public bool IsFacingRight()
    {
        return facingRight;
    }
}