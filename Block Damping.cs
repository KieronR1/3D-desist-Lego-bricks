using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BlockDamping : MonoBehaviour
{
    public float horizontalDamping = 10f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;

        float damping = Mathf.Exp(
            -horizontalDamping * Time.fixedDeltaTime
        );

        velocity.x *= damping;
        velocity.z *= damping;

        rb.linearVelocity = velocity;
    }
}
