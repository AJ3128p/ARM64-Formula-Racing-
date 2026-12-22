using UnityEngine;

/// <summary>
/// Holds touch-button states for the player car.
/// Wire UI EventTrigger PointerDown/PointerUp to the Press/Release methods.
/// </summary>
public class MobileRaceInput : MonoBehaviour
{
    public bool Accelerating { get; private set; }
    public bool Braking { get; private set; }
    public float Steering { get; private set; }

    public void PressAccelerate() => Accelerating = true;
    public void ReleaseAccelerate() => Accelerating = false;
    public void PressBrake() => Braking = true;
    public void ReleaseBrake() => Braking = false;

    public void PressLeft() => Steering = -1f;
    public void PressRight() => Steering = 1f;

    public void ReleaseLeft()
    {
        if (Steering < 0f) Steering = 0f;
    }

    public void ReleaseRight()
    {
        if (Steering > 0f) Steering = 0f;
    }
}
