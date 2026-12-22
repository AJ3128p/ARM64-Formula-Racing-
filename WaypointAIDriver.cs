using UnityEngine;

/// <summary>
/// Simple waypoint-following opponent driver.
/// Assign waypoints in racing order and a Rigidbody to the same car.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class WaypointAIDriver : MonoBehaviour
{
    public Transform[] waypoints;
    public float acceleration = 25f;
    public float maxSpeed = 42f;
    public float turnRate = 100f;
    public float waypointReachDistance = 8f;
    [Range(0.1f, 1f)] public float cornerSpeedFactor = 0.72f;

    private Rigidbody body;
    private int currentWaypoint;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[currentWaypoint];
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude < waypointReachDistance)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            target = waypoints[currentWaypoint];
            toTarget = target.position - transform.position;
            toTarget.y = 0f;
        }

        if (toTarget.sqrMagnitude < 0.01f) return;

        Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        body.MoveRotation(Quaternion.RotateTowards(
            body.rotation, desired, turnRate * Time.fixedDeltaTime));

        float angle = Vector3.Angle(transform.forward, toTarget.normalized);
        float targetSpeed = maxSpeed * (angle > 35f ? cornerSpeedFactor : 1f);
        if (body.velocity.magnitude < targetSpeed)
            body.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
    }
}
