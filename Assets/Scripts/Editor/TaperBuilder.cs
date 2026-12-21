using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Builds round parts that are wider at one end, like a leg or a sleeve. Unity's own cylinder has the same width all along.</summary>
public static class TaperBuilder
{
    private const string Folder = "Assets/Meshes/";
    private const int Sides = 10;

    /// <summary>
    /// A round part around the Y axis, with its middle in the middle of the object. Sizes are in meters.
    /// It is saved as an asset by its name, and building it again changes the same asset.
    /// </summary>
    public static Mesh Build(string name, float topRadius, float bottomRadius, float length)
    {
        var corners = new List<Vector3>();
        var normals = new List<Vector3>();
        var triangles = new List<int>();
        float half = length * Proportions.Half;
        // The side leans, so its normals lean too.
        float lean = (bottomRadius - topRadius) / length;
        for (int i = 0; i <= Sides; i++)
        {
            float angle = Waves.FullTurn * i / Sides;
            var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            Vector3 normal = (outward + Vector3.up * lean).normalized;
            corners.AddRange(new[] { outward * topRadius + Vector3.up * half, outward * bottomRadius + Vector3.down * half });
            normals.AddRange(new[] { normal, normal });
            if (i > 0)
            {
                int bottom = corners.Count - 1;
                int top = bottom - 1;
                int bottomBefore = top - 1;
                int topBefore = bottomBefore - 1;
                triangles.AddRange(new[] { topBefore, top, bottomBefore, bottomBefore, top, bottom });
            }
        }
        AddEnd(corners, normals, triangles, Vector3.up, half, topRadius);
        AddEnd(corners, normals, triangles, Vector3.down, half, bottomRadius);
        return Save(name, corners, normals, triangles);
    }

    /// <summary>The flat circle that closes one end.</summary>
    private static void AddEnd(List<Vector3> corners, List<Vector3> normals, List<int> triangles, Vector3 facing, float half, float radius)
    {
        int middle = corners.Count;
        corners.Add(facing * half);
        normals.Add(facing);
        for (int i = 0; i <= Sides; i++)
        {
            // Going around the other way turns the circle over, so each end is seen from outside.
            float angle = -facing.y * Waves.FullTurn * i / Sides;
            corners.Add(new Vector3(Mathf.Cos(angle) * radius, facing.y * half, Mathf.Sin(angle) * radius));
            normals.Add(facing);
            if (i > 0)
            {
                int last = corners.Count - 1;
                triangles.AddRange(new[] { middle, last - 1, last });
            }
        }
    }

    private static Mesh Save(string name, List<Vector3> corners, List<Vector3> normals, List<int> triangles)
    {
        string path = Folder + name + ".asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool isNew = mesh == null;
        if (isNew)
        {
            mesh = new Mesh { name = name };
        }
        mesh.Clear();
        mesh.SetVertices(corners);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        if (isNew)
        {
            Directory.CreateDirectory(Folder);
            AssetDatabase.CreateAsset(mesh, path);
        }
        EditorUtility.SetDirty(mesh);
        return mesh;
    }
}
