using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Builds the dust that hangs in the air of a level, like in the map simulation: many small still dots, spread over every open tile.</summary>
public static class AirDustBuilder
{
    private const string ShaderName = "Tunnel/Air Dust";
    private const string SizeProperty = "_Size";

    private const int Dots = 1400;
    private const float DotSize = 0.02f;
    // The color is the simulation's (d8c8a8), and only this part of it is seen.
    private static readonly Color DotColor = new Color(0.847f, 0.784f, 0.659f, 0.3f);

    // No dot is lower than this above the floor, in meters.
    private const float LowestDot = 0.1f;

    // The same seed every time, so a build without changes gives the same dust.
    private const int Seed = 7;

    // The corners of one dot, from its middle, and the two triangles between them.
    private static readonly Vector2[] Corners = { new Vector2(-1f, -1f), new Vector2(-1f, 1f), new Vector2(1f, 1f), new Vector2(1f, -1f) };
    private static readonly int[] TwoTriangles = { 0, 1, 2, 0, 2, 3 };

    /// <summary>Builds the dust of one level. The mesh is saved at this path.</summary>
    public static void Build(LevelLayout layout, Transform tunnel, string meshPath)
    {
        List<Vector2Int> open = OpenTiles(layout);
        var random = new System.Random(Seed);
        var places = new List<Vector3>();
        var corners = new List<Vector2>();
        var triangles = new List<int>();
        for (int i = 0; i < Dots; i++)
        {
            Vector2Int tile = open[random.Next(open.Count)];
            Vector3 place = layout.TileCenter(tile);
            place.x += ((float)random.NextDouble() - Proportions.Half) * layout.tileSize;
            place.y = Mathf.Lerp(LowestDot, layout.HeightAt(tile), (float)random.NextDouble());
            place.z += ((float)random.NextDouble() - Proportions.Half) * layout.tileSize;
            foreach (int corner in TwoTriangles)
            {
                triangles.Add(places.Count + corner);
            }
            foreach (Vector2 corner in Corners)
            {
                places.Add(place);
                corners.Add(corner);
            }
        }
        var mesh = new Mesh { name = "Air Dust" };
        mesh.SetVertices(places);
        mesh.SetUVs(0, corners);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, meshPath);

        Material material = GameAssets.Material("AirDust", ShaderName, DotColor);
        material.SetFloat(SizeProperty, DotSize);
        GameObject dust = SetupTools.Child(tunnel, "Air Dust");
        dust.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer look = dust.AddComponent<MeshRenderer>();
        look.sharedMaterial = material;
        look.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        look.receiveShadows = false;
    }

    private static List<Vector2Int> OpenTiles(LevelLayout layout)
    {
        var open = new List<Vector2Int>();
        for (int y = 0; y < layout.RowCount; y++)
        {
            for (int x = 0; x < layout.ColumnCount; x++)
            {
                var tile = new Vector2Int(x, y);
                if (!layout.IsWall(tile))
                {
                    open.Add(tile);
                }
            }
        }
        return open;
    }
}
