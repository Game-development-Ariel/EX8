using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Makes the small pictures of the screen: paints them point by point the first time they are asked for, and keeps them as files.
/// </summary>
public static class PicturePainter
{
    private const string Folder = "Assets/Resources/UI/";

    /// <summary>
    /// The picture with this name. colorAt gets the place of a point, counted from the bottom left corner, and gives its color.
    /// The border is the part at each side that is not stretched (left, bottom, right, top). Zero for a picture that is stretched as it is.
    /// </summary>
    public static Sprite Picture(string name, int width, int height, Vector4 border, Func<int, int, Color> colorAt)
    {
        string path = Folder + name + ".png";
        if (!File.Exists(path))
        {
            Paint(path, width, height, border, colorAt);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void Paint(string path, int width, int height, Vector4 border, Func<int, int, Color> colorAt)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                texture.SetPixel(column, row, colorAt(column, row));
            }
        }
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = border;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
