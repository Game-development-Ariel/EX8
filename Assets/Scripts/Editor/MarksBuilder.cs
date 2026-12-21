using UnityEngine;

/// <summary>
/// The dead end where those who were here before counted their days: tally marks on all its walls, and old blood of whoever scratched them,
/// a smear where one count stopped and a hand that slid down the wall beside it. The pictures lie on the rock itself, also where it bends.
/// </summary>
public static class MarksBuilder
{
    private const string PicturesFolder = "Assets/Textures/Marks/";
    private static readonly string[] Tallies = { "Tally1", "Tally2", "Tally3" };
    private const string Smear = "BloodSmear";
    private const string Hand = "BloodHand";

    // One picture, in meters, and the height of its middle above the floor. The hand is lower than the marks.
    private static readonly Vector2 Size = new Vector2(1.3f, 0.78f);
    private const float TallyHeight = 1.55f;
    private const float HandHeight = 1.02f;

    // The blood lies over the marks, so it is a little farther from the rock. In meters.
    private const float TallyGap = 0.012f;
    private const float BloodGap = 0.014f;

    // Blood that dried long ago is dark.
    private static readonly Color OldBlood = Tone(0.54f);
    // The simulation shows the marks without the lights of the room, and a little under their full color.
    private static readonly Color Scratches = Tone(0.9f);

    // The picture is a net of this many squares, so it can bend with the rock.
    private const int Columns = 10;
    private const int Rows = 6;

    /// <summary>Dresses the walls around the tile in front of the tally marks of the map.</summary>
    public static void Build(LevelLayout layout, RockFace rock, Transform tunnel)
    {
        Transform parent = SetupTools.Child(tunnel, "Marks of Those Before").transform;
        Vector2Int endWall = layout.FindAll(LevelLayout.TallyMarks)[0];
        Vector2Int place = endWall + layout.FirstOpenSide(endWall);
        Vector2Int ahead = endWall - place;
        var sides = new[] { ahead, new Vector2Int(-ahead.y, -ahead.x), new Vector2Int(ahead.y, ahead.x) };
        for (int i = 0; i < sides.Length; i++)
        {
            if (layout.IsWall(place + sides[i]))
            {
                OnWall(parent, layout, rock, place, sides[i], Tallies[i], TallyHeight, TallyGap, Scratches);
            }
        }
        OnWall(parent, layout, rock, place, sides[0], Smear, TallyHeight, BloodGap, OldBlood);
        OnWall(parent, layout, rock, place, sides[1], Hand, HandHeight, BloodGap, OldBlood);

        // The verses are built later, and connect themselves to the marks.
        WallMarks marks = parent.gameObject.AddComponent<WallMarks>();
        SetupTools.SetArray(marks, "pictures", parent.GetComponentsInChildren<MeshRenderer>());
        SetupTools.SetField(marks, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(marks, "powerBack", GameAssets.PowerBack);
    }

    /// <summary>A gray that lets this part of the light through.</summary>
    private static Color Tone(float light)
    {
        return new Color(light, light, light).gamma;
    }

    private static void OnWall(Transform parent, LevelLayout layout, RockFace rock, Vector2Int place, Vector2Int side, string picture, float height, float gap, Color tint)
    {
        Vector3 into = LevelLayout.WorldDirection(side);
        GameObject sheet = SetupTools.Child(parent, picture);
        sheet.transform.position = layout.TileCenter(place) + into * (layout.tileSize * Proportions.Half) + Vector3.up * height;
        sheet.AddComponent<MeshFilter>().sharedMesh = Net(rock, sheet.transform.position, into, gap);
        MeshRenderer view = sheet.AddComponent<MeshRenderer>();
        view.sharedMaterial = GameAssets.SoftDecal(picture, PicturesFolder + picture + ".png", tint);
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    /// <summary>A net of corners that were pressed on the rock, around the middle of the picture.</summary>
    private static Mesh Net(RockFace rock, Vector3 middle, Vector3 into, float gap)
    {
        Vector3 right = Vector3.Cross(Vector3.up, into);
        var corners = new Vector3[(Columns + 1) * (Rows + 1)];
        var pictures = new Vector2[corners.Length];
        var triangles = new System.Collections.Generic.List<int>();
        for (int row = 0; row <= Rows; row++)
        {
            for (int column = 0; column <= Columns; column++)
            {
                int corner = row * (Columns + 1) + column;
                pictures[corner] = new Vector2((float)column / Columns, (float)row / Rows);
                Vector2 away = Vector2.Scale(pictures[corner] - Vector2.one * Proportions.Half, Size);
                corners[corner] = rock.Press(middle + right * away.x + Vector3.up * away.y, into, gap) - middle;
                if (row < Rows && column < Columns)
                {
                    int above = corner + Columns + 1;
                    triangles.AddRange(new[] { corner, above, above + 1, corner, above + 1, corner + 1 });
                }
            }
        }
        var net = new Mesh { name = "Marks on the Rock", vertices = corners, uv = pictures };
        net.SetTriangles(triangles, 0);
        net.RecalculateNormals();
        net.RecalculateBounds();
        return net;
    }
}
