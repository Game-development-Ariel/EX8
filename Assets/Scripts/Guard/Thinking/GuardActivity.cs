using System;
using UnityEngine;

/// <summary>What a guard's body does while he is busy with an activity.</summary>
public enum GuardPose
{
    // He stands and looks ahead.
    Stand,
    // He stands and shines his light from side to side.
    Search,
    // He stands and turns his head slowly, to hear.
    Listen,
    // He sits and sees less far.
    Sit,
    // He sits with his eyes shut and his light off.
    Sleep,
}

/// <summary>One thing a guard can do on the map: drink tea, shine his light between the pillars, listen by the cell.</summary>
[Serializable]
public class GuardActivity
{
    [Tooltip("The name. The characters choose activities by it")]
    public string name = "";

    [Tooltip("The tile he does it on, as (column, row) on the map")]
    public Vector2Int tile;

    [Tooltip("The way he faces, in degrees: 0 is north, 90 is east")]
    public float facing;

    [Tooltip("The shortest and the longest time he stays, in seconds")]
    public Vector2 seconds = new Vector2(3f, 6f);

    public GuardPose pose;

    /// <summary>True for an activity of a calm guard. A worried guard doesn't sit down: he goes to look.</summary>
    public bool IsRest => pose == GuardPose.Sit || pose == GuardPose.Sleep;
}
