using UnityEngine;

/// <summary>Lightweight chase camera for the player car.</summary>
public class SimpleFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -8f);
    public float positionSmooth = 6f;
    public float rotationSmooth = 7f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 wantedPosition = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(
            transform.position, wantedPosition, positionSmooth * Time.deltaTime);

        Vector3 lookPoint = target.position + target.forward * 5f + Vector3.up * 1.2f;
        Quaternion wantedRotation = Quaternion.LookRotation(lookPoint - transform.position);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, wantedRotation, rotationSmooth * Time.deltaTime);
    }
}
