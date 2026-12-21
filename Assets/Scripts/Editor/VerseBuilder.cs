using System.Collections.Generic;
using UnityEngine;

/// <summary>Builds what shows a verse inside the world (VerseSight), and what keeps it in the stone (VerseWall).</summary>
public static class VerseBuilder
{
    private const string HebrewFontPath = "Fonts/DavidLibre";

    // What is in the air is drawn in this order: the dark sheet, the dust, and the letters over them.
    private const int InStone = 0;
    private const int VeilOrder = 100;
    private const int DustOrder = 101;
    private const int LettersOrder = 102;

    // Large enough to fill the screen from where the letters float, in meters.
    private static readonly Vector3 VeilSize = new Vector3(20f, 12f, 1f);

    private static readonly Color LightColor = new Color(1f, 0.76f, 0.48f);
    private const float AirLightRange = 6f;
    private const float StoneLightRange = 3.2f;

    // The pictures on the walls (the marks, the signs, the flags) are flat quads, or nets of this name.
    private const string QuadName = "Quad";
    private const string NetName = "Marks on the Rock";

    public static VerseSight Build(Transform tunnel, Transform hero, Camera eyes, out VerseWall wall)
    {
        Font font = Resources.Load<Font>(HebrewFontPath);
        var verses = new GameObject("Verses");
        wall = verses.AddComponent<VerseWall>();
        SetupTools.SetField(wall, "rock", tunnel.GetComponentInChildren<RockFace>());
        SetupTools.SetField(wall, "hero", hero);
        SetupTools.SetField(wall, "font", font);
        SetupTools.SetField(wall, "material", GameAssets.VerseLight("VerseInStone", Texture2D.whiteTexture, false, InStone));
        SetupTools.SetField(wall, "glow", Glow(verses.transform, "Light of the Stone", StoneLightRange));
        SetupTools.SetVectors(wall, "pictures", PicturesOnTheWalls(tunnel));

        GameObject veil = PropBuilder.Shape(verses.transform, "Veil", PrimitiveType.Quad, Vector3.zero, VeilSize,
            GameAssets.VerseLight("VerseVeil", Texture2D.whiteTexture, true, VeilOrder));
        VerseSight sight = verses.AddComponent<VerseSight>();
        SetupTools.SetField(sight, "book", GameAssets.Verses);
        SetupTools.SetField(sight, "wall", wall);
        SetupTools.SetField(sight, "eyes", eyes);
        SetupTools.SetField(sight, "font", font);
        SetupTools.SetField(sight, "lettersMaterial", GameAssets.VerseLight("VerseInAir", Texture2D.whiteTexture, true, LettersOrder));
        SetupTools.SetField(sight, "dustMaterial", GameAssets.VerseLight("VerseDust", GameAssets.GlowTexture, true, DustOrder));
        SetupTools.SetField(sight, "veil", veil.GetComponent<MeshRenderer>());
        SetupTools.SetField(sight, "glow", Glow(verses.transform, "Light of the Letters", AirLightRange));
        SetupTools.SetField(sight, "verseCarved", GameAssets.VerseCarved);
        WallMarks marks = tunnel.GetComponentInChildren<WallMarks>();
        if (marks != null)
        {
            SetupTools.SetField(marks, "verses", sight);
        }
        return sight;
    }

    private static Light Glow(Transform parent, string name, float range)
    {
        // How strong it is, is decided while the game runs.
        Light light = PropBuilder.Glow(parent, LightColor, range, 0f);
        light.name = name;
        return light;
    }

    private static Vector3[] PicturesOnTheWalls(Transform tunnel)
    {
        var places = new List<Vector3>();
        foreach (MeshFilter shape in tunnel.GetComponentsInChildren<MeshFilter>())
        {
            if (shape.sharedMesh != null && (shape.sharedMesh.name == QuadName || shape.sharedMesh.name == NetName))
            {
                places.Add(shape.transform.position);
            }
        }
        return places.ToArray();
    }
}
