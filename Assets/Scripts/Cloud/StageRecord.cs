using System;
using UnityEngine.Scripting;

/// <summary>
/// What one player did in one stage, over all the times he played it. It is part of PlayerSave.
/// The names of the fields are the names that are seen in the Unity Cloud dashboard.
/// </summary>
[Serializable]
[Preserve]
public class StageRecord
{
    // Preserve: the cloud package finds the fields by their names, so the build must not remove or rename them.
    [Preserve] public string stage = "";
    [Preserve] public int tries;
    [Preserve] public int catches;
    [Preserve] public int daysLost;
    [Preserve] public int wins;
    [Preserve] public float secondsPlayed;

    /// <summary>The seconds of the fastest try that was won. 0 until the first win.</summary>
    [Preserve] public float fastestWinSeconds;

    /// <summary>Writes down a win, and keeps its time if it is the fastest so far.</summary>
    public void AddWin(float seconds)
    {
        if (wins == 0 || seconds < fastestWinSeconds)
        {
            fastestWinSeconds = seconds;
        }
        wins++;
    }
}
