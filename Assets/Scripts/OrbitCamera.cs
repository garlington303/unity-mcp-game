using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("The point the camera orbits around. Leave empty to orbit around world origin.")]
    public Transform target;
    
    [Header("Orbit Controls")]
    [Tooltip("Mouse sensitivity for orbiting")]
    public float mouseSensitivity = 3f;
    
    [Tooltip("Current distance from target")]
    public float distance = 10f;
    
    [Tooltip("Minimum and maximum zoom distance")]
    public float minDistance = 2f;
    public float maxDistance = 50f;
    
    [Tooltip("Zoom speed when scrolling")]
    public float zoomSpeed = 2f;
    
    [Header("Rotation Limits")]
    [Tooltip("Limit vertical rotation (pitch)")]
    public bool limitPitch = true;
    public float minPitch = -89f;
    public float maxPitch = 89f;
    
    [Header("Input Settings")]
    [Tooltip("Mouse button for orbiting (0=Left, 1=Right, 2=Middle)")]
    public int orbitButton = 1; // Right mouse button
    
    [Tooltip("Key to hold for panning")]
    public KeyCode panKey = KeyCode.LeftShift;
    
    [Tooltip("Pan speed")]
    public float panSpeed = 0.5f;
    
    private float currentYaw = 0f;
    private float currentPitch = 0f;
    private float currentRoll = 0f;
    
    void Start()
    {
        // Initialize angles based on current camera rotation
        Vector3 angles = transform.eulerAngles;
        currentYaw = angles.y;
        currentPitch = angles.x;
        currentRoll = angles.z;
        
        // If no target, create one at the point the camera is looking at
        if (target == null)
        {
            GameObject targetObj = new GameObject("Camera Target");
            target = targetObj.transform;
            target.position = transform.position + transform.forward * distance;
        }
        else
        {
            distance = Vector3.Distance(transform.position, target.position);
        }
        
        UpdateCameraPosition();
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        // Zoom with mouse scroll wheel
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
        
        // Pan camera (move target)
        if (Input.GetKey(panKey) && Input.GetMouseButton(orbitButton))
        {
            float panX = -Input.GetAxis("Mouse X") * panSpeed;
            float panY = -Input.GetAxis("Mouse Y") * panSpeed;
            
            target.Translate(transform.right * panX + transform.up * panY, Space.World);
        }
        // Orbit camera (rotate around target)
        else if (Input.GetMouseButton(orbitButton))
        {
            currentYaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            currentPitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            
            if (limitPitch)
            {
                currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
            }
        }
        
        // Roll with Q and E keys
        if (Input.GetKey(KeyCode.Q))
        {
            currentRoll += 50f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.E))
        {
            currentRoll -= 50f * Time.deltaTime;
        }
        
        // Reset roll with R key
        if (Input.GetKey(KeyCode.R))
        {
            currentRoll = Mathf.Lerp(currentRoll, 0f, Time.deltaTime * 5f);
        }
        
        UpdateCameraPosition();
    }
    
    void UpdateCameraPosition()
    {
        // Calculate rotation
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, currentRoll);
        
        // Calculate position based on rotation and distance
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + offset;
        
        // Look at target
        transform.LookAt(target);
        
        // Apply roll
        transform.Rotate(0, 0, currentRoll, Space.Self);
    }
    
    // Helper method to reset camera view
    public void ResetView()
    {
        currentYaw = 0f;
        currentPitch = 20f;
        currentRoll = 0f;
        distance = 10f;
        UpdateCameraPosition();
    }
}
