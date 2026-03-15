using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    
    [Header("Look Ahead Settings")]
    [SerializeField] private float lookAheadFactor = 3f;
    [SerializeField] private float lookAheadReturnSpeed = 0.5f;
    [SerializeField] private float lookAheadMoveThreshold = 0.1f;
    
    [Header("Bounds Settings")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 boundsMin;
    [SerializeField] private Vector2 boundsMax;
    
    // Internal variables
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 lookAheadPos;
    private float targetLookAheadX;
    private float actualLookAheadX;
    private bool updateLookAheadX;
    
    private PlayerMovement playerMovement;
    private Camera cam;
    
    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("No target assigned to CameraController!");
            target = GameObject.FindGameObjectWithTag("Player")?.transform;
            
            if (target == null)
            {
                Debug.LogError("No player found in scene! Please assign a target to CameraController.");
                enabled = false;
                return;
            }
        }
        
        playerMovement = target.GetComponent<PlayerMovement>();
        cam = GetComponent<Camera>();
        
        // Initialize position
        transform.position = GetDesiredPosition();
    }
    
    private void LateUpdate()
    {
        if (target == null) return;
        
        Vector3 desiredPosition = GetDesiredPosition();
        
        // Update look ahead
        UpdateLookAhead();
        
        // Add look ahead offset
        desiredPosition += Vector3.right * actualLookAheadX;
        
        if (useBounds)
        {
            // Apply camera bounds
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, boundsMin.x + halfWidth, boundsMax.x - halfWidth);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, boundsMin.y + halfHeight, boundsMax.y - halfHeight);
        }
        
        // Smoothly move camera
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            1f / smoothSpeed
        );
    }
    
    private Vector3 GetDesiredPosition()
    {
        return target.position + offset;
    }
    
    private void UpdateLookAhead()
    {
        if (playerMovement == null) return;
        
        float moveSign = Mathf.Sign(target.GetComponent<Rigidbody2D>().velocity.x);
        float moveAmount = Mathf.Abs(target.GetComponent<Rigidbody2D>().velocity.x);
        
        if (moveAmount > lookAheadMoveThreshold)
        {
            targetLookAheadX = lookAheadFactor * moveSign;
            updateLookAheadX = true;
        }
        else if (updateLookAheadX)
        {
            targetLookAheadX = 0;
            updateLookAheadX = false;
        }
        
        actualLookAheadX = Mathf.MoveTowards(
            actualLookAheadX,
            targetLookAheadX,
            lookAheadReturnSpeed * Time.deltaTime
        );
    }
    
    // Optional: Method to set camera bounds at runtime
    public void SetBounds(Vector2 min, Vector2 max)
    {
        useBounds = true;
        boundsMin = min;
        boundsMax = max;
    }
    
    // Optional: Method to disable bounds
    public void DisableBounds()
    {
        useBounds = false;
    }
    
    // Optional: Helper to visualize bounds in editor
    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            new Vector3((boundsMin.x + boundsMax.x) * 0.5f, (boundsMin.y + boundsMax.y) * 0.5f, 0f),
            new Vector3(boundsMax.x - boundsMin.x, boundsMax.y - boundsMin.y, 0f)
        );
    }
}