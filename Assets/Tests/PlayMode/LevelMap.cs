using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The map of the level as a bot remembers it: which tiles can be walked through right now, and the way from tile to tile.
/// It starts from the level's text map. A closed door, earth that is not dug yet and a wall of sandbags are closed,
/// and each is opened when the bot sees the thing on it being used.
/// </summary>
public class LevelMap
{
    // A thing can be used from a tile next to it when the tile's middle is closer than this part of the thing's reach.
    private const float SafePartOfReach = 0.85f;

    private readonly LevelLayout layout;
    private readonly HashSet<Vector2Int> closed = new HashSet<Vector2Int>();
    private readonly HashSet<Interactable> watched = new HashSet<Interactable>();

    public LevelMap(LevelLayout layout)
    {
        this.layout = layout;
        closed.UnionWith(layout.FindAll(LevelLayout.Door));
        closed.UnionWith(layout.FindAll(LevelLayout.Earth));
        closed.UnionWith(layout.FindAll(LevelLayout.Root));
        foreach (Vector2Int bags in layout.FindAll(LevelLayout.Sandbags))
        {
            // Sandbags next to a dug tunnel were already pulled aside.
            if (!IsNextTo(bags, LevelLayout.Dug))
            {
                closed.Add(bags);
            }
        }
    }

    public LevelLayout Layout => layout;

    /// <summary>The tile that a place in the world is on.</summary>
    public Vector2Int TileOf(Vector3 position)
    {
        // The opposite of LevelLayout.TileCenter: columns go along X, and rows go down while Z goes up.
        return new Vector2Int(Mathf.RoundToInt(position.x / layout.tileSize), Mathf.RoundToInt(-position.z / layout.tileSize));
    }

    public Vector3 Center(Vector2Int tile)
    {
        return layout.TileCenter(tile);
    }

    /// <summary>True when a person can walk through the tile right now.</summary>
    public bool CanPass(Vector2Int tile)
    {
        return !layout.IsWall(tile) && !closed.Contains(tile);
    }

    /// <summary>True for a tile that is slow to cross (rubble).</summary>
    public bool IsSlow(Vector2Int tile)
    {
        return layout.SymbolAt(tile) == LevelLayout.Rubble;
    }

    /// <summary>The number of steps from a tile to every tile that can be reached from it now.</summary>
    public Dictionary<Vector2Int, int> StepsFrom(Vector2Int start)
    {
        return layout.StepsFrom(start, CanPass);
    }

    /// <summary>The tiles to walk through from one tile to another, the goal last. Null when there is no way.</summary>
    public List<Vector2Int> Path(Vector2Int from, Vector2Int to)
    {
        Dictionary<Vector2Int, int> steps = StepsFrom(to);
        if (!steps.ContainsKey(from))
        {
            return null;
        }
        var path = new List<Vector2Int>();
        Vector2Int at = from;
        while (at != to)
        {
            // The next tile is a neighbor that is one step closer to the goal.
            foreach (Vector2Int side in LevelLayout.FourSides)
            {
                Vector2Int next = at + side;
                if (steps.TryGetValue(next, out int nextSteps) && nextSteps == steps[at] - 1)
                {
                    at = next;
                    break;
                }
            }
            path.Add(at);
        }
        return path;
    }

    /// <summary>
    /// The tile to stand on to use a thing: the closest open tile next to the thing that is within its reach.
    /// A thing with a short reach (a place to pray) is used from its own tile. Null when no such tile can be reached.
    /// </summary>
    public Vector2Int? StandTile(Interactable thing, Vector2Int from)
    {
        Vector2Int thingTile = TileOfThing(thing);
        Dictionary<Vector2Int, int> steps = StepsFrom(from);
        Vector2Int? best = null;
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            Vector2Int tile = thingTile + side;
            Vector3 away = Center(tile) - thing.transform.position;
            away.y = 0f;
            bool isCloseEnough = away.magnitude <= thing.Reach * SafePartOfReach;
            if (isCloseEnough && steps.ContainsKey(tile) && (best == null || steps[tile] < steps[best.Value]))
            {
                best = tile;
            }
        }
        if (best == null && steps.ContainsKey(thingTile))
        {
            best = thingTile;
        }
        return best;
    }

    /// <summary>From now on, when this thing is used its tile counts as open: the door is open, the earth is dug.</summary>
    public void OpenWhenUsed(Interactable thing)
    {
        if (watched.Add(thing))
        {
            Vector2Int tile = TileOfThing(thing);
            // The sandbags are only touched, and stay where they are.
            if (layout.SymbolAt(tile) != LevelLayout.Sandbags)
            {
                thing.Used += () => closed.Remove(tile);
            }
        }
    }

    private Vector2Int TileOfThing(Interactable thing)
    {
        // A door's object is its hinge, at the edge of the tile, so the door's tile is taken from the map.
        List<Vector2Int> doors = layout.FindAll(LevelLayout.Door);
        if (thing.GetComponent<Door>() != null && doors.Count > 0)
        {
            return doors[0];
        }
        return TileOf(thing.transform.position);
    }

    private bool IsNextTo(Vector2Int tile, char symbol)
    {
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (layout.SymbolAt(tile + side) == symbol)
            {
                return true;
            }
        }
        return false;
    }
}
