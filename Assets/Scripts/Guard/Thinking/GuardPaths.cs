using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds a guard's way between two tiles. Every trip can get its own random prices for the parts of the map,
/// so the same trip goes a different way each time. Then the corners are cut wherever there is room,
/// so he walks like a person and not along the lines of the map.
/// </summary>
public static class GuardPaths
{
    // The price of one step on the map, before the random part.
    private const float StepPrice = 1f;

    // What a step on rough earth costs more.
    private const float RoughPrice = 2f;

    // The map is cut into squares of this many tiles, and all the tiles of a square have the same random price.
    private const int TilesInSquare = 4;

    // Two numbers with no common divider, so two squares next to each other get prices that have nothing in common.
    private const int ColumnSeed = 7919;
    private const int RowSeed = 104729;

    /// <summary>
    /// The places he walks through, without the place he starts from. Empty when he is already there or when there is no way.
    /// variety is how much the random prices change the way (0 is the shortest way), and seed makes a trip different from the others.
    /// </summary>
    public static List<Vector3> Find(GuardMap map, Vector2Int from, Vector2Int to, float variety, int seed)
    {
        Dictionary<Vector2Int, Vector2Int> cameFrom = Search(map, from, to, variety, seed);
        var way = new List<Vector3>();
        if (from == to || !cameFrom.ContainsKey(to))
        {
            return way;
        }
        for (Vector2Int tile = to; tile != from; tile = cameFrom[tile])
        {
            way.Insert(0, map.PlaceOf(tile));
        }
        way.Insert(0, map.PlaceOf(from));
        return CutCorners(map, way);
    }

    /// <summary>Dijkstra's search: always goes on from the cheapest tile. The result says from which tile each tile was reached.</summary>
    private static Dictionary<Vector2Int, Vector2Int> Search(GuardMap map, Vector2Int from, Vector2Int to, float variety, int seed)
    {
        var prices = new Dictionary<Vector2Int, float> { [from] = 0f };
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var open = new List<Vector2Int> { from };
        while (open.Count > 0)
        {
            Vector2Int tile = TakeCheapest(open, prices);
            if (tile == to)
            {
                break;
            }
            foreach (Vector2Int side in LevelLayout.FourSides)
            {
                Vector2Int next = tile + side;
                if (!map.CanWalk(next))
                {
                    continue;
                }
                float price = prices[tile] + StepPrice + variety * RandomPart(next, seed) + (map.IsRough(next) ? RoughPrice : 0f);
                if (!prices.TryGetValue(next, out float known) || price < known)
                {
                    prices[next] = price;
                    cameFrom[next] = tile;
                    open.Add(next);
                }
            }
        }
        return cameFrom;
    }

    private static Vector2Int TakeCheapest(List<Vector2Int> open, Dictionary<Vector2Int, float> prices)
    {
        int cheapest = 0;
        for (int i = 1; i < open.Count; i++)
        {
            if (prices[open[i]] < prices[open[cheapest]])
            {
                cheapest = i;
            }
        }
        Vector2Int tile = open[cheapest];
        open.RemoveAt(cheapest);
        return tile;
    }

    /// <summary>A number from 0 to 1 that is the same for a whole square of the map, and different for every trip.</summary>
    private static float RandomPart(Vector2Int tile, int seed)
    {
        int square = tile.x / TilesInSquare * ColumnSeed + tile.y / TilesInSquare * RowSeed;
        return (float)new System.Random(square + seed).NextDouble();
    }

    /// <summary>From every place he goes straight to the farthest place of the way that he can reach in a line.</summary>
    private static List<Vector3> CutCorners(GuardMap map, List<Vector3> way)
    {
        var straight = new List<Vector3>();
        int at = 0;
        while (at < way.Count - 1)
        {
            int next = way.Count - 1;
            while (next > at + 1 && !map.IsClearLine(way[at], way[next]))
            {
                next--;
            }
            straight.Add(way[next]);
            at = next;
        }
        return straight;
    }
}
