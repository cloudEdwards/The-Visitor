using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField] private float maxSpeed = 7f;

    [Header("Components")]
    private Rigidbody2D rb;
    private Animator animator; // You'll add this later for animations
    
    // Movement variables
    private Vector2 movement;
    private Vector2 currentVelocity;
    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        // Configure the Rigidbody2D
        rb.gravityScale = 0f;
        rb.drag = 5f; // Adds some smoothing to movement
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        // Get input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        
        // Normalize the movement vector to prevent faster diagonal movement
        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }

        isMoving = movement.magnitude > 0.1f;
        
        // Update animations (placeholder for when you add them)
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        // Calculate target velocity
        Vector2 targetVelocity = movement * moveSpeed;
        
        // Calculate new velocity with acceleration/deceleration
        if (isMoving)
        {
            // Accelerate towards target velocity
            currentVelocity = Vector2.MoveTowards(
                rb.velocity,
                targetVelocity,
                acceleration * Time.fixedDeltaTime
            );
        }
        else
        {
            // Decelerate to zero
            currentVelocity = Vector2.MoveTowards(
                rb.velocity,
                Vector2.zero,
                deceleration * Time.fixedDeltaTime
            );
        }
        
        // Clamp to max speed
        currentVelocity = Vector2.ClampMagnitude(currentVelocity, maxSpeed);
        
        // Apply movement
        rb.velocity = currentVelocity;
    }

    private void UpdateAnimations()
    {
        if (animator != null)
        {
            // These are placeholder animation parameters
            // You'll need to set up your own animation parameters in the Animator
            animator.SetBool("IsMoving", isMoving);
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
        }
    }
}