using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject sprayPrefab;
    public Transform firePoint;
    public float sprayForce = 20f;

    private Rigidbody rb;

    // Mouse rotation
    public float mouseSensitivity = 3f;
    private float rotationY = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleSpray();
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ).normalized;
        if (move.magnitude > 0.1f)
        {
            transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);
        }
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Horizontal rotation (rotate player)
        transform.Rotate(Vector3.up * mouseX);

        // Vertical rotation (optional, for camera only)
        rotationY -= mouseY;
        rotationY = Mathf.Clamp(rotationY, -60f, 60f); // limit up/down
        Camera.main.transform.localEulerAngles = new Vector3(rotationY, 0, 0);
    }

    void HandleSpray()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            ShootSpray();
        }
    }

    void ShootSpray()
    {
        GameObject spray = Instantiate(sprayPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rbSpray = spray.GetComponent<Rigidbody>();
        if (rbSpray != null)
        {
            rbSpray.isKinematic = false;
            rbSpray.AddForce(firePoint.forward * sprayForce, ForceMode.Impulse);
        }
    }
}
