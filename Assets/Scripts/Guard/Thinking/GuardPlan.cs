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

    [Header("What a guard is sent to do")]
    [Tooltip("Somebody saw the hero outside: he runs to search the cell")]
    public GuardErrand searchTheCell = new GuardErrand();
    [Tooltip("He is not sure what he saw: he goes to see who is in the cell")]
    public GuardErrand lookIntoTheCell = new GuardErrand();
    [Tooltip("Another guard runs after the hero: he runs to stand on the way home")]
    public GuardErrand blockTheWay = new GuardErrand();
    [Tooltip("He heard the stones move: he runs into the cell")]
    public GuardErrand lookForTheNoise = new GuardErrand();
    [Tooltip("He found nothing there: he stays outside the cell and listens")]
    public GuardErrand listenByTheCell = new GuardErrand();
    [Tooltip("The same, when he heard a noise from there before")]
    public GuardErrand listenLonger = new GuardErrand();

    [Header("Speeds, in meters per second")]
    [Tooltip("Running after the hero. Faster than the hero (2.6), so once he is seen only cunning helps")]
    public float runSpeed = 3.5f;
    [Tooltip("Walking to a place where he thinks he saw or heard something")]
    public float searchSpeed = 2.1f;
    [Tooltip("Walking to do something he was sent to do")]
    public float errandSpeed = 1.9f;
    [Tooltip("Running to do something he was sent to do")]
    public float errandRunSpeed = 2.8f;

    [Header("Turning: the part of the turn he does in a second")]
    [Tooltip("At the place of an activity")]
    public float calmTurnRate = 3f;
    [Tooltip("When something is wrong, on an errand, and to a guard he talks to")]
    public float quickTurnRate = 4f;

    [Header("Seeing and hearing")]
    [Tooltip("How far a guard sees, in meters, before his character and his mood change it")]
    public float sightMeters = 8f;
    [Tooltip("The part of it that a calm guard sees")]
    public float sightWhenCalm = 0.9f;
    [Tooltip("How much of it the biggest worry adds")]
    public float sightFromWorry = 0.25f;
    [Tooltip("The part of it that a guard who sits sees")]
    public float sightWhenSeated = 0.6f;
    [Tooltip("A lamp in the hero's hand is seen from this many times farther")]
    public float lampIsSeenFrom = 1.4f;
    [Tooltip("He sees into a hiding place only from this close, in meters, when he looks right into it")]
    public float seesIntoHidingWithin = 4.5f;
    [Tooltip("Closer than this, in meters, he is sure fast")]
    public float surelySeesWithin = 3f;
    [Tooltip("Seconds until he is sure, when the hero is close")]
    public float secondsToBeSureNear = 0.385f;
    [Tooltip("Seconds until he is sure, when the hero is farther")]
    public float secondsToBeSureFar = 0.91f;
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
    [Tooltip("The stop, in seconds, before he runs to look")]
    public float stopBeforeRun = 0.5f;
    [Tooltip("How many places he searches")]
    public int placesToSearch = 3;
    [Tooltip("How far around, in tiles, the next place he searches is")]
    public int searchTiles = 4;
    [Tooltip("The shortest and the longest time, in seconds, that he searches one place")]
    public Vector2 searchSeconds = new Vector2(2f, 4f);

    [Header("Worry, from 0 (calm) to 1")]
    [Tooltip("How much worry it adds to see somebody for a moment")]
    [Range(0f, 1f)] public float worryFromShadow = 0.25f;
    [Tooltip("How much worry steps behind him add")]
    [Range(0f, 1f)] public float worryFromSteps = 0.3f;
    [Tooltip("How much worry a noise adds")]
    [Range(0f, 1f)] public float worryFromNoise = 0.35f;
    [Tooltip("The worry of the other guards when one of them sees the hero")]
    [Range(0f, 1f)] public float worryOfTheOthers = 0.6f;
    [Tooltip("With more worry than this he runs to a noise")]
    [Range(0f, 1f)] public float worryThatMakesHimRun = 0.5f;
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

    [Tooltip("How different one walk is from the next, as parts of his speed")]
    public Vector2 pace = new Vector2(0.8f, 1.15f);
    [Tooltip("The same, for a guard who does his habit")]
    public Vector2 habitPace = new Vector2(0.9f, 1.05f);

    [Header("On the way. Times are in seconds, and chances are from 0 to 1")]
    [Tooltip("The shortest and the longest time until the first thing that stops him")]
    public Vector2 secondsToFirstStop = new Vector2(4f, 9f);
    [Tooltip("The shortest and the longest time between two of them")]
    public Vector2 secondsBetweenStops = new Vector2(5f, 13f);
    [Tooltip("The chance that he stops to listen")]
    [Range(0f, 1f)] public float listensOften = 0.4f;
    public Vector2 listenSeconds = new Vector2(1f, 2.4f);
    [Tooltip("The chance that he looks back over his shoulder. A guard with a habit never does")]
    [Range(0f, 1f)] public float looksBackOften = 0.3f;
    public Vector2 lookBackSeconds = new Vector2(1.2f, 2f);
    [Tooltip("How far he turns to look back, in degrees")]
    public Vector2 lookBackTurn = new Vector2(126f, 180f);
    [Tooltip("The chance that he changes his mind and goes somewhere else. A guard with a habit never does")]
    [Range(0f, 1f)] public float changesMindOften = 0.15f;
    public float changeMindSeconds = 1f;
    [Tooltip("Otherwise he only walks faster or slower from here. These are parts of his speed")]
    public Vector2 newPace = new Vector2(0.65f, 1.3f);

    [Header("Talking with another guard, in seconds and meters")]
    public Vector2 secondsToFirstTalk = new Vector2(15f, 30f);
    public Vector2 secondsBetweenTalks = new Vector2(40f, 80f);
    public Vector2 talkSeconds = new Vector2(4f, 9f);
    [Tooltip("They talk when they are closer than this")]
    public float talkDistance = 3f;
    [Tooltip("A guard who would want to talk within this time agrees now")]
    public float talksIfReadyWithin = 10f;

    [Header("Sitting down and getting up")]
    [Tooltip("How fast he sits down and gets up: the part of the way that is left which he does in a second")]
    public float sitDownRate = 3f;
    [Tooltip("Seconds until he goes when he is sent")]
    public float getUpSeconds = 0.8f;
    [Tooltip("The seconds it adds when he sits")]
    public float getUpFromSeatSeconds = 1.2f;
    [Tooltip("The seconds it adds when he sits and goes to look for what was wrong")]
    public float getUpToSearchSeconds = 1f;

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
        foreach (GuardErrand errand in new[] { searchTheCell, lookIntoTheCell, blockTheWay, lookForTheNoise, listenByTheCell, listenLonger })
        {
            if (!layout.IsForGuards(errand.tile))
            {
                problems.Add($"A guard is sent to {errand.tile}, where no guard can stand.");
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
