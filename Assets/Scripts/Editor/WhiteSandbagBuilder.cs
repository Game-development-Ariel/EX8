using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the white sandbag of the last night: a soft full bag of pale sackcloth, with the one word the hero writes on it.
/// Its forward (+Z) points into the corridor, and the word is on that side, where whoever comes will see it.
/// Sizes are in meters.
/// </summary>
public static class WhiteSandbagBuilder
{
    // The word the hostage wrote on a white sandbag in the true story.
    private const string Word = "חטוף";

    /// <summary>The part of the bag that is the word, so it can be hidden until he writes it.</summary>
    public const string WordName = "Word";

    private const string MeshPath = "Assets/Meshes/FullBag.asset";
    private const string FontPath = "Fonts/DavidLibre";

    // ---- the shape of the bag
    private const int PointsAround = 48;
    private const int PointsUp = 24;
    // How square the bag is: 1 is an egg, and close to 0 is a brick.
    private const float Squareness = 0.4f;
    private const float ClothSmoothness = 0.05f; // 0 is chalk, 1 is a mirror.
    private static readonly Color Tint = new Color(0.85f, 0.85f, 0.85f);

    // ---- the word
    private const int FontSize = 120; // Big letters that are made small again, so they stay sharp from close by.
    private const float MetersPerPixel = 0.0013f;
    private const float WordAboveMiddle = 0.02f; // The last letter has a tail that goes down, and it has to stay on the bag.
    private static readonly Vector2 PageSize = new Vector2(400f, 160f); // In pixels of the font.
    private const float WordLean = 3f; // Degrees. He writes by hand, in the dark.
    private const float GapFromCloth = 0.004f; // So the word and the cloth don't flicker through each other.
    private const float HalfTurn = 180f; // A page is read from its back side (-Z).
    private static readonly Color CharcoalColor = new Color(0.07f, 0.06f, 0.05f, 0.95f);

    /// <summary>Builds the bag with its middle at a place of the parent.</summary>
    public static GameObject Build(Transform parent, Vector3 place, Vector3 size)
    {
        GameObject bag = SetupTools.Child(parent, "White Sandbag");
        bag.transform.localPosition = place;

        GameObject cloth = SetupTools.Child(bag.transform, "Cloth");
        cloth.transform.localScale = size;
        cloth.AddComponent<MeshFilter>().sharedMesh = BagMesh();
        cloth.AddComponent<MeshRenderer>().sharedMaterial = GameAssets.Surface("WhiteSack", "WhiteSack", Tint, ClothSmoothness);

        WriteWord(bag.transform, size.z * Proportions.Half + GapFromCloth);
        return bag;
    }

    /// <summary>The word on the front of the bag. A canvas that stands in the world is hidden by walls, like any other thing.</summary>
    private static void WriteWord(Transform bag, float distanceFromMiddle)
    {
        GameObject page = SetupTools.Child(bag, WordName);
        page.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)page.transform;
        rect.sizeDelta = PageSize;
        rect.localScale = Vector3.one * MetersPerPixel;
        rect.localPosition = new Vector3(0f, WordAboveMiddle, distanceFromMiddle);
        rect.localRotation = Quaternion.Euler(0f, HalfTurn, WordLean);

        Text text = page.AddComponent<Text>();
        text.font = Resources.Load<Font>(FontPath);
        text.fontSize = FontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = CharcoalColor;
        text.raycastTarget = false;
        text.text = HebrewLine.ForScreen(Word);
    }

    /// <summary>
    /// A full bag, one meter in every direction: a ball whose sides were pushed out toward a box, so it has no sharp edges.
    /// If the asset is already there, its shape is replaced in place, so a bag already built with it keeps it.
    /// </summary>
    private static Mesh BagMesh()
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
        bool isNew = mesh == null;
        if (isNew)
        {
            mesh = new Mesh { name = System.IO.Path.GetFileNameWithoutExtension(MeshPath) };
        }
        mesh.Clear();

        var points = new List<Vector3>();
        var picturePlaces = new List<Vector2>();
        var triangles = new List<int>();
        int pointsInRing = PointsAround + 1; // The last point of a ring is on the first one, and closes it.
        for (int up = 0; up <= PointsUp; up++)
        {
            float height = Mathf.PI * ((float)up / PointsUp - Proportions.Half);
            for (int around = 0; around <= PointsAround; around++)
            {
                float turn = Waves.FullTurn * around / PointsAround;
                float ring = Squared(Mathf.Cos(height));
                Vector3 point = new Vector3(ring * Squared(Mathf.Cos(turn)), Squared(Mathf.Sin(height)), ring * Squared(Mathf.Sin(turn))) * Proportions.Half;
                points.Add(point);
                // The cloth is laid over the bag from the front, over the top, to the back.
                picturePlaces.Add(new Vector2(point.x, point.y - point.z));
                if (up < PointsUp && around < PointsAround)
                {
                    int corner = up * pointsInRing + around;
                    int above = corner + pointsInRing;
                    triangles.AddRange(new[] { corner, above, corner + 1, corner + 1, above, above + 1 });
                }
            }
        }
        mesh.SetVertices(points);
        mesh.SetUVs(0, picturePlaces);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        if (isNew)
        {
            AssetDatabase.CreateAsset(mesh, MeshPath);
        }
        else
        {
            EditorUtility.SetDirty(mesh);
        }
        return mesh;
    }

    /// <summary>Pushes a place between -1 and 1 toward the ends, and keeps its side.</summary>
    private static float Squared(float place)
    {
        return Mathf.Sign(place) * Mathf.Pow(Mathf.Abs(place), Squareness);
    }
}
