using UnityEngine;

public class BallMovementAssist : MonoBehaviour
{
    Rigidbody rb;

    public float speedMultiplier = 1.05f;

    public float maxSpeed = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 horizontalVelocity =
            new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (horizontalVelocity.magnitude > 0.1f)
        {
            rb.linearVelocity += horizontalVelocity.normalized
                * speedMultiplier
                * Time.fixedDeltaTime;
        }

        horizontalVelocity =
            new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(
                horizontalVelocity.x,
                0,
                horizontalVelocity.z
            );
        }
    }
}