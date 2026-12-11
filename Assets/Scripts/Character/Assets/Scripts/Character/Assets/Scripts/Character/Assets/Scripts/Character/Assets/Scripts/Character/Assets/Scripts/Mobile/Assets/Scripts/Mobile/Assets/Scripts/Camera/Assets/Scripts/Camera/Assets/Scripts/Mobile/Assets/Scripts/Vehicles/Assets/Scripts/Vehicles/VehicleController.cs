
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public float acceleration = 12f;
    public float maxSpeed = 20f;
    public float steeringSpeed = 80f;

    private Rigidbody rb;

    private float throttle;
    private float steering;
    private bool isControlled;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!isControlled)
            return;

        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(
                transform.forward * throttle * acceleration,
                ForceMode.Acceleration
            );
        }

        if (rb.linearVelocity.magnitude > 0.5f)
        {
            float turn = steering * steeringSpeed * Time.fixedDeltaTime;

            rb.MoveRotation(
                rb.rotation * Quaternion.Euler(0f, turn, 0f)
            );
        }
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value)
    {
        steering = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetControlled(bool value)
    {
        isControlled = value;

        if (!value)
        {
            throttle = 0f;
            steering = 0f;
        }
    }
}
