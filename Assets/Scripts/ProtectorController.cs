using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProtectorController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.5f;

    [Header("Spray Settings")]
    public GameObject sprayPrefab;
    public Transform firePoint;
    public float sprayForce = 30f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 3f;
    private float rotationY = 0f; // horizontal rotation

    private Rigidbody rb;
    private Vector3 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false; 
        rb.constraints = RigidbodyConstraints.FreezeRotation; 
    }

    void Update()
    {
        // ouse rotantion
        float mouseX = Input.GetAxis("Mouse X");
        rotationY += mouseX * mouseSensitivity;
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

        // input from player
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(h, 0, v).normalized;

        // shooting 
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && sprayPrefab != null && firePoint != null)
        {
            ShootSpray();
        }
    }


    void FixedUpdate()
    {
        if (moveInput.sqrMagnitude > 0.001f)
        {
            Vector3 move = transform.TransformDirection(moveInput) * moveSpeed;
            rb.AddForce(move, ForceMode.VelocityChange);
        }
    }


    void ShootSpray()
    {
        if (sprayPrefab == null || firePoint == null) return;

        GameObject s = Instantiate(sprayPrefab, firePoint.position, firePoint.rotation);

        Rigidbody srb = s.GetComponent<Rigidbody>();
        if (srb != null)
        {
            srb.velocity = Vector3.zero; 
            srb.AddForce(firePoint.forward * sprayForce, ForceMode.Impulse);
        }
    }
}
