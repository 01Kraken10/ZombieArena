using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TestMove : MonoBehaviour
{
    public float speed = 2f;
    public Transform target;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 direction = (target.position - transform.position).normalized;
        Vector3 nextPosition = rb.position + direction * speed * Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);
    }
}
