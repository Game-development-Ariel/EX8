using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The shape of a verse in the world: a flat piece for every letter, one unit high altogether, with its middle at this object.
/// Because every letter is its own piece, the verse can be written letter by letter, and can lie on rock that is not flat.
/// </summary>
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VerseLetters : MonoBehaviour
{
    // The sheet of the verse, in the pixels of the map simulation: the letters, the smaller source under them, the lines, and the empty edge.
    private const int LetterPixels = 150;
    private const int SourcePixels = 62;
    private const float RowPixels = 176f;
    private const float EdgePixels = 60f;
    private const float SourceRowPixels = 90f;
    private const float SourceMiddlePixels = 44f;
    // The middle of the letters is this part of their size above the line they stand on.
    private const float MiddleOfLetters = 0.3f;
    private const float Half = 0.5f;
    private const int Corners = 4;

    // The two triangles that fill one letter, by the numbers of its corners: down left (0), up left (1), up right (2) and down right (3).
    private static readonly int[] TwoTriangles = { 0, 1, 2, 0, 2, 3 };
    private const FontStyle Style = FontStyle.Bold;

    // How much of the writing is the source line, compared to a line of the verse.
    private const float SourcePartOfWriting = 0.6f;
    // How long one letter takes to appear, and how long it stays hot after it, as parts of the whole writing.
    private const float AppearBefore = 0.02f;
    private const float AppearPart = 0.07f;
    private const float HotFrom = 0.04f;
    private const float HotPart = 0.16f;
    // The writing goes a little past the last letter, so it also cools down.
    private const float PastTheEnd = 1.232f;
    // The light in the letters moves a little, in a wave along the lines.
    private const float LeastLive = 0.9f;
    private const float LiveSpeed = 2.3f;
    private const float WaveAlongLine = 9f;
    private const float WaveBetweenLines = 2f;

    /// <summary>One look of the letters: they can be drawn a few times, a little aside, like the dark and the light edge of a cut in stone.</summary>
    public readonly struct Layer
    {
        public readonly Vector2 Aside;
        public readonly Color Color;

        public Layer(Vector2 aside, Color color)
        {
            Aside = aside;
            Color = color;
        }
    }

    private struct Letter
    {
        public char Sign;
        public int Pixels;
        public Rect Place;
        // When it is written: 0 is the first letter of the verse and 1 is the last one of the source.
        public float Turn;
        // Its place in the wave of the light.
        public float Wave;
    }

    private readonly List<Letter> letters = new List<Letter>();
    private readonly List<Color> colors = new List<Color>();
    private readonly List<Vector2> pictures = new List<Vector2>();
    private Layer[] layers = new Layer[0];
    private Font font;
    private Mesh mesh;
    private MeshRenderer view;

    /// <summary>How wide the verse is, when its height is 1.</summary>
    public float Aspect { get; private set; }

    public int LineCount { get; private set; }

    private void OnDestroy()
    {
        Font.textureRebuilt -= FollowTheFont;
        Destroy(mesh);
    }

    /// <summary>Builds the letters. All of them are seen, until Write is called.</summary>
    public void Build(Verse verse, Font verseFont, Material material, params Layer[] looks)
    {
        font = verseFont;
        layers = looks;
        Arrange(verse);
        mesh = new Mesh { name = verse.source };
        mesh.MarkDynamic();
        mesh.SetVertices(FlatCorners());
        PaintPictures();
        Write(1f);
        mesh.SetTriangles(Triangles(), 0);
        GetComponent<MeshFilter>().sharedMesh = mesh;
        view = GetComponent<MeshRenderer>();
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
        // A material of its own, because the picture of the font is made while the game runs.
        view.material = material;
        view.material.mainTexture = font.material.mainTexture;
        Font.textureRebuilt += FollowTheFont;
    }

    /// <summary>Shows the verse up to this part of the writing, from 0 to 1. The place where it is written now is hot. fade makes all of it weaker, and seconds moves the light in it.</summary>
    public void Write(float part, Color hot = default, float fade = 1f, float seconds = 0f)
    {
        colors.Clear();
        foreach (Layer layer in layers)
        {
            foreach (Letter letter in letters)
            {
                float since = part * PastTheEnd - letter.Turn;
                float seen = Mathf.SmoothStep(0f, 1f, (since + AppearBefore) / AppearPart);
                float heat = part < 1f ? seen * (1f - Mathf.SmoothStep(0f, 1f, (since - HotFrom) / HotPart)) : 0f;
                float live = LeastLive + (1f - LeastLive) * Mathf.Sin(seconds * LiveSpeed + letter.Wave);
                Color color = Color.Lerp(layer.Color, hot, heat) * live;
                color.a = layer.Color.a * seen * fade;
                for (int corner = 0; corner < Corners; corner++)
                {
                    colors.Add(color);
                }
            }
        }
        mesh.SetColors(colors);
    }

    /// <summary>Moves every corner of the letters, in the units of this object. For letters that lie on uneven rock.</summary>
    public void Bend(Func<Vector3, Vector3> move)
    {
        Vector3[] corners = mesh.vertices;
        for (int i = 0; i < corners.Length; i++)
        {
            corners[i] = move(corners[i]);
        }
        mesh.vertices = corners;
        mesh.RecalculateBounds();
    }

    public void SetShine(string property, float shine)
    {
        view.material.SetFloat(property, shine);
    }

    /// <summary>A random place inside a random letter, and when that letter is written.</summary>
    public Vector2 AnyPlace(out float turn)
    {
        Letter letter = letters[UnityEngine.Random.Range(0, letters.Count)];
        turn = letter.Turn;
        return new Vector2(UnityEngine.Random.Range(letter.Place.xMin, letter.Place.xMax), UnityEngine.Random.Range(letter.Place.yMin, letter.Place.yMax));
    }

    // ---------------------------------------------------------------- the letters

    private void Arrange(Verse verse)
    {
        List<string> lines = verse.Lines();
        LineCount = lines.Count;
        lines.Add(verse.source);
        float height = RowPixels * LineCount + SourceRowPixels + EdgePixels;
        Aspect = (WidestOf(lines) + EdgePixels + EdgePixels) / height;
        float parts = LineCount + SourcePartOfWriting;
        letters.Clear();
        for (int i = 0; i < lines.Count; i++)
        {
            bool isSource = i == LineCount;
            int pixels = isSource ? SourcePixels : LetterPixels;
            // Hebrew is given to the screen backwards, so the letters can be placed from left to right.
            string line = HebrewLine.ForScreen(lines[i]);
            font.RequestCharactersInTexture(line, pixels, Style);
            float width = WidthOf(line, pixels);
            float x = -width * Half;
            float fromTop = EdgePixels * Half + (isSource ? RowPixels * LineCount + SourceMiddlePixels : RowPixels * (i + Half));
            float bottom = height * Half - fromTop - MiddleOfLetters * pixels;
            foreach (char sign in line)
            {
                font.GetCharacterInfo(sign, out CharacterInfo info, pixels, Style);
                if (!char.IsWhiteSpace(sign))
                {
                    // Hebrew is written from the right, so the letter at the right end of a line is its first.
                    float partOfLine = Half - (x + info.advance * Half) / (height * Aspect);
                    var place = Rect.MinMaxRect((x + info.minX) / height, (bottom + info.minY) / height, (x + info.maxX) / height, (bottom + info.maxY) / height);
                    letters.Add(new Letter { Sign = sign, Pixels = pixels, Place = place, Turn = (i + partOfLine) / parts, Wave = i * WaveBetweenLines - partOfLine * WaveAlongLine });
                }
                x += info.advance;
            }
        }
    }

    private float WidestOf(List<string> lines)
    {
        float widest = 0f;
        for (int i = 0; i < lines.Count; i++)
        {
            int pixels = i == LineCount ? SourcePixels : LetterPixels;
            string line = HebrewLine.ForScreen(lines[i]);
            font.RequestCharactersInTexture(line, pixels, Style);
            widest = Mathf.Max(widest, WidthOf(line, pixels));
        }
        return widest;
    }

    private float WidthOf(string line, int pixels)
    {
        float width = 0f;
        foreach (char sign in line)
        {
            font.GetCharacterInfo(sign, out CharacterInfo info, pixels, Style);
            width += info.advance;
        }
        return width;
    }

    private List<Vector3> FlatCorners()
    {
        var corners = new List<Vector3>();
        foreach (Layer layer in layers)
        {
            foreach (Letter letter in letters)
            {
                Rect place = letter.Place;
                corners.Add(new Vector2(place.xMin, place.yMin) + layer.Aside);
                corners.Add(new Vector2(place.xMin, place.yMax) + layer.Aside);
                corners.Add(new Vector2(place.xMax, place.yMax) + layer.Aside);
                corners.Add(new Vector2(place.xMax, place.yMin) + layer.Aside);
            }
        }
        return corners;
    }

    /// <summary>Two triangles for every letter, from its four corners.</summary>
    private int[] Triangles()
    {
        var triangles = new List<int>();
        for (int first = 0; first < letters.Count * layers.Length * Corners; first += Corners)
        {
            foreach (int corner in TwoTriangles)
            {
                triangles.Add(first + corner);
            }
        }
        return triangles.ToArray();
    }

    /// <summary>Where every letter is in the picture of the font.</summary>
    private void PaintPictures()
    {
        pictures.Clear();
        for (int i = 0; i < layers.Length; i++)
        {
            foreach (Letter letter in letters)
            {
                font.GetCharacterInfo(letter.Sign, out CharacterInfo info, letter.Pixels, Style);
                pictures.Add(info.uvBottomLeft);
                pictures.Add(info.uvTopLeft);
                pictures.Add(info.uvTopRight);
                pictures.Add(info.uvBottomRight);
            }
        }
        mesh.SetUVs(0, pictures);
    }

    // The font draws its picture again when it needs room for more letters, and then every letter has a new place in it.
    private void FollowTheFont(Font rebuilt)
    {
        if (rebuilt == font)
        {
            PaintPictures();
            view.material.mainTexture = font.material.mainTexture;
        }
    }
}
