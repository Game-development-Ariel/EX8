using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The guards of a level who think for themselves: what there is to do on the map, who they are, and how they behave.
/// It takes the place of the fixed routes in the map. All the numbers of their behavior are here, so they can be tuned
/// in the Inspector and every level can have its own.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Guard Plan")]
public class GuardPlan : ScriptableObject
{
    public List<GuardActivity> activities = new List<GuardActivity>();
    public List<GuardCharacter> characters = new List<GuardCharacter>();

    [Header("Speeds, in meters per second")]
    [Tooltip("Running after the hero. Faster than the hero (2.6), so once he is seen only cunning helps")]
    public float runSpeed = 3.5f;
    [Tooltip("Walking to a place where he thinks he saw or heard something")]
    public float searchSpeed = 2.1f;
    [Tooltip("Walking to do something he was sent to do")]
    public float errandSpeed = 1.9f;

    [Header("Seeing and hearing")]
    [Tooltip("How far he sees, as a part of his flashlight's reach")]
    [Range(0f, 1f)] public float sightPartOfRange = 0.47f;
    [Tooltip("Seconds until he is sure, when the hero is next to him")]
    public float secondsToBeSureNear = 0.38f;
    [Tooltip("Seconds until he is sure, at the far end of his sight")]
    public float secondsToBeSureFar = 0.9f;
    [Tooltip("Seconds until he forgets what he thought he saw")]
    public float secondsToForget = 4f;
    [Tooltip("When he is this sure (0 to 1) he comes to look")]
    [Range(0f, 1f)] public float comesToLookAt = 0.35f;
    [Tooltip("He hears the hero walk this close to him, in meters")]
    public float hearsStepsWithin = 2.6f;

    [Header("Running after the hero")]
    [Tooltip("The first moment, in seconds, when he sees the hero and has not started to run")]
    public float surprisedSeconds = 0.35f;
    [Tooltip("Closer than this, in meters, he has him")]
    public float catchDistance = 1f;
    [Tooltip("Seconds without seeing him until he goes to look for him in the cell")]
    public float secondsToLoseHim = 2.5f;
    [Tooltip("For this long, in seconds, a hiding place doesn't help: he saw the hero go in")]
    public float sawHimHideSeconds = 1f;
    [Tooltip("Seconds between two times that he thinks again about the way to the hero")]
    public float secondsBetweenThoughts = 0.35f;

    [Header("Looking for what was wrong")]
    [Tooltip("The shortest and the longest stop, in seconds, before he comes to look. It is the sign to hide")]
    public Vector2 stopBeforeSearch = new Vector2(0.8f, 1.4f);
    [Tooltip("How many places he searches")]
    public int placesToSearch = 3;
    [Tooltip("How far around, in tiles, the next place he searches is")]
    public int searchTiles = 4;
    [Tooltip("The shortest and the longest time, in seconds, that he searches one place")]
    public Vector2 searchSeconds = new Vector2(2f, 4f);

    [Header("Worry, from 0 (calm) to 1")]
    [Tooltip("How much worry something wrong adds")]
    [Range(0f, 1f)] public float worryFromSign = 0.35f;
    [Tooltip("The worry of every guard after a catch")]
    [Range(0f, 1f)] public float worryAfterCatch = 0.4f;
    [Tooltip("Seconds until the biggest worry is gone")]
    public float secondsToCalmDown = 70f;
    [Tooltip("With more worry than this he leaves his habit")]
    [Range(0f, 1f)] public float worryThatBreaksHabit = 0.3f;
    [Tooltip("How much faster he walks at the biggest worry, as a part of his speed")]
    public float worryHurries = 0.25f;

    [Header("Choosing what to do")]
    [Tooltip("Seconds until he wants to do the same thing again as much as before")]
    public float secondsToMissActivity = 90f;
    [Tooltip("A place this far away, in meters, is worth half")]
    public float farDistance = 30f;
    [Tooltip("The part of his choice that is luck, from the unluckiest to the luckiest")]
    public Vector2 luck = new Vector2(0.3f, 1f);
    [Tooltip("How different the way can be from the shortest one. 0 is always the shortest")]
    public float wayVariety = 3f;

    [Header("On the way")]
    [Tooltip("The shortest and the longest time between two stops on the way, in seconds")]
    public Vector2 secondsBetweenStops = new Vector2(5f, 13f);
    [Tooltip("The shortest and the longest stop to listen, in seconds")]
    public Vector2 listenSeconds = new Vector2(1f, 2.4f);
    [Tooltip("How often a stop is a look back over his shoulder, from 0 to 1. A guard with a habit never looks back")]
    [Range(0f, 1f)] public float looksBackOften = 0.4f;
    [Tooltip("How different one walk is from the next, as parts of his speed")]
    public Vector2 pace = new Vector2(0.8f, 1.15f);

    /// <summary>The activity with this name, or null.</summary>
    public GuardActivity Activity(string activityName)
    {
        return activities.Find(activity => activity.name == activityName);
    }

    /// <summary>
    /// The problems with the plan on this map, as sentences: a tile where no guard can stand, or a name that no activity has.
    /// An empty list means the plan fits the map.
    /// </summary>
    public List<string> Problems(LevelLayout layout)
    {
        var problems = new List<string>();
        foreach (GuardActivity activity in activities)
        {
            if (!layout.IsForGuards(activity.tile))
            {
                problems.Add($"The activity {activity.name} is on {activity.tile}, where no guard can stand.");
            }
        }
        foreach (GuardCharacter character in characters)
        {
            if (!layout.IsForGuards(character.startTile))
            {
                problems.Add($"{character.name} starts on {character.startTile}, where no guard can stand.");
            }
            foreach (string step in character.habit)
            {
                AddIfUnknown(problems, character, step);
            }
            foreach (GuardLiking liking in character.likings)
            {
                AddIfUnknown(problems, character, liking.activity);
            }
        }
        return problems;
    }

    private void AddIfUnknown(List<string> problems, GuardCharacter character, string activityName)
    {
        if (Activity(activityName) == null)
        {
            problems.Add($"{character.name} knows the activity {activityName}, and the plan has no such activity.");
        }
    }
}
