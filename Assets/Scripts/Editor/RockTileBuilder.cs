using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the floor, the walls and the ceiling of one tile with depth: dark in the corners and along the edges, and not perfectly flat.
/// Concrete is a little wavy, and rock that somebody dug is very wavy. Every surface is a net of small pieces, and every corner of the net
/// has its own shade, which the material (WornSurface.shader) reads from the color of the corner. The numbers are the map simulation's (look.js).
/// </summary>
public class RockTileBuilder
{
    // ---- how many pieces the net of a surface has along one tile
    private const int FloorPieces = 5;
    private const int CeilingPieces = 4;
    private const int WallPieces = 4;
    private const float WallPiecesPerMeter = 2.5f;
    private const int FewestWallPieces = 2;

    // ---- the shade: how bright it is right at the edge (1 is full light), and how far from the edge the shade ends, in meters
    private const float ShadeAtWalls = 0.42f;
    private const float WallShadeWidth = 0.5f;
    private const float ShadeAtFloor = 0.45f;
    private const float FloorShadeHeight = 0.5f;
    private const float ShadeAtCeiling = 0.6f;
    private const float CeilingShadeHeight = 0.4f;
    private const float CeilingBrightness = 0.8f;

    // ---- the waves: how far, in meters, a surface moves for a wave of 1
    private const float ConcreteRoughness = 0.02f;
    // Every one of the four points around a place that is in dug rock adds this much.
    private const float RockRoughness = 0.045f;
    private const float RoughnessReach = 0.3f;
    private const float RoughFloorFrom = 0.1f;
    private const float FloorMoves = 0.25f;
    private const float CeilingMoves = 1.6f;
    private const float WallMovesAlongZ = 0.8f;

    // ---- the wave that bends the rock: how fast it changes along x, y and z, in radians for a meter. The numbers are the map simulation's.
    // The big wave is one across the tunnel times one that climbs. The small one is faster, and this many times lower.
    private static readonly Vector3 BigWaveAcross = new Vector3(2.1f, 0f, -1.3f);
    private static readonly Vector3 BigWaveUp = new Vector3(0f, -1.9f, -2.7f);
    private static readonly Vector3 SmallWave = new Vector3(5.3f, 4.1f, 3.7f);
    private const float SmallWaveHeight = 0.5f;

    private readonly LevelLayout layout;
    private readonly HashSet<Vector2Int> rock;

    /// <param name="rock">The tiles that were dug in the earth, and have no concrete.</param>
    public RockTileBuilder(LevelLayout layout, HashSet<Vector2Int> rock)
    {
        this.layout = layout;
        this.rock = rock;
    }

    /// <summary>Adds the surfaces of a tile. heightOf gives the height of the ceiling over a tile.</summary>
    public void Build(MeshParts parts, Vector2Int tile, int floorMaterial, int wallMaterial, System.Func<Vector2Int, float> heightOf)
    {
        Vector3 center = layout.TileCenter(tile);
        float size = layout.tileSize;
        float half = size * Proportions.Half;
        float height = heightOf(tile);
        Vector3 corner = center - new Vector3(half, 0f, half);
        Vector3 east = Vector3.right * size;
        Vector3 north = Vector3.forward * size;

        parts.AddNet(floorMaterial, corner, east, north, Vector3.up, FloorPieces, FloorPieces, place => ShadeNextToWalls(tile, place), MoveFloor);
        parts.AddNet(wallMaterial, corner + Vector3.up * height, east, north, Vector3.down, CeilingPieces, CeilingPieces,
            place => ShadeNextToWalls(tile, place) * CeilingBrightness, MoveCeiling);
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            Vector2Int next = tile + side;
            // Next to rock the wall goes from the floor up. Next to a lower tile there is only the wall above its ceiling.
            float bottom = layout.IsWall(next) ? 0f : heightOf(next);
            if (bottom >= height)
            {
                continue;
            }
            Vector3 toWall = LevelLayout.WorldDirection(side);
            Vector3 along = Vector3.Cross(Vector3.up, toWall) * size;
            Vector3 start = center + toWall * half - along * Proportions.Half + Vector3.up * bottom;
            int up = Mathf.Max(FewestWallPieces, Mathf.RoundToInt((height - bottom) * WallPiecesPerMeter));
            parts.AddNet(wallMaterial, start, along, Vector3.up * (height - bottom), -toWall, WallPieces, up, place => ShadeOnWall(place.y, height), MoveWall);
        }
    }

    /// <summary>The shade of the floor and the ceiling: dark next to the walls of the tile.</summary>
    private float ShadeNextToWalls(Vector2Int tile, Vector3 place)
    {
        float closest = WallShadeWidth;
        Vector3 fromCenter = place - layout.TileCenter(tile);
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (layout.IsWall(tile + side))
            {
                closest = Mathf.Min(closest, layout.tileSize * Proportions.Half - Vector3.Dot(fromCenter, LevelLayout.WorldDirection(side)));
            }
        }
        return Mathf.Lerp(ShadeAtWalls, 1f, closest / WallShadeWidth);
    }

    /// <summary>The shade of a wall: dark at the floor, and a little dark under the ceiling.</summary>
    private static float ShadeOnWall(float up, float ceiling)
    {
        return Mathf.Lerp(ShadeAtFloor, 1f, up / FloorShadeHeight) * Mathf.Lerp(ShadeAtCeiling, 1f, (ceiling - up) / CeilingShadeHeight);
    }

    private Vector3 MoveFloor(Vector3 place)
    {
        float rough = RoughnessAt(place);
        return rough > RoughFloorFrom ? place + Vector3.up * (Mathf.Abs(Wave(place)) * rough * FloorMoves) : place;
    }

    private Vector3 MoveCeiling(Vector3 place)
    {
        return place + Vector3.down * (Mathf.Abs(Wave(place)) * RoughnessAt(place) * CeilingMoves);
    }

    private Vector3 MoveWall(Vector3 place)
    {
        return place + new Vector3(1f, 0f, -WallMovesAlongZ) * (Wave(place) * RoughnessAt(place));
    }

    private float RoughnessAt(Vector3 place)
    {
        float rough = ConcreteRoughness;
        foreach (float x in new[] { -RoughnessReach, RoughnessReach })
        {
            foreach (float z in new[] { -RoughnessReach, RoughnessReach })
            {
                rough += rock.Contains(layout.TileAt(place + new Vector3(x, 0f, z))) ? RockRoughness : 0f;
            }
        }
        return rough;
    }

    /// <summary>
    /// A wave over the world, between -1.5 and 1.5: a big one and a smaller, faster one. It depends only on the place,
    /// so two tiles that touch move together and no crack opens between them. The speeds don't divide each other, so it never looks repeated.
    /// </summary>
    private static float Wave(Vector3 place)
    {
        float big = Mathf.Sin(Vector3.Dot(place, BigWaveAcross)) * Mathf.Cos(Vector3.Dot(place, BigWaveUp));
        return big + SmallWaveHeight * Mathf.Sin(Vector3.Dot(place, SmallWave));
    }
}
