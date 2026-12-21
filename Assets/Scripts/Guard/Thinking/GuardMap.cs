using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The level's map the way a guard uses it: where he can walk, and which tile is the closest to a place he can't reach.
/// The tiles that the furniture takes are closed too, so he doesn't walk through a chair.
/// </summary>
public class GuardMap
{
    // How finely a straight line is checked, in parts of a tile.
    private const float LineStep = 0.13f;

    // Half the width of a guard with a little room, in parts of a tile. A line passes only if both his sides pass.
    private const float SidePart = 0.3f;

    private readonly LevelLayout layout;
    private readonly HashSet<Vector2Int> furniture;

    public GuardMap(LevelLayout layout, IEnumerable<Vector2Int> furniture)
    {
        this.layout = layout;
        this.furniture = new HashSet<Vector2Int>(furniture);
    }

    public bool CanWalk(Vector2Int tile)
    {
        return layout.IsForGuards(tile) && !furniture.Contains(tile);
    }

    public Vector2Int TileAt(Vector3 place)
    {
        return layout.TileAt(place);
    }

    public Vector3 PlaceOf(Vector2Int tile)
    {
        return layout.TileCenter(tile);
    }

    /// <summary>The tile a guard can stand on that is closest to this one. A guard doesn't crawl into the shaft: he stops at its mouth.</summary>
    public Vector2Int Nearest(Vector2Int tile)
    {
        Vector2Int nearest = tile;
        int shortest = int.MaxValue;
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                var other = new Vector2Int(column, row);
                int distance = (other - tile).sqrMagnitude;
                if (distance < shortest && CanWalk(other))
                {
                    shortest = distance;
                    nearest = other;
                }
            }
        }
        return nearest;
    }

    /// <summary>True when a guard can walk in a straight line between two places without touching a wall or a chair.</summary>
    public bool IsClearLine(Vector3 from, Vector3 to)
    {
        Vector3 way = to - from;
        Vector3 side = Vector3.Cross(Vector3.up, way.normalized) * (SidePart * layout.tileSize);
        int steps = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / (LineStep * layout.tileSize)));
        for (int i = 0; i <= steps; i++)
        {
            Vector3 place = from + way * ((float)i / steps);
            if (!CanWalk(TileAt(place + side)) || !CanWalk(TileAt(place - side)))
            {
                return false;
            }
        }
        return true;
    }
}
