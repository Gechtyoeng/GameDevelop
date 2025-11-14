using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MonsterAI : MonoBehaviour
{
    public float moveSpeed = 1.8f;
    public float rotationSpeed = 3f;
    public float eatDistance = 1.2f;

    private Rigidbody rb;
    private GameObject targetMushroom;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        FindNewTarget();
    }

    void FixedUpdate()
    {
        if (targetMushroom == null)
        {
            FindNewTarget();
            return;
        }

        Vector3 dir = targetMushroom.transform.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.001f) return;

        // rotate smoothly
        Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));

        // move forward
        Vector3 move = transform.forward * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        // eat if close
        if (Vector3.Distance(transform.position, targetMushroom.transform.position) < eatDistance)
        {
            GameManager.Instance.MushroomEaten(targetMushroom);
            FindNewTarget();
        }
    }

    void FindNewTarget()
    {
        GameObject[] mushrooms = GameObject.FindGameObjectsWithTag("Mushroom");
        if (mushrooms.Length > 0)
        {
            targetMushroom = mushrooms[Random.Range(0, mushrooms.Length)];
        }
        else
        {
            targetMushroom = null;
        }
    }
}
