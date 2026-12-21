using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>How much a guard likes one activity. 1 is like any other, 0 is never.</summary>
[Serializable]
public class GuardLiking
{
    public string activity = "";
    [Min(0f)] public float liking = 1f;
}

/// <summary>One guard of a level: where he starts, how he walks, and what he likes to do. Two characters never walk alike.</summary>
[Serializable]
public class GuardCharacter
{
    [Tooltip("The name of the guard in the scene, and in the words the player reads")]
    public string name = "Guard";

    [Tooltip("The tile he starts on, as (column, row) on the map")]
    public Vector2Int startTile;

    [Tooltip("Walking speed, in meters per second")]
    [Min(0.1f)] public float speed = 1.3f;

    [Tooltip("How far he sees, as a part of what the plan says. 1 is all of it")]
    [Min(0f)] public float sight = 1f;

    [Tooltip("The color of the mark over his head, so the player tells the guards apart")]
    public Color markColor = Color.white;

    [Tooltip("How often he stops on the way to listen or to look back. 1 is normal, 2 is twice as often")]
    [Min(0f)] public float stopsOften = 1f;

    [Tooltip("What he likes more or less than usual. What is not listed counts as 1")]
    public List<GuardLiking> likings = new List<GuardLiking>();

    [Tooltip("The activities he always does in this order, so the player can learn him. Empty for a guard who chooses")]
    public List<string> habit = new List<string>();

    public float LikingOf(string activity)
    {
        GuardLiking found = likings.Find(liking => liking.activity == activity);
        return found != null ? found.liking : 1f;
    }
}
