using System;
using UnityEngine;

/// <summary>
/// The exact place of one small thing of a level, more exact than a letter on the map: where the thing itself is, and where he stands
/// to use it. Places are in tiles, and can be between two tiles: x is the column, y is the row.
/// </summary>
[Serializable]
public class ThingPlace
{
    [Tooltip("The letter of the thing on the map. A thing with no line here is in the middle of its tile")]
    public string letter = "";

    [Tooltip("Where he uses it, in tiles. The marker of a task is there too")]
    public Vector2 standAt;

    [Tooltip("Where the thing is, in tiles")]
    public Vector2 place;

    [Tooltip("How high the thing is, in meters")]
    public float height;
}
