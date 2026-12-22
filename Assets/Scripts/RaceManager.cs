using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Minimal lap and race timer manager. Place ordered checkpoint triggers on the track.
/// The player car must pass checkpoint indices in sequence.
/// </summary>
public class RaceManager : MonoBehaviour
{
    public int totalLaps = 3;
    public Text lapLabel;
    public Text timerLabel;
    public Text statusLabel;

    public int CurrentLap { get; private set; } = 1;
    public float RaceTime { get; private set; }
    public bool RaceFinished { get; private set; }

    private void Update()
    {
        if (!RaceFinished) RaceTime += Time.deltaTime;
        if (timerLabel != null) timerLabel.text = FormatTime(RaceTime);
        if (lapLabel != null) lapLabel.text = $"LAP {CurrentLap}/{totalLaps}";
    }

    public void CompleteLap()
    {
        if (RaceFinished) return;

        if (CurrentLap >= totalLaps)
        {
            RaceFinished = true;
            if (statusLabel != null) statusLabel.text = "FINISH!";
        }
        else
        {
            CurrentLap++;
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        float seconds = time - minutes * 60f;
        return $"{minutes:00}:{seconds:00.000}";
    }
}
