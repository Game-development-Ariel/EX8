using System;
using UnityEngine;

/// <summary>Something a guard is sent to do in one place: look into the cell, block the way to it, stand and listen.</summary>
public class GuardErrand
{
    public Vector2Int Tile;

    /// <summary>What he looks at when he is there.</summary>
    public Vector3 LooksAt;

    public float Seconds;
    public bool Runs;

    /// <summary>What happens when his time there is over. Can be null.</summary>
    public Action Done;
}
