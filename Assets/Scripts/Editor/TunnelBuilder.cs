using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the walls, floor and ceiling of the tunnel from a LevelLayout.
/// A tile with walls on both of its sides is a corridor and gets an arched concrete ceiling, like a real tunnel segment.
/// Any other tile (a room, a corner, a junction) gets a flat ceiling at the height of the top of the arch.
/// Every open tile is its own small mesh, because a mesh is lit by at most eight lights and a long corridor passes many.
/// The colliders are separate, simple boxes: one for the floor and one for every wall tile.
/// Every tile gets its two materials (floor, walls) from the caller, so each area of a level can have its own floor.
/// </summary>
public static class TunnelBuilder
{
    // The object that all the tiles are under.
    public const string TilesName = "Tiles";

    // The two materials of every tile's mesh, in this order.
    private const int Floor = 0;
    private const int Concrete = 1;
    private const int TunnelMaterials = 2;

    // One copy of a texture covers this many meters, so the casting lines of the concrete are 0.6 meters apart.
    private const float MetersPerTexture = 2.4f;
    // In the levels with flat corridors the texture is smaller, as in the map simulation, so the walls look sharper.
    private const float MetersPerSharpTexture = 1.8f;

    // The arch is drawn as this many flat strips. More strips look rounder.
    private const int ArchStrips = 10;

    // The cell door is lower than the tunnel, so its tile has a low ceiling: the lintel.
    public const float DoorHeight = 2.1f;

    private const float FloorColliderThickness = 0.5f;

    // A direction with more than this much of X in it runs along X, and not along Z.
    private const float MostlyAlongX = 0.5f;

    // The four neighbors of a tile: how the column and the row change, and which way that is in the world.
    // Row 0 is the north side of the map, and north is +Z.
    private static readonly (int Column, int Row, Vector3 Direction)[] Neighbors =
    {
        (0, -1, Vector3.forward), (1, 0, Vector3.right), (0, 1, Vector3.back), (-1, 0, Vector3.left),
    };

    /// <summary>The shape of the ceiling over a tile: flat in a room, or an arch along the passage.</summary>
    private enum Ceiling
    {
        Flat,
        ArchAlongX,
        ArchAlongZ,
    }

