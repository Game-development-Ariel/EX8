using System;
using UnityEngine;

/// <summary>The height of the ceiling over one kind of floor: a big hall is high, and the shaft is so low that the hero crawls.</summary>
[Serializable]
public class RoomHeight
{
    [Tooltip("The letters of the floor on the map, like h for the hall")]
    public string symbol = "";

    [Tooltip("The height of the ceiling, in meters")]
    [Min(0.1f)] public float height = 2.5f;
}
