using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Plays day 23 of the new map like a person: it follows the marker of the next task, walks there with the keyboard and the mouse,
/// and holds the action key. It knows nothing about the guards, so a test decides what they do.
/// </summary>
public class DayWalker
{
    // Closer than this to the middle of a tile, in meters, the next tile of the way begins.
    private const float ReachedTile = 0.3f;

    // The walker stops for a thing at this part of its reach, so it is surely in reach.
    private const float SafePartOfReach = 0.8f;

    // The most game seconds for one walk and for using one thing.
    private const float WalkLimitSeconds = 90f;
    private const float UseLimitSeconds = 30f;

    private readonly FakeInput input;
    private readonly BotBody body;
    private readonly LevelLayout layout;
    private readonly GuardTeam team;

    public Transform Hero { get; }
    public HiddenWay Way { get; }
    public HomeCell Cell { get; }
    public LevelTasks Tasks { get; }

    /// <summary>What went wrong, or empty.</summary>
    public string Problem { get; private set; } = "";

    public DayWalker(FakeInput input, LevelLayout layout)
    {
        this.input = input;
        this.layout = layout;
        Hero = Object.FindAnyObjectByType<FirstPersonMovement>().transform;
        body = new BotBody(input, Hero);
        team = Object.FindAnyObjectByType<GuardTeam>();
        Way = Object.FindAnyObjectByType<HiddenWay>();
        Cell = Object.FindAnyObjectByType<HomeCell>();
        Tasks = Object.FindAnyObjectByType<LevelTasks>();
    }

    /// <summary>Opens the door and does the tasks in their order, until the last one or until something can't be done.</summary>
    public IEnumerator PlayTheDay()
    {
        yield return Use(Object.FindAnyObjectByType<Door>().GetComponent<Interactable>());
        while (Tasks.NextTask != null && Problem == "")
        {
            LevelTask task = Tasks.NextTask;
            yield return Use(task.Place.GetComponent<Interactable>());
            // A task counts itself done in the frame after the thing was used.
            yield return null;
        }
    }

    /// <summary>Walks to a thing and holds the action key until it is used.</summary>
    public IEnumerator Use(Interactable thing)
    {
        yield return WalkTo(thing.transform.position, thing.Reach * SafePartOfReach);
        bool isUsed = false;
        void Remember() => isUsed = true;
        thing.Used += Remember;
        body.LetGoOfUse();
        float limit = Time.time + UseLimitSeconds;
        while (!isUsed && Problem == "")
        {
            body.UseToward(thing.transform.position);
            body.Send();
            yield return null;
            if (Time.time > limit)
            {
                Problem = $"{thing.name} can't be used from {Hero.position}. It says: {thing.Prompt}";
            }
        }
        thing.Used -= Remember;
        yield return Rest();
    }

    /// <summary>Walks along the map until the place is this close, in meters along the floor.</summary>
    public IEnumerator WalkTo(Vector3 place, float closeEnough)
    {
        List<Vector2Int> path = PathTo(layout.TileAt(place));
        float limit = Time.time + WalkLimitSeconds;
        while (Problem == "" && Away(place) > closeEnough)
        {
            while (path.Count > 1 && Away(layout.TileCenter(path[0])) < ReachedTile)
            {
                path.RemoveAt(0);
            }
            body.WalkToward(path.Count > 1 ? layout.TileCenter(path[0]) : place);
            body.Send();
            yield return null;
            if (Time.time > limit)
            {
                Problem = $"Stuck at {Hero.position}, tile {layout.TileAt(Hero.position)}, on the way to {layout.TileAt(place)}.";
            }
        }
        yield return Rest();
    }

    /// <summary>Holds one key for this long, in game seconds.</summary>
    public IEnumerator Hold(Key key, float seconds)
    {
        input.Hold(key);
        yield return new WaitForSeconds(seconds);
        input.Hold();
        yield return null;
        yield return null;
    }

    private IEnumerator Rest()
    {
        body.Stand();
        body.Send();
        yield return null;
        yield return null;
    }

    private float Away(Vector3 place)
    {
        Vector3 away = place - Hero.position;
        away.y = 0f;
        return away.magnitude;
    }

    private List<Vector2Int> PathTo(Vector2Int goal)
    {
        // The tile he stands on counts too: he can be in the hole of the wall, with the blanket behind him.
        Vector2Int at = layout.TileAt(Hero.position);
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(goal, tile => tile == goal || tile == at || CanPass(tile));
        var path = new List<Vector2Int>();
        if (!steps.ContainsKey(at))
        {
            Problem = $"There is no way from {at} to {goal}.";
            return path;
        }
        while (at != goal)
        {
            foreach (Vector2Int side in LevelLayout.FourSides)
            {
                if (steps.TryGetValue(at + side, out int next) && next == steps[at] - 1)
                {
                    at += side;
                    break;
                }
            }
            path.Add(at);
        }
        return path;
    }

    private bool CanPass(Vector2Int tile)
    {
        char symbol = layout.SymbolAt(tile);
        if (symbol == LevelLayout.Stones)
        {
            return Way.IsOpen;
        }
        // The furniture is known to the guards' map. Where only he crawls there is none.
        return symbol == LevelLayout.ShaftFloor || symbol == LevelLayout.CollapsedFloor || team.Map.CanWalk(tile);
    }
}