    /// <summary>
    /// Builds the tunnel of a layout. The meshes are saved in one asset at meshesPath, one file for every level.
    /// materialsOf gives the floor material and the wall material of a tile.
    /// </summary>
    public static GameObject Build(LevelLayout layout, string meshesPath, System.Func<Vector2Int, Material[]> materialsOf)
    {
        var tunnel = new GameObject("Tunnel");
        Transform tiles = SetupTools.Child(tunnel.transform, TilesName).transform;
        Transform colliders = SetupTools.Child(tunnel.transform, "Colliders").transform;

        AssetDatabase.DeleteAsset(meshesPath);
        Mesh firstMesh = null;
        var tileMeshes = new List<CombineInstance>();
        RockTileBuilder rockTiles = layout.flatCorridors ? new RockTileBuilder(layout, LevelZones.Rock(layout)) : null;
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                if (layout.IsWall(column, row))
                {
                    if (layout.TouchesFloor(column, row))
                    {
                        AddWallCollider(colliders, layout, column, row);
                    }
                    continue;
                }

                Mesh mesh = rockTiles != null ? BuildRockTile(rockTiles, layout, column, row) : BuildTile(layout, column, row);
                // All the meshes are saved inside one asset file: the first creates it and the others are added to it.
                if (firstMesh == null)
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(meshesPath));
                    AssetDatabase.CreateAsset(mesh, meshesPath);
                    firstMesh = mesh;
                }
                else
                {
                    AssetDatabase.AddObjectToAsset(mesh, firstMesh);
                }

                GameObject tile = SetupTools.Child(tiles, mesh.name);
                tile.AddComponent<MeshFilter>().sharedMesh = mesh;
                tile.AddComponent<MeshRenderer>().sharedMaterials = materialsOf(new Vector2Int(column, row));
                tile.isStatic = true;
                // Every tile has a few parts: the floor, the walls and the ceiling.
                for (int part = 0; part < mesh.subMeshCount; part++)
                {
                    tileMeshes.Add(new CombineInstance { mesh = mesh, subMeshIndex = part, transform = tile.transform.localToWorldMatrix });
                }
            }
        }
        AddFloorCollider(colliders, layout);
        AddRockFace(tunnel.transform, tileMeshes, firstMesh);
        return tunnel;
    }

    /// <summary>The walls as they look, in one shape, for the marks and the verses that lie on them (see RockFace).</summary>
    private static void AddRockFace(Transform tunnel, List<CombineInstance> tileMeshes, Mesh assetFile)
    {
        var rock = new Mesh { name = "Rock Face", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        rock.CombineMeshes(tileMeshes.ToArray(), true, true);
        AssetDatabase.AddObjectToAsset(rock, assetFile);
        MeshCollider shape = SetupTools.Child(tunnel, "Rock Face").AddComponent<MeshCollider>();
        shape.sharedMesh = rock;
        shape.enabled = false;
        shape.gameObject.AddComponent<RockFace>();
    }

    /// <summary>The direction an arched corridor tile runs in (+X or +Z), or zero for any other tile.</summary>
    public static Vector3 CorridorDirection(LevelLayout layout, int column, int row)
    {
        if (layout.flatCorridors)
        {
            return Vector3.zero;
        }
        switch (CeilingOf(layout, column, row))
        {
            case Ceiling.ArchAlongX:
                return Vector3.right;
            case Ceiling.ArchAlongZ:
                return Vector3.forward;
            default:
                return Vector3.zero;
        }
    }

    private static bool IsDoor(LevelLayout layout, int column, int row)
    {
        return layout.IsDoor(column, row);
    }

    /// <summary>The height of the ceiling over a tile: a door is low, and every room has its own height.</summary>
    private static float CeilingHeight(LevelLayout layout, int column, int row)
    {
        return IsDoor(layout, column, row) ? DoorHeight : layout.HeightAt(new Vector2Int(column, row));
    }

    /// <summary>Which ceiling a tile gets. A corridor (a passage one tile wide) gets an arch, and a door or anything else a flat one.</summary>
    private static Ceiling CeilingOf(LevelLayout layout, int column, int row)
    {
        if (layout.IsWall(column, row) || IsDoor(layout, column, row))
        {
            return Ceiling.Flat;
        }
        switch (layout.PassageAt(column, row))
        {
            case LevelLayout.Passage.AlongX:
                return Ceiling.ArchAlongX;
            case LevelLayout.Passage.AlongZ:
                return Ceiling.ArchAlongZ;
            default:
                return Ceiling.Flat;
        }
    }

    /// <summary>A tile with shade in its corners and walls that are not flat (see RockTileBuilder).</summary>
    private static Mesh BuildRockTile(RockTileBuilder rockTiles, LevelLayout layout, int column, int row)
    {
        var parts = new MeshParts(TunnelMaterials, MetersPerSharpTexture);
        rockTiles.Build(parts, new Vector2Int(column, row), Floor, Concrete, tile => CeilingHeight(layout, tile.x, tile.y));
        return parts.ToMesh($"Tile {column},{row}");
    }

    private static Mesh BuildTile(LevelLayout layout, int column, int row)
    {
        var parts = new MeshParts(TunnelMaterials, MetersPerTexture);
        Vector3 center = layout.TileCenter(column, row);
        float half = layout.tileSize * Proportions.Half;

        Vector3 east = Vector3.right * half;
        Vector3 north = Vector3.forward * half;
        parts.AddQuad(Floor, center - east - north, center - east + north, center + east + north, center + east - north, Vector3.up);

        Ceiling ceiling = CeilingOf(layout, column, row);
        if (ceiling == Ceiling.Flat)
        {
            BuildFlatTile(parts, layout, column, row, center, half);
        }
        else
        {
            Vector3 along = ceiling == Ceiling.ArchAlongX ? Vector3.right : Vector3.forward;
            BuildArchTile(parts, layout, column, row, center, half, along);
        }
        return parts.ToMesh($"Tile {column},{row}");
    }

    private static void BuildFlatTile(MeshParts parts, LevelLayout layout, int column, int row, Vector3 center, float half)
    {
        float height = CeilingHeight(layout, column, row);
        Vector3 up = Vector3.up * height;
        Vector3 east = Vector3.right * half;
        Vector3 north = Vector3.forward * half;
        parts.AddQuad(Concrete, center + up - east - north, center + up - east + north, center + up + east + north, center + up + east - north, Vector3.down);

        foreach ((int dColumn, int dRow, Vector3 direction) in Neighbors)
        {
            int nextColumn = column + dColumn;
            int nextRow = row + dRow;
            // The edge of the tile on this side: its middle, and the direction along it.
            Vector3 edge = center + direction * half;
            Vector3 sideways = Vector3.Cross(Vector3.up, direction) * half;

            if (layout.IsWall(nextColumn, nextRow))
            {
                parts.AddQuad(Concrete, edge - sideways, edge + sideways, edge + sideways + up, edge - sideways + up, -direction);
            }
            else if (ArchPointsAt(layout, nextColumn, nextRow, direction))
            {
                AddWallAboveArch(parts, edge, sideways, -direction, CeilingHeight(layout, nextColumn, nextRow), height);
            }
            else if (CeilingHeight(layout, nextColumn, nextRow) < height)
            {
                // The wall above a door, or above the way into a lower room: from the lower ceiling to this one.
                Vector3 lowerTop = Vector3.up * CeilingHeight(layout, nextColumn, nextRow);
                parts.AddQuad(Concrete, edge - sideways + lowerTop, edge + sideways + lowerTop, edge + sideways + up, edge - sideways + up, -direction);
            }
        }
    }

    /// <summary>True if the tile is a corridor whose arch runs along this direction, so its open end faces us.</summary>
    private static bool ArchPointsAt(LevelLayout layout, int column, int row, Vector3 direction)
    {
        Ceiling ceiling = CeilingOf(layout, column, row);
        bool directionAlongX = Mathf.Abs(direction.x) > MostlyAlongX;
        return (ceiling == Ceiling.ArchAlongX && directionAlongX) || (ceiling == Ceiling.ArchAlongZ && !directionAlongX);
    }

    /// <summary>A point on the arch: angle 0 is where it meets one wall, 180 degrees is the other wall, and 90 is the top.</summary>
    private static Vector3 ArchPoint(float archHeight, Vector3 middleOfFloor, Vector3 sideways, float angle)
    {
        float springHeight = archHeight - sideways.magnitude;
        return middleOfFloor + sideways * Mathf.Cos(angle) + Vector3.up * (springHeight + sideways.magnitude * Mathf.Sin(angle));
    }

    /// <summary>Where a flat-ceiling tile meets the end of a corridor: fills the wall between the arch and the flat ceiling.</summary>
    private static void AddWallAboveArch(MeshParts parts, Vector3 edge, Vector3 sideways, Vector3 facing, float archHeight, float ceilingHeight)
    {
        for (int i = 0; i < ArchStrips; i++)
        {
            Vector3 a = ArchPoint(archHeight, edge, sideways, Mathf.PI * i / ArchStrips);
            Vector3 b = ArchPoint(archHeight, edge, sideways, Mathf.PI * (i + 1) / ArchStrips);
            Vector3 aTop = new Vector3(a.x, ceilingHeight, a.z);
            Vector3 bTop = new Vector3(b.x, ceilingHeight, b.z);
            parts.AddQuad(Concrete, a, b, bTop, aTop, facing);
        }
    }

    private static void BuildArchTile(MeshParts parts, LevelLayout layout, int column, int row, Vector3 center, float half, Vector3 along)
    {
        Vector3 sideways = Vector3.Cross(Vector3.up, along) * half;
        Vector3 alongHalf = along * half;
        float height = CeilingHeight(layout, column, row);
        float springHeight = height - half;
        Vector3 spring = Vector3.up * springHeight;

        // The two straight walls, from the floor up to where the arch starts.
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3 foot = center + sideways * side;
            parts.AddQuad(Concrete, foot - alongHalf, foot + alongHalf, foot + alongHalf + spring, foot - alongHalf + spring, -sideways * side);
        }

        // The arch: strips from one wall over the top to the other wall.
        for (int i = 0; i < ArchStrips; i++)
        {
            float angleA = Mathf.PI * i / ArchStrips;
            float angleB = Mathf.PI * (i + 1) / ArchStrips;
            Vector3 a = ArchPoint(height, center, sideways, angleA);
            Vector3 b = ArchPoint(height, center, sideways, angleB);
            // The normal of a round ceiling points to the middle of the circle. Smooth normals hide the flat strips.
            Vector3 normalA = (center + spring - a).normalized;
            Vector3 normalB = (center + spring - b).normalized;
            // The texture runs along the corridor and up over the arch: the second coordinate is the length of the curve.
            float alongStart = Vector3.Dot(center - alongHalf, along);
            float alongEnd = Vector3.Dot(center + alongHalf, along);
            float curveA = springHeight + half * angleA;
            float curveB = springHeight + half * angleB;
            parts.AddQuad(Concrete, a - alongHalf, a + alongHalf, b + alongHalf, b - alongHalf, normalA, normalA, normalB, normalB,
                new Vector2(alongStart, curveA), new Vector2(alongEnd, curveA), new Vector2(alongEnd, curveB), new Vector2(alongStart, curveB));
        }

        // A corridor that ends in a wall (a dead end, like an alcove) gets an end wall in the shape of the arch.
        foreach (float end in new[] { 1f, -1f })
        {
            Vector3 direction = along * end;
            int nextColumn = column + Mathf.RoundToInt(direction.x);
            int nextRow = row - Mathf.RoundToInt(direction.z);
            if (!layout.IsWall(nextColumn, nextRow))
            {
                continue;
            }
            Vector3 edge = center + direction * half;
            parts.AddQuad(Concrete, edge - sideways, edge + sideways, edge + sideways + spring, edge - sideways + spring, -direction);
            for (int i = 0; i < ArchStrips; i++)
            {
                Vector3 a = ArchPoint(height, edge, sideways, Mathf.PI * i / ArchStrips);
                Vector3 b = ArchPoint(height, edge, sideways, Mathf.PI * (i + 1) / ArchStrips);
                parts.AddTriangle(Concrete, edge + spring, a, b, -direction);
            }
        }
    }

    private static void AddWallCollider(Transform parent, LevelLayout layout, int column, int row)
    {
        GameObject wall = SetupTools.Child(parent, $"Wall {column},{row}");
        wall.transform.position = layout.TileCenter(column, row) + Vector3.up * (layout.TallestRoom * Proportions.Half);
        wall.AddComponent<BoxCollider>().size = new Vector3(layout.tileSize, layout.TallestRoom, layout.tileSize);
        // On the walls layer, so the guard's eyes are blocked by it.
        wall.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        wall.isStatic = true;
    }

    private static void AddFloorCollider(Transform parent, LevelLayout layout)
    {
        GameObject floor = SetupTools.Child(parent, "Floor");
        Vector3 first = layout.TileCenter(0, 0);
        Vector3 last = layout.TileCenter(layout.ColumnCount - 1, layout.RowCount - 1);
        // The top of the box is at height 0, where the floor is drawn.
        floor.transform.position = new Vector3((first.x + last.x) * Proportions.Half, -FloorColliderThickness * Proportions.Half, (first.z + last.z) * Proportions.Half);
        floor.AddComponent<BoxCollider>().size = new Vector3(layout.ColumnCount * layout.tileSize, FloorColliderThickness, layout.RowCount * layout.tileSize);
        floor.isStatic = true;
    }
}
