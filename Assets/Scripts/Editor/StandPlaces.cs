using UnityEngine;

/// <summary>Sets the exact place where the hero stands to use a thing, and how far from it he may be.</summary>
public static class StandPlaces
{
    /// <summary>How close he has to be to the place of a task, in meters.</summary>
    public const float TaskReach = 1.6f;

    /// <summary>How close he has to be for everything that is not a task: a prayer, a note, the box.</summary>
    public const float SideReach = 1.5f;

    /// <summary>He uses this thing from a place that is this far from the middle of a tile. Both numbers of fromMiddle are in tiles, to the right and down on the map.</summary>
    public static void Set(Interactable thing, LevelLayout layout, Vector2Int tile, Vector2 fromMiddle, float reach)
    {
        Set(thing, layout.TileCenter(tile) + new Vector3(fromMiddle.x, 0f, -fromMiddle.y) * layout.tileSize, reach);
    }

    /// <summary>He uses this thing from this place in the world.</summary>
    public static void Set(Interactable thing, Vector3 place, float reach)
    {
        Vector3 offset = place - thing.transform.position;
        offset.y = 0f;
        SetupTools.SetVector(thing, "standOffset", offset);
        SetupTools.SetNumber(thing, "reach", reach);
    }
}
