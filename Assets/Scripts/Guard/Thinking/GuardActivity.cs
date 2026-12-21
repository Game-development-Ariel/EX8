using System;
using UnityEngine;

/// <summary>What a guard's body does while he is busy with an activity.</summary>
public enum GuardPose
{
    // He stands and looks ahead.
    Stand,
    // He stands and shines his light from side to side.
    Search,
    // He stands, tilts his head and turns it slowly, to hear.
    Listen,
    // He sits on a seat with his light off, and sees less far.
    Sit,
    // He lies asleep. He sees and hears nothing.
    Sleep,
    // He stands and smokes.
    Smoke,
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

    [Tooltip("Where his body sits or lies, as (column, row) on the map with parts of a tile: the chair or the mattress itself. Only for Sit and Sleep")]
    public Vector2 seat;

    /// <summary>True when his body is on a seat, and not standing on the tile.</summary>
    public bool HasSeat => pose == GuardPose.Sit || pose == GuardPose.Sleep;

    /// <summary>True for an activity of a calm guard. A worried guard doesn't sit down: he goes to look.</summary>
    public bool IsRest => HasSeat || pose == GuardPose.Smoke;
}
