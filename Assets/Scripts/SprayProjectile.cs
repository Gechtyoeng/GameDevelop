using UnityEngine;

public class SprayProjectile : MonoBehaviour
{
    public float lifeTime = 5f;
    public float speed = 180f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(transform.forward * speed, ForceMode.Impulse);
        }

        Destroy(gameObject, lifeTime);
    }

    public void Init(Vector3 velocity)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb) rb.velocity = velocity;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Monster"))
        {
            GameManager.Instance.MonsterKilled(other.gameObject);
            Destroy(gameObject);
        }
    }
}
