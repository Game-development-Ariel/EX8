using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Paints the two pictures that lie over the whole screen of a level, by the numbers of the map simulation (index.html):
/// the red at the edges when a guard sees the hero, and the dark that closes in from the sides when his hope is low.
/// Both are white with only their transparency painted, so the scene chooses the color.
/// </summary>
public static class ScreenEdgePainter
{
    private const string Folder = "Assets/Resources/UI/";
    private const string SeenName = "SeenEdges";
    private const string DarkName = "HopeDark";

    // The pictures are soft, so they are small. They have the shape of a wide screen (16 to 9).
    private const int Width = 256;
    private const int Height = 144;

    // The simulation was drawn on a window of this many pixels, and the edges are measured on it.
    private const float WindowWidth = 1440f;
    private const float WindowHeight = 810f;

    // The red edges: full color up to EdgeWidth from the side of the window, and a blur around it.
    private const float EdgeWidth = 30f;
    private const float BlurWidth = 140f;
    // How sharp a curve must be to look like a blur: it goes from 0.5 to 0.95 on half the blur's width.
    private const float BlurCurve = 6f;

    // The dark: clear up to the first part of the way from the middle to the corner, almost black at the second, and black at the corner.
    private const float ClearUntil = 0.25f;
    private const float AlmostBlackAt = 0.75f;
    private const float AlmostBlack = 0.85f;

    /// <summary>The red edges. The picture is painted the first time it is asked for.</summary>
    public static Sprite SeenEdges => Picture(SeenName, SeenAt);

    /// <summary>The dark that closes in from the sides.</summary>
    public static Sprite HopeDark => Picture(DarkName, DarkAt);

    // x and y go from -1 to 1, and 0 is the middle of the screen.
    private static float SeenAt(float x, float y)
    {
        float clearSides = 1f - Blur((1f - Mathf.Abs(x)) * WindowWidth * Proportions.Half);
        float clearTopAndBottom = 1f - Blur((1f - Mathf.Abs(y)) * WindowHeight * Proportions.Half);
        return 1f - clearSides * clearTopAndBottom;
    }

    // From 1 at the side of the window down to 0 behind the blur. At the edge's own width it is one half.
    private static float Blur(float fromTheSide)
    {
        return 1f / (1f + Mathf.Exp((fromTheSide - EdgeWidth) / BlurWidth * BlurCurve));
    }

    private static float DarkAt(float x, float y)
    {
        // The corner is the farthest point, and there the distance is 1.
        float fromTheMiddle = new Vector2(x, y).magnitude / Vector2.one.magnitude;
        return fromTheMiddle < AlmostBlackAt
            ? Mathf.InverseLerp(ClearUntil, AlmostBlackAt, fromTheMiddle) * AlmostBlack
            : Mathf.Lerp(AlmostBlack, 1f, Mathf.InverseLerp(AlmostBlackAt, 1f, fromTheMiddle));
    }

    private static Sprite Picture(string name, Func<float, float, float> transparency)
    {
        string path = Folder + name + ".png";
        if (!File.Exists(path))
        {
            Paint(path, transparency);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void Paint(string path, Func<float, float, float> transparency)
    {
        var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
        for (int row = 0; row < Height; row++)
        {
            for (int column = 0; column < Width; column++)
            {
                float x = Mathf.Lerp(-1f, 1f, (column + Proportions.Half) / Width);
                float y = Mathf.Lerp(-1f, 1f, (row + Proportions.Half) / Height);
                texture.SetPixel(column, row, new Color(1f, 1f, 1f, transparency(x, y)));
            }
        }
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
