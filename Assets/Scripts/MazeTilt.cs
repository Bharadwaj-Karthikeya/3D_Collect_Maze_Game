using UnityEngine;

public class MazeTilt : MonoBehaviour
{
    public float tiltAmount = 10f;
    public float smooth = 5f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float xTilt = Mathf.Clamp(v * tiltAmount, -10f, 10f);
        float zTilt = Mathf.Clamp(-h * tiltAmount, -10f, 10f);

        Quaternion target = Quaternion.Euler(
            xTilt,
            0,
            zTilt
        );

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                target,
                smooth * Time.fixedDeltaTime
            )
        );
    }
}