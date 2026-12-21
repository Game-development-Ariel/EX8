using System.Collections.Generic;
using UnityEngine;

/// <summary>The areas of the tunnel. Each area has its own floor color and its own things (see LevelDressing).</summary>
public enum Zone
{
    Cell,
    Corridor,
    GuardRoom,
    Storeroom,
    ElectricalRoom,
    DugTunnel,
    Hall,
    CollapsedPart,
    Shaft,
    Junction,
}

/// <summary>Where a thing of the dressing stands on its tile.</summary>
public enum PropPlace
{
    // On the floor against a wall. It takes room, so it never stands in a narrow passage, on a guard's way or in a doorway.
    Floor,
    // Hanging on a wall. It takes no room, so it can be in a passage too, but not in a doorway.
    Wall,
    // Hanging from the ceiling, over any floor tile of the area.
    Ceiling,
}

/// <summary>
/// Splits a level's map into areas, and chooses the tiles that the things of each area stand on.
/// The choice is fixed (no randomness), so the same map is always dressed the same way.
/// </summary>
public static class LevelZones
{
    // The middle of a part, as a part of it. PickEvenly takes the tile in the middle of every equal part.
    private const float MiddleOfPart = 0.5f;

    /// <summary>The area of every tile one can stand on, and of the tunnel tiles that are not dug yet.</summary>
    public static Dictionary<Vector2Int, Zone> Map(LevelLayout layout)
    {
        HashSet<Vector2Int> cell = layout.CellTiles();
        var zones = new Dictionary<Vector2Int, Zone>();
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                var tile = new Vector2Int(column, row);
                if (!layout.IsWall(tile))
                {
                    zones[tile] = ZoneOf(layout, tile, cell);
                }
            }
        }
        return zones;
    }

    /// <summary>
    /// The tiles that were dug in the earth and have no concrete: the part that fell in, the shaft, the tunnel he digs, and every niche.
    /// </summary>
    public static HashSet<Vector2Int> Rock(LevelLayout layout)
    {
        var rock = new HashSet<Vector2Int>();
        foreach (KeyValuePair<Vector2Int, Zone> entry in Map(layout))
        {
            if (entry.Value == Zone.CollapsedPart || entry.Value == Zone.Shaft || entry.Value == Zone.DugTunnel || layout.IsNiche(entry.Key))
            {
                rock.Add(entry.Key);
            }
        }
        return rock;
    }

    /// <summary>
    /// The area of one tile. A floor letter says it directly. A tile with a thing on it (water, a hiding place) belongs to
    /// the area of the first floor next to it, so the water in the storeroom is in the storeroom.
    /// </summary>
    public static Zone ZoneOf(LevelLayout layout, Vector2Int tile, HashSet<Vector2Int> cell)
    {
        if (layout.IsDigTile(tile))
        {
            return Zone.DugTunnel;
        }
        if (FloorZone(layout.SymbolAt(tile), cell.Contains(tile), out Zone zone))
        {
            return zone;
        }
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            Vector2Int next = tile + side;
            if (FloorZone(layout.SymbolAt(next), cell.Contains(next), out zone))
            {
                return zone;
            }
        }
        return cell.Contains(tile) ? Zone.Cell : Zone.Corridor;
    }

    private static bool FloorZone(char symbol, bool inCell, out Zone zone)
    {
        switch (symbol)
        {
            case LevelLayout.GuardRoomFloor:
                zone = Zone.GuardRoom;
                return true;
            case LevelLayout.StoreroomFloor:
                zone = Zone.Storeroom;
                return true;
            case LevelLayout.ElectricalRoomFloor:
                zone = Zone.ElectricalRoom;
                return true;
            case LevelLayout.HallFloor:
                zone = Zone.Hall;
                return true;
            case LevelLayout.CollapsedFloor:
            case LevelLayout.ClearedFloor:
                zone = Zone.CollapsedPart;
                return true;
            case LevelLayout.ShaftFloor:
            case LevelLayout.Stones:
                zone = Zone.Shaft;
                return true;
            case LevelLayout.JunctionFloor:
                zone = Zone.Junction;
                return true;
            case LevelLayout.Floor:
                zone = inCell ? Zone.Cell : Zone.Corridor;
                return true;
            default:
                zone = Zone.Corridor;
                return false;
        }
    }

    /// <summary>
    /// The tiles of an area that a thing of this kind may stand on, from the top row down.
    /// Only plain floor tiles (a tile with another thing on it is taken). Floor and wall things need a wall next to them.
    /// No thing stands in a doorway, and a floor thing also not in a narrow passage or on a tile in the blocked set
    /// (where the guards walk), so nothing closes a way.
    /// </summary>
    public static List<Vector2Int> Candidates(LevelLayout layout, Dictionary<Vector2Int, Zone> zones, Zone zone, PropPlace place,
        HashSet<Vector2Int> blocked)
    {
        var candidates = new List<Vector2Int>();
        foreach (KeyValuePair<Vector2Int, Zone> entry in zones)
        {
            Vector2Int tile = entry.Key;
            if (entry.Value != zone || !IsPlainFloor(layout.SymbolAt(tile)))
            {
                continue;
            }
            bool fits = place switch
            {
                PropPlace.Ceiling => true,
                PropPlace.Wall => layout.FirstWallSide(tile) != Vector2Int.zero && !IsDoorway(layout, zones, tile),
                _ => layout.FirstWallSide(tile) != Vector2Int.zero && !IsDoorway(layout, zones, tile)
                    && layout.PassageAt(tile.x, tile.y) == LevelLayout.Passage.Open && !blocked.Contains(tile),
            };
            if (fits)
            {
                candidates.Add(tile);
            }
        }
        // A dictionary has no fixed order, so the tiles are sorted: top row first, then left to right.
        candidates.Sort((a, b) => a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
        return candidates;
    }

    /// <summary>True for the floor letters, which have nothing else on them.</summary>
    public static bool IsPlainFloor(char symbol)
    {
        return symbol == LevelLayout.Floor || symbol == LevelLayout.GuardRoomFloor
            || symbol == LevelLayout.StoreroomFloor || symbol == LevelLayout.ElectricalRoomFloor
            || symbol == LevelLayout.HallFloor || symbol == LevelLayout.CollapsedFloor || symbol == LevelLayout.ClearedFloor || symbol == LevelLayout.JunctionFloor;
    }

    /// <summary>A doorway is a tile next to a door, or next to a floor tile of another area: people pass there.</summary>
    public static bool IsDoorway(LevelLayout layout, Dictionary<Vector2Int, Zone> zones, Vector2Int tile)
    {
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            Vector2Int next = tile + side;
            if (layout.IsDoor(next.x, next.y))
            {
                return true;
            }
            if (zones.TryGetValue(next, out Zone nextZone) && nextZone != zones[tile] && layout.IsWalkable(next))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Chooses this many tiles out of the candidates, spread evenly from the first to the last: the middle of each equal part.
    /// With more things than tiles, every tile is chosen once. The order of the candidates is kept.
    /// </summary>
    public static List<Vector2Int> PickEvenly(List<Vector2Int> candidates, int count)
    {
        if (count >= candidates.Count)
        {
            return new List<Vector2Int>(candidates);
        }
        var picked = new List<Vector2Int>();
        for (int i = 0; i < count; i++)
        {
            // The middle of part i, when the candidates are cut into "count" equal parts.
            int index = (int)((i + MiddleOfPart) * candidates.Count / count);
            picked.Add(candidates[index]);
        }
        return picked;
    }
}
