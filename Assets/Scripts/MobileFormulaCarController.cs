using UnityEngine;

/// <summary>
/// Arcade-style formula car controller using Rigidbody physics.
/// Attach to a car with a Rigidbody and Collider.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class MobileFormulaCarController : MonoBehaviour
{
    [Header("Input")]
    public MobileRaceInput mobileInput;

    [Header("Driving")]
    public float acceleration = 32f;
    public float reverseAcceleration = 12f;
    public float maxSpeed = 55f;
    public float steeringDegreesPerSecond = 95f;
    public float brakingStrength = 45f;
    [Range(0f, 1f)] public float lateralGrip = 0.88f;

    [Header("Stability")]
    public float downforce = 18f;
    public float centreOfMassOffset = -0.45f;

    private Rigidbody body;

    public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.centerOfMass += Vector3.up * centreOfMassOffset;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        float throttle = 0f;
        float steer = 0f;
        bool brake = false;

        if (mobileInput != null)
        {
            throttle = mobileInput.Accelerating ? 1f : 0f;
            steer = mobileInput.Steering;
            brake = mobileInput.Braking;
        }
        else
        {
            throttle = Input.GetAxis("Vertical");
            steer = Input.GetAxis("Horizontal");
            brake = Input.GetKey(KeyCode.Space);
        }

        Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
        float forwardSpeed = localVelocity.z;

        if (throttle > 0f && body.velocity.magnitude < maxSpeed)
            body.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
        else if (throttle < 0f && forwardSpeed > -8f)
            body.AddForce(transform.forward * throttle * reverseAcceleration, ForceMode.Acceleration);

        if (brake)
            body.AddForce(-body.velocity.normalized * brakingStrength, ForceMode.Acceleration);

        float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 7f);
        float direction = forwardSpeed >= 0f ? 1f : -1f;
        Quaternion turn = Quaternion.Euler(
            0f, steer * steeringDegreesPerSecond * GameSettings.SteeringSensitivity * speedFactor * direction * Time.fixedDeltaTime, 0f);
        body.MoveRotation(body.rotation * turn);

        // Reduce sideways sliding while preserving some drift at speed.
        localVelocity = transform.InverseTransformDirection(body.velocity);
        localVelocity.x *= 1f - lateralGrip;
        body.velocity = transform.TransformDirection(localVelocity);

        body.AddForce(-transform.up * downforce * body.velocity.magnitude, ForceMode.Force);
    }
}
