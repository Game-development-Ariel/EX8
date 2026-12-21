using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One thing the hero takes on a later day.</summary>
[Serializable]
public class PlacedThing
{
    public ItemKind kind;

    [Tooltip("The words of its task in the journal")]
    public string title = "";

    [Tooltip("Why he needs it, under the task")]
    [TextArea] public string why = "";

    [Tooltip("The words next to the action key")]
    public string prompt = "take it";

    [Tooltip("What he thinks when he has it")]
    [TextArea] public string thought = "";

    [Tooltip("Seconds the action key is held. 0 is one press")]
    [Min(0f)] public float holdSeconds;

    [Tooltip("True for a cable with current in it: it can be taken only while the power is out")]
    public bool hasCurrent;

    [Tooltip("True when a guard who sees that it is gone goes to look for it in the cell")]
    public bool isMissed;

    [Tooltip("Where it can be. With more than one place, every day it is in another one of them")]
    public List<ThingPlace> places = new List<ThingPlace>();
}

/// <summary>
/// What the days after day 23 have that day 23 doesn't: things to take in exact places, the switch of the electricity,
/// guards who check the cell, and the tunnel he digs. The numbers are the ones of the map simulation (ex8/map-simulation/story.js).
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Later Day Plan")]
public class LaterDayPlan : ScriptableObject
{
    [Header("Things to take")]
    [Tooltip("The parts of the lamp. Empty on a day he already has it")]
    public List<PlacedThing> lampParts = new List<PlacedThing>();

    [Tooltip("Bread and water. Nobody has to find them, and a hungry man loses hope faster")]
    public List<PlacedThing> food = new List<PlacedThing>();

    [Header("The electricity")]
    [Tooltip("True when he has to pull the switch of the electric room down")]
    public bool hasLever;

    [Tooltip("Where a guard stands to repair the electricity, as (column, row)")]
    public Vector2Int panelTile;

    [Header("The checks of the cell")]
    [Tooltip("True when the guards check the cell from the start of the day. False when they start only after something was wrong")]
    public bool checksFromTheStart;

    [Tooltip("Seconds until the first check")]
    [Min(0f)] public float secondsToFirstCheck = 75f;

    [Tooltip("Seconds between one check and the next")]
    [Min(1f)] public float secondsBetweenChecks = 75f;

    [Tooltip("This many seconds before a check the keys are heard. 0 when the time to the next check is always on the screen")]
    [Min(0f)] public float keysBeforeCheck;

    [Header("Digging")]
    [Tooltip("The words of the digging task")]
    public string digTitle = "";
    [TextArea] public string digWhy = "";

    [Tooltip("Seconds to break the root at the end of the way")]
    [Min(0f)] public float rootSeconds = 5f;

    [Tooltip("True when the day ends back in the cell, with the shaft hidden")]
    public bool endsAtHome;

    [Header("What those before him left")]
    [Tooltip("The page at the dead end")]
    [TextArea] public string page = "";
    public Vector2 pagePlace;

    [Tooltip("Where the white sandbag stands, in tiles (column, row). Used only on a night he can write on it")]
    public Vector2 whiteSandbagPlace;
}
