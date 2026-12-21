using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Collects flat pieces (quads and triangles) and turns them into one Mesh with several materials.
/// The caller says which way a piece should face, and the piece is wound so that it is seen from that side.
/// Texture coordinates come from the world position, so a texture continues without a seam from one piece to the next.
/// </summary>
public class MeshParts
{
    // The order in which the corners of a piece are joined into triangles. "Turned" is the same piece, seen from its other side.
    private static readonly int[] FourCorners = { 0, 1, 2, 0, 2, 3 };
    private static readonly int[] FourCornersTurned = { 0, 2, 1, 0, 3, 2 };
    private static readonly int[] ThreeCorners = { 0, 1, 2 };
    private static readonly int[] ThreeCornersTurned = { 0, 2, 1 };

    // A piece whose facing direction has more than this much of "up" or "down" in it is a floor or a ceiling, and not a wall.
    private const float FacesUpOrDown = 0.7f;

    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector3> normals = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    // The shade of every corner: white is full light.
    private readonly List<Color> shades = new List<Color>();
    private readonly List<int>[] triangles;
    private readonly float metersPerTexture;

    /// <param name="materialCount">How many materials the mesh has. Every piece names the one it uses.</param>
    /// <param name="metersPerTexture">How many meters of the world one copy of a texture covers.</param>
    public MeshParts(int materialCount, float metersPerTexture)
    {
        this.metersPerTexture = metersPerTexture;
        triangles = new List<int>[materialCount];
        for (int i = 0; i < materialCount; i++)
        {
            triangles[i] = new List<int>();
        }
    }

    /// <summary>A flat four-cornered piece. The corners go around it, and "facing" is the side it is seen from.</summary>
    public void AddQuad(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 facing)
    {
        AddQuad(material, a, b, c, d, facing, facing, facing, facing, FlatUv(a, facing), FlatUv(b, facing), FlatUv(c, facing), FlatUv(d, facing));
    }

    /// <summary>A four-cornered piece of a curved surface: every corner has its own normal and texture coordinate (in meters).</summary>
    public void AddQuad(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 d,
        Vector3 normalA, Vector3 normalB, Vector3 normalC, Vector3 normalD, Vector2 uvA, Vector2 uvB, Vector2 uvC, Vector2 uvD)
    {
        int first = vertices.Count;
        vertices.AddRange(new[] { a, b, c, d });
        shades.AddRange(new[] { Color.white, Color.white, Color.white, Color.white });
        normals.AddRange(new[] { normalA, normalB, normalC, normalD });
        uvs.AddRange(new[] { uvA / metersPerTexture, uvB / metersPerTexture, uvC / metersPerTexture, uvD / metersPerTexture });

        // Unity shows a triangle from the side where its corners go clockwise. The cross product points to that side.
        bool seenFromFacing = Vector3.Dot(Vector3.Cross(b - a, c - a), normalA + normalB + normalC + normalD) > 0f;
        int[] order = seenFromFacing ? FourCorners : FourCornersTurned;
        foreach (int corner in order)
        {
            triangles[material].Add(first + corner);
        }
    }

    /// <summary>
    /// A surface made of many small pieces, from the corner "start" along the two directions. shadeAt gives the shade of every corner of the net
    /// (0 is black and 1 is full light), and move puts the corner in its final place, so the surface doesn't have to be flat.
    /// </summary>
    public void AddNet(int material, Vector3 start, Vector3 along, Vector3 across, Vector3 facing, int alongPieces, int acrossPieces,
        System.Func<Vector3, float> shadeAt, System.Func<Vector3, Vector3> move)
    {
        int first = vertices.Count;
        for (int j = 0; j <= acrossPieces; j++)
        {
            for (int i = 0; i <= alongPieces; i++)
            {
                Vector3 place = start + along * ((float)i / alongPieces) + across * ((float)j / acrossPieces);
                float shade = shadeAt(place);
                vertices.Add(move(place));
                normals.Add(facing);
                uvs.Add(FlatUv(place, facing) / metersPerTexture);
                shades.Add(new Color(shade, shade, shade));
            }
        }
        // As in AddQuad: a piece is seen from the side where its corners go clockwise.
        int[] order = Vector3.Dot(Vector3.Cross(along, across), facing) > 0f ? FourCorners : FourCornersTurned;
        for (int j = 0; j < acrossPieces; j++)
        {
            for (int i = 0; i < alongPieces; i++)
            {
                int here = first + j * (alongPieces + 1) + i;
                int above = here + alongPieces + 1;
                var piece = new[] { here, here + 1, above + 1, above };
                foreach (int corner in order)
                {
                    triangles[material].Add(piece[corner]);
                }
            }
        }
    }

    /// <summary>A flat three-cornered piece, seen from the "facing" side.</summary>
    public void AddTriangle(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 facing)
    {
        int first = vertices.Count;
        vertices.AddRange(new[] { a, b, c });
        shades.AddRange(new[] { Color.white, Color.white, Color.white });
        normals.AddRange(new[] { facing, facing, facing });
        uvs.AddRange(new[] { FlatUv(a, facing) / metersPerTexture, FlatUv(b, facing) / metersPerTexture, FlatUv(c, facing) / metersPerTexture });

        bool seenFromFacing = Vector3.Dot(Vector3.Cross(b - a, c - a), facing) > 0f;
        int[] order = seenFromFacing ? ThreeCorners : ThreeCornersTurned;
        foreach (int corner in order)
        {
            triangles[material].Add(first + corner);
        }
    }

    /// <summary>
    /// The texture coordinate of a point on a flat piece, in meters: the two world axes that lie in the piece.
    /// A floor or ceiling uses X and Z. A wall uses its length (X or Z) and the height.
    /// </summary>
    private static Vector2 FlatUv(Vector3 point, Vector3 facing)
    {
        if (Mathf.Abs(facing.y) > FacesUpOrDown)
        {
            return new Vector2(point.x, point.z);
        }
        return Mathf.Abs(facing.x) > Mathf.Abs(facing.z) ? new Vector2(point.z, point.y) : new Vector2(point.x, point.y);
    }

    public Mesh ToMesh(string name)
    {
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(shades);
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++)
        {
            mesh.SetTriangles(triangles[i], i);
        }
        // The normal map needs tangents: the direction of the texture's X on the surface.
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return mesh;
    }
}
