using System;
using UnityEngine;

/// <summary>Something a guard can be sent to do in one place: search the cell, block the way to it, repair the power. It is data of a GuardPlan.</summary>
[Serializable]
public class GuardErrand
{
    [Tooltip("The tile he does it on, as (column, row) on the map")]
    public Vector2Int tile;

    [Tooltip("The way he faces there, in degrees: 0 is north, 90 is east")]
    public float facing;

    [Tooltip("How long he is busy there, in seconds")]
    [Min(0f)] public float seconds = 3f;

    [Tooltip("True when he runs there")]
    public bool runs;

    [Tooltip("True when the hero is the reason. It comes before any other errand, and a catch ends it. "
        + "Any other errand, like repairing the power, waits and is done later")]
    public bool isAboutHero = true;
}
