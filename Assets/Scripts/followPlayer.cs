using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    public Transform player;            

    [Header("Settings")]
    public float mouseSensitivity = 3f;  
    public float verticalClamp = 60f;    

    private float rotationX = 0f;      
    private float rotationY = 0f;        

    void Start()
    {
        if (player == null)
            Debug.LogError("Player not assigned to FirstPersonCamera.");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (player == null) return;

        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Horizontal rotation (Y axis)
        rotationY += mouseX;

        // Vertical rotation (X axis), clamped
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -verticalClamp, verticalClamp);

        // Apply rotation to camera
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);

        // Move camera to player's position
        transform.position = player.position + Vector3.up * 1.6f; 
    }

  
    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
