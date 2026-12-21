using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One level of the game: its map, its name in the menu, the line shown when the hero opens his eyes,
/// and how its security cameras behave. Easy, medium and hard are three assets of this kind, built from the
/// stages of the design (stage 2 "day 23", stage 3 "day 140", stage 4 "the night").
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Level Settings")]
public class LevelSettings : ScriptableObject
{
    [Tooltip("The words on the level's button in the main menu")]
    public string menuLabel = "Level";

    [Tooltip("The scene of the level. The builder saves it under this name, and the menu loads it by this name")]
    public string sceneName = "Level";

    [Tooltip("The line shown when the hero opens his eyes, like the caption of the stage in the design")]
    public string caption = "";

    public LevelLayout layout;

    [Tooltip("The things and the lamps of the rooms, each in its place. Without it the rooms are dressed by the list of the areas (LevelDressing)")]
    public SceneryPlan scenery;

    [Header("Security cameras")]
    [Tooltip("The width of a camera's cone, in degrees. The design: 45 easy, 60 medium, 75 hard. After the playtest bots: 45, 45, 60")]
    [Range(1f, 179f)] public float cameraConeAngle = 60f;

    [Tooltip("How far a camera turns from one side to the other, in degrees")]
    [Range(0f, 180f)] public float cameraSweepAngle = 90f;

    [Tooltip("Seconds for one full sweep, there and back")]
    [Min(0.1f)] public float cameraSweepSeconds = 10f;

    [Tooltip("How far a camera sees, in meters")]
    [Min(0.1f)] public float cameraRange = 9f;

    [Tooltip("How far a camera is turned from the straight look off its wall, in degrees. In a corner it looks into the room this way")]
    [Range(-90f, 90f)] public float cameraTurn;

    [Header("The story of the level")]
    [Tooltip("The hero's first thought when he can move. It says what the day asks of him")]
    [TextArea] public string openingThought = "";

    [Tooltip("His thought when the level is won: the line he writes in the journal")]
    [TextArea] public string endThought = "";

    [Tooltip("The scene that comes after this level. The last level goes on to the ending by itself, without a key")]
    public string nextScene = "";

    [Tooltip("True for the last level: it ends at the way out and not on the mattress, and the ending starts by itself")]
    public bool isLastLevel;

    [Tooltip("True when the day ends where the last task is done, and not back on the mattress")]
    public bool endsAtTheLastTask;

    [Tooltip("True to mark the next task on the screen, and the mattress while he carries something")]
    public bool showsTaskMarker;

    [Header("Tasks")]
    [Tooltip("The task of day 23: find the tally marks of those who were here before")]
    public bool findTheMarks;

    [Tooltip("The task of bringing food and water from the storeroom")]
    public bool bringFood = true;

    [Tooltip("True when the food only gives hope and the level can be won without it")]
    public bool foodIsOptional;

    [Tooltip("The task of day 140: bring the cables and the bulb, and build the lamp")]
    public bool buildTheLamp;

    [Tooltip("The breaking point of day 140: the guards' words when he takes the bulb")]
    public bool hasBreakingPoint;

    [Tooltip("The last night: he can write \"hostage\" on a white sandbag. Not a must")]
    public bool canWriteOnSandbag;

    [Header("Hope")]
    [Tooltip("The hope when the level starts. The design: 50 on day 23, 40 on day 140, 50 on the last night")]
    public int hopeAtStart = 50;

    [Tooltip("The hope never goes above this in the level. The design: 90, 75, 60")]
    public int hopeCeiling = 90;

    [Tooltip("How much hope a minute costs")]
    [Min(0f)] public float hopeLostPerMinute = 3f;

    [Tooltip("How much hope a catch costs. The design: 5, 10, 20")]
    public int hopeLostWhenCaught = 10;

    [Tooltip("With this catch the day is lost and starts again. 0 means a catch never ends the day by itself")]
    [Min(0)] public int catchesThatLoseTheDay;

    [Header("Small things")]
    [Tooltip("The exact places of the things he takes, one line for every thing")]
    public List<ThingPlace> thingPlaces = new List<ThingPlace>();

    [Header("Hunger")]
    [Tooltip("The food in him when he wakes up, from 0 to 100. The design: 30 on day 23. 0 means the level has no hunger")]
    [Range(0f, 100f)] public float foodAtStart;

    [Tooltip("How much of the food a minute takes")]
    [Min(0f)] public float foodLostPerMinute = 5f;

    [Header("Guards")]
    [Tooltip("The guards who think for themselves. Empty for a level whose guards walk the fixed routes of its map")]
    public GuardPlan guardPlan;

    [Tooltip("Closer than this, in meters, a guard feels the hero in front of him or beside him, also outside his light. 0 turns it off")]
    [Min(0f)] public float guardsFeelWithinMeters;

    [Header("Memories")]
    [Tooltip("The memories of the level, in the order of their places on the map, row by row from the top")]
    [TextArea] public string[] memories = new string[0];

    [Header("Prayer")]
    [Tooltip("Seconds the key is held for a prayer. The design: 4, 5, 6")]
    [Min(0.1f)] public float prayerSeconds = 4f;

    [Tooltip("True when he can pray in the hiding places too. False: only on his mattress, as in the design of the last night")]
    public bool praysInHidingPlaces;

    [Tooltip("Seconds between one prayer and the next. The design: 60, 90, 120")]
    [Min(0f)] public float secondsBetweenPrayers = 60f;

    [Tooltip("The verse he sees at the tally marks. After it a prayer gives everything again. Empty for none")]
    public Verse verseAtTheMarks = new Verse();

    [Tooltip("True when the marks cover all the walls of their dead end, with the old blood of whoever scratched them")]
    public bool bloodAtTheMarks;

    [Header("Digging and the lamp")]
    [Tooltip("Seconds to dig one meter with light. 6 in the design")]
    [Min(0.1f)] public float digSecondsPerMeter = 6f;

    [Tooltip("True when the hero already has his lamp when the level starts (the last night)")]
    public bool startsWithLamp;

    [Tooltip("Seconds the lamp can be lit in the level. 0 means it never runs out. 60 on day 140 and 80 on the last night")]
    [Min(0f)] public float lampBatterySeconds;

    [Header("Bombings")]
    [Tooltip("Seconds between bombings. 0 means there are none. About 90 in the design")]
    [Min(0f)] public float secondsBetweenBombings;

    [Tooltip("Seconds the power stays out after a bombing. 5 in the design")]
    [Min(0f)] public float secondsWithoutPower = 5f;

    [Header("The cell check")]
    [Tooltip("The number of the guard who checks the cell, counted from 1. 0 means nobody does")]
    [Min(0)] public int guardWhoChecksTheCell;

    [Tooltip("The number of the stop on his route that is the cell door, counted from 1")]
    [Min(1)] public int cellDoorStop = 3;

    /// <summary>The exact places of the things with this letter on the map. Empty when their tiles are enough.</summary>
    public List<ThingPlace> PlacesOf(char letter)
    {
        return thingPlaces.FindAll(thing => thing.letter == letter.ToString());
    }

    /// <summary>The tiles where he can pray: his mattress, and the hiding places if the level allows it.</summary>
    public List<Vector2Int> PrayerTiles()
    {
        List<Vector2Int> tiles = layout.FindAll(LevelLayout.Mattress);
        if (praysInHidingPlaces)
        {
            tiles.AddRange(layout.FindAll(LevelLayout.Hiding));
        }
        return tiles;
    }
}
