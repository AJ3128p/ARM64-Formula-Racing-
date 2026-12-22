using UnityEngine;

/// <summary>
/// Put this trigger at the start/finish line. Assign the RaceManager.
/// For a robust full circuit, add ordered checkpoints to prevent shortcut laps.
/// </summary>
[RequireComponent(typeof(Collider))]
public class LapFinishTrigger : MonoBehaviour
{
    public RaceManager raceManager;
    public string playerTag = "Player";

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (raceManager != null && other.CompareTag(playerTag))
            raceManager.CompleteLap();
    }
}
