using System;
using UnityEngine;

/// <summary>
/// The rhythm of the digging. While the hero holds the action key on the earth, the spade hits again and again. This script says
/// when it hits (StrokeLanded), and moves the face of the earth back with every hit. The rhythm is counted from the game's time,
/// so the spade in his hands (SpadeStroke) hits at the same moment.
/// </summary>
public class DigStrokes : MonoBehaviour
{
    [SerializeField] private DigSite digSite;

    private float lastPart;

    /// <summary>Raised at the moment a stroke hits the earth.</summary>
    public event Action StrokeLanded;

    private void Update()
    {
        float part = SpadeStroke.PartAt(Time.time);
        if (digSite.IsDigging && SpadeStroke.Landed(lastPart, part))
        {
            EarthBlock block = digSite.CurrentBlock;
            block.ShowDug(block.Dig.Progress);
            StrokeLanded?.Invoke();
        }
        lastPart = part;
    }
}
