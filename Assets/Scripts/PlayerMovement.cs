using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second")]
    public float moveSpeed = 5f;
    
    [Header("Optional: Rigidbody2D")]
    [Tooltip("If using physics, assign Rigidbody2D. Leave empty for transform-based movement.")]
    public Rigidbody2D rb;
    
    [Header("Movement Type")]
    [Tooltip("Use physics (Rigidbody2D) or direct transform movement")]
    public bool usePhysics = true;
    
    private Vector2 moveInput;
    
    void Start()
    {
        // Try to get Rigidbody2D if not assigned
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        
        // If still null and usePhysics is true, warn the user
        if (usePhysics && rb == null)
        {
            Debug.LogWarning("PlayerMovement: usePhysics is true but no Rigidbody2D found. Switching to transform movement.");
            usePhysics = false;
        }
    }
    
    void Update()
    {
        // Get input from keyboard (WASD or Arrow keys)
        moveInput.x = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrows
        moveInput.y = Input.GetAxisRaw("Vertical");   // W/S or Up/Down arrows
        
        // Normalize to prevent faster diagonal movement
        moveInput = moveInput.normalized;
        
        // If not using physics, move directly with transform
        if (!usePhysics)
        {
            transform.Translate(moveInput * moveSpeed * Time.deltaTime);
        }
    }
    
    void FixedUpdate()
    {
        // If using physics, apply movement in FixedUpdate
        if (usePhysics && rb != null)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }
}
