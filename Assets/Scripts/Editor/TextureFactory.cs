using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Paints the game's surface textures with code, so the project needs no outside art:
/// concrete, packed earth, metal, wood and cloth, each with a color picture and a normal map (the bumps that catch the light).
/// Every texture repeats without a seam, because the noise it is made of wraps around at the edges.
/// The pictures are saved as PNG files in Assets/Textures/Generated. Run Tools > Tunnel > Paint Textures to paint them again.
/// </summary>
public static class TextureFactory
{
    public const string Folder = "Assets/Textures/Generated/";
    private const int Size = 512;
    // Keeps a texture sharp when it is seen from the side, like a floor or the wall of a corridor: how many times it is read for every point.
    private const int SharpFromTheSide = 8;

    // How strongly the height differences tilt the normals. Higher looks rougher.
    private const float BumpStrength = 2.5f;

    // A normal goes from -1 to 1 and a color from 0 to 1: multiply by the scale and add the offset.
    private const float NormalToColorScale = 0.5f;
    private const float NormalToColorOffset = 0.5f;

    // Bump this number after changing how a texture is painted, so the scene builder paints them again.
    private const int Version = 8;
    private const string VersionFile = Folder + "version.txt";

    // The height of a flat surface: halfway between the lowest (0) and the highest (1).
    private const float MiddleHeight = 0.5f;

    // ---- concrete: each noise has a grid size (cells), a number of layers and a seed
    private const int ConcreteCloudCells = 3;
    private const int ConcreteCloudLayers = 3;
    private const int ConcreteCloudSeed = 11;
    private const int ConcreteMottleCells = 20;
    private const int ConcreteMottleLayers = 3;
    private const int ConcreteMottleSeed = 15;
    private const int ConcreteGrainCells = 96;
    private const int ConcreteGrainLayers = 2;
    private const int ConcreteGrainSeed = 12;
    private const float ConcreteBoardLines = 4f;        // How many board lines cross the texture.
    private const float ConcreteGrooveWidth = 0.05f;
    private const float ConcreteJointLines = 2f;        // How many board ends cross the texture.
    private const float ConcreteJointWidth = 0.012f;
    private const float ConcreteDampLow = 0.52f;        // Noise below this is dry, above DampHigh fully damp.
    private const float ConcreteDampHigh = 0.8f;
    private const int ConcreteDampCells = 16;
    private const int ConcreteDampLayers = 2;
    private const int ConcreteDampSeed = 13;
    private const float ConcreteHoleLow = 0.86f;        // Noise above this starts an air hole.
    private const float ConcreteHoleHigh = 0.9f;
    private const int ConcreteHoleCells = 110;
    private const int ConcreteHoleLayers = 1;
    private const int ConcreteHoleSeed = 14;
    // How much each part raises or lowers the surface.
    private const float ConcreteCloudHeight = 0.12f;
    private const float ConcreteMottleHeight = 0.2f;
    private const float ConcreteGrainHeight = 0.1f;
    private const float ConcreteGrooveDepth = 0.4f;
    private const float ConcreteJointDepth = 0.25f;
    private const float ConcreteHoleDepth = 0.2f;
    // How much each part lightens or darkens the color.
    private const float ConcreteBaseShade = 0.82f;
    private const float ConcreteCloudShade = 0.2f;
    private const float ConcreteMottleShade = 0.3f;
    private const float ConcreteGrainShade = 0.16f;
    private const float ConcreteGrooveShade = 0.3f;
    private const float ConcreteJointShade = 0.2f;
    private const float ConcreteHoleShade = 0.15f;
    private const float ConcreteDampShade = 0.22f;
    private static readonly Color ConcreteColor = new Color(0.56f, 0.55f, 0.52f);

    // ---- earth
    private const int EarthLumpCells = 6;
    private const int EarthLumpLayers = 5;
    private const int EarthLumpSeed = 21;
    private const int EarthGritCells = 64;
    private const int EarthGritLayers = 2;
    private const int EarthGritSeed = 22;
    private const float EarthStoneLow = 0.84f;          // Noise above this starts a stone.
    private const float EarthStoneHigh = 0.9f;
    private const int EarthStoneCells = 40;
    private const int EarthStoneLayers = 1;
    private const int EarthStoneSeed = 23;
    private const float EarthBaseHeight = 0.4f;
    private const float EarthLumpHeight = 0.35f;
    private const float EarthGritHeight = 0.15f;
    private const float EarthStoneHeight = 0.4f;
    private const float EarthBaseShade = 0.7f;
    private const float EarthLumpShade = 0.5f;
    private const float EarthGritShade = 0.25f;
    private static readonly Color EarthColor = new Color(0.37f, 0.3f, 0.22f);
    private static readonly Color EarthStoneColor = new Color(0.5f, 0.48f, 0.44f);
    private const float EarthStoneCover = 0.7f;         // How much of the stone color shows on a stone.

    // ---- metal
    private const int MetalWearCells = 5;
    private const int MetalWearLayers = 4;
    private const int MetalWearSeed = 31;
    private const float MetalScratchLow = 0.7f;
    private const float MetalScratchHigh = 0.9f;
    private const int MetalScratchCells = 40;
    private const int MetalScratchLayers = 1;
    private const int MetalScratchSeed = 32;
    private const float MetalRustLow = 0.55f;
    private const float MetalRustHigh = 0.75f;
    private const int MetalRustCells = 7;
    private const int MetalRustLayers = 4;
    private const int MetalRustSeed = 33;
    private const float MetalWearHeight = 0.05f;
    private const float MetalScratchDepth = 0.1f;
    private const float MetalRivetHeight = 0.5f;
    private const float MetalRustDepth = 0.1f;
    private static readonly Color MetalPaintColor = new Color(0.2f, 0.23f, 0.22f);
    private const float MetalPaintBaseShade = 0.8f;
    private const float MetalPaintWearShade = 0.4f;
    private const float MetalScratchShine = 0.5f;       // A scratch shows the bright metal under the paint.
    private static readonly Color MetalRustColor = new Color(0.35f, 0.2f, 0.12f);
    private const float MetalRustBaseShade = 0.7f;
    private const float MetalRustWearShade = 0.6f;
    private const float MetalRustCover = 0.75f;         // How much of the rust color shows where there is rust.

    // ---- the rivets of the metal door
    private const float RivetGrid = 4f;                 // The rivets sit in a grid of this many cells each way.
    private const float RivetEdgeLow = 0.25f;           // Rivets are kept only outside the middle square, from here...
    private const float RivetEdgeHigh = 0.75f;          // ...to here.
    private const float RivetInnerRadius = 0.06f;       // Full height inside this distance from the middle of a cell.
    private const float RivetOuterRadius = 0.1f;        // No rivet beyond this distance.

    // ---- wood
    private const float WoodPlanks = 4f;
    private const float WoodPlankGrainShift = 0.37f;    // Moves the grain of each plank, so no two planks match.
    private const int WoodGrainCells = 32;
    private const int WoodGrainLayers = 3;
    private const int WoodGrainSeed = 41;
    private const float WoodGapWidth = 0.04f;
    private const float WoodPlankBaseShade = 0.85f;
    private const float WoodPlankShadeRange = 0.3f;
    private const int WoodPlankShadeRow = 7;            // The grid row the plank shades are read from.
    private const int WoodPlankShadeSeed = 42;
    private const float WoodGrainHeight = 0.15f;
    private const float WoodGapDepth = 0.5f;
    private static readonly Color WoodColor = new Color(0.42f, 0.31f, 0.2f);
    private const float WoodGrainBaseShade = 0.75f;
    private const float WoodGrainShade = 0.5f;
    private const float WoodGapShade = 0.7f;

    // ---- cloth
    private const float ClothWeaveBase = 0.5f;
    private const float ClothWeaveStrength = 0.5f;
    private const float ClothWeaveFrequency = 0.8f;     // How fast the threads repeat, per pixel.
    private const int ClothStainCells = 4;
    private const int ClothStainLayers = 4;
    private const int ClothStainSeed = 51;
    private const int ClothCreaseCells = 10;
    private const int ClothCreaseLayers = 3;
    private const int ClothCreaseSeed = 52;
    private const float ClothStripes = 16f;             // How many stripes cross the cloth.
    private const float ClothStripeEdgeLow = 0.36f;     // The stripe fades in between these two distances from its middle.
    private const float ClothStripeEdgeHigh = 0.44f;
    private const float ClothWeaveHeight = 0.06f;
    private const float ClothCreaseHeight = 0.35f;
    private static readonly Color ClothColor = new Color(0.55f, 0.53f, 0.48f);
    private static readonly Color ClothStripeColor = new Color(0.36f, 0.4f, 0.46f);
    private const float ClothBaseShade = 0.7f;
    private const float ClothStainShade = 0.45f;
    private const float ClothCreaseShade = 0.2f;

    // ---- sack
    private const float SackWeaveBase = 0.5f;
    private const float SackWeaveStrength = 0.25f;
    private const float SackWeaveFrequency = 0.5f;      // How fast the threads repeat, per pixel.
    private const int SackDirtCells = 5;
    private const int SackDirtLayers = 4;
    private const int SackDirtSeed = 61;
    private const float SackWeaveHeight = 0.35f;
    private const float SackDirtHeight = 0.2f;
    private static readonly Color SackColor = new Color(0.55f, 0.48f, 0.36f);
    private static readonly Color WhiteSackColor = new Color(0.74f, 0.72f, 0.66f);
    private const float SackBaseShade = 0.65f;
    private const float SackDirtShade = 0.5f;
    private const float SackWeaveShade = 0.15f;

    // ---- the cloth both flags are made of
    private const int FlagClothCells = 6;
    private const int FlagClothLayers = 3;
    private const float FlagClothHeight = 0.1f;
    private const float FlagBaseShade = 0.85f;
    private const float FlagClothShade = 0.3f;

    // ---- the Palestinian flag
    private const int PalestinianFlagSeed = 83;
    // The triangle's point is a third of the way across, in the middle of the height.
    private const float FlagTrianglePoint = 1f / 3f;
    private const float FlagTopStripeStart = 2f / 3f;   // Above this height the stripe is black.
    private const float FlagMiddleStripeStart = 1f / 3f; // Above this height the stripe is white, below it green.
    private static readonly Color FlagRed = new Color(0.8f, 0.08f, 0.14f);
    private static readonly Color FlagBlack = new Color(0.06f, 0.06f, 0.06f);
    private static readonly Color FlagWhite = new Color(0.93f, 0.92f, 0.88f);
    private static readonly Color FlagGreen = new Color(0.02f, 0.47f, 0.24f);

    // ---- the Hamas flag
    private const int HamasFlagSeed = 97;
    private const float HamasBandBottom = 0.38f;
    private const float HamasBandTop = 0.62f;
    private const int HamasStrokeCells = 24;
    private const int HamasStrokeLayers = 2;
    private const int HamasStrokeSeed = 101;
    private const float HamasStrokeLevel = 0.62f;       // Noise above this is a white stroke.
    private static readonly Color HamasWritingColor = new Color(0.95f, 0.95f, 0.92f);
    private static readonly Color HamasGreen = new Color(0.04f, 0.5f, 0.24f);

    // ---- the wall map
    private const float MapGridLines = 8f;
    private const float MapGridWidth = 0.04f;
    private const int MapPaperCells = 5;
    private const int MapPaperLayers = 4;
    private const int MapPaperSeed = 113;
    private const float MapRoadWidth = 0.012f;
    private const int MapRoadCells = 4;
    private const int MapRoadSeed = 127;
    private static readonly Color MapInkColor = new Color(0.35f, 0.22f, 0.15f);
    private static readonly Color MapPaperColor = new Color(0.86f, 0.8f, 0.64f);
    private const float MapPaperBaseShade = 0.85f;
    private const float MapPaperShade = 0.25f;
    private const float MapGridInk = 0.35f;             // How dark the grid is drawn.
    private const float MapRoadInk = 0.8f;              // How dark the roads are drawn.

    // ---- the tally marks. Places are from 0 to 1 across the picture.
    private const int TallyGroups = 6;
    private const int TallyGroupsPerRow = 3;
    private const int TallyLinesPerGroup = 4;
    private const int TallySeed = 738;
    private static readonly Color TallyScratchColor = new Color(1f, 0.98f, 0.92f);
    private const float TallyLeftMargin = 0.08f;
    private const float TallyGroupSpacing = 0.31f;
    private const float TallyTopRowBottom = 0.58f;
    private const float TallyBottomRowBottom = 0.14f;
    private const float TallyLineSpacing = 0.05f;
    private const float TallyLean = 0.03f;              // How far the top of a line may lean to a side.
    private const float TallyLineHeight = 0.26f;
    private const float TallyLineExtraHeight = 0.04f;   // A random bit more height, up to this much.
    // The fifth line crosses the other four: it starts left of the group and low, and ends right of it and high.
    private const float TallyCrossOverhang = 0.03f;
    private const float TallyCrossStartHeight = 0.06f;
    private const float TallyCrossLength = 0.19f;
    private const float TallyCrossEndHeight = 0.22f;

    // ---- the sign of a place to pray: a star of David above the words "quiet here" in Hebrew
    private static readonly Color SignScratchColor = new Color(1f, 0.95f, 0.8f);
    private static readonly Vector2 StarCenter = new Vector2(0.5f, 0.68f);
    private const float StarRadius = 0.27f;
    private const int TriangleCorners = 3;
    private const float FullTurn = 2f * Mathf.PI;       // In radians.
    private const float QuarterTurn = Mathf.PI / 2f;
    private const float FirstLetterLeft = 0.83f;        // Hebrew goes from right to left, so the first letter is the rightmost.
    private const float LettersBottom = 0.12f;
    private const float LetterStep = 0.135f;            // From one letter to the next.
    private const float SpaceBetweenWords = 0.06f;
    private const int LettersInFirstWord = 3;
    private static readonly Vector2 LetterSize = new Vector2(0.1f, 0.18f);
    private const int SignLineRepeats = 3;              // Every line is scratched again and again, each time a little to the side.
    private const float SignLineShift = 0.006f;

    // The letters of the sign, in the order they are read. Every four numbers are one line inside the letter's box:
    // x and y of its start, x and y of its end. 0 is the left or the bottom, 1 the right or the top. Below 0 is under the line.
    private static readonly float[][] SignLetters =
    {
        new[] { 0.1f, 1f, 0.8f, 1f, 0.8f, 1f, 1f, 0.75f, 1f, 0.75f, 1f, 0.25f, 1f, 0.25f, 0.8f, 0f, 0.8f, 0f, 0.1f, 0f },   // kaf
        new[] { 0.05f, 1f, 1f, 0f, 1f, 1f, 0.68f, 0.38f, 0.32f, 0.68f, 0f, 0f },                                            // alef
        new[] { 0.3f, 1f, 0.65f, 1f, 0.65f, 1f, 0.6f, -0.4f },                                                              // final nun
        new[] { 1f, 1f, 0.8f, 0f, 0.8f, 0f, 0.2f, 0f, 0.2f, 0f, 0f, 1f, 0.5f, 1f, 0.35f, 0f },                              // shin
        new[] { 0f, 1f, 1f, 1f, 1f, 1f, 1f, 0.5f, 1f, 0.5f, 0.6f, 0f, 0.15f, 0.6f, 0.15f, -0.4f },                          // qof
        new[] { 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 1f, 0f, 1f, 0.85f, 1f, 0.85f, 0.6f, 1f, 0.6f, 1f, 0.5f, 0.65f },            // tet
    };
    private const int NumbersInPoint = 2;               // x and y.
    private const int NumbersInLine = 2 * NumbersInPoint;

    // ---- one scratched line, in pixels
    private const float ScratchHalfWidth = 3f;
    private const int ScratchReach = 4;                 // Pixels around the line that are checked, each way.
    private const float ScratchOpacity = 0.9f;

    // ---- the soft step (Ramp): the curve is t * t * (3 - 2 * t)
    private const float RampCurveBase = 3f;
    private const float RampCurveSlope = 2f;

    // ---- the hash: big prime numbers and bit shifts that scramble the input
    private const int HashPrimeX = 374761393;
    private const int HashPrimeY = 668265263;
    private const int HashPrimeSeed = 1274126177;
    private const int HashPrimeMix = 1274126177;
    private const int HashFirstShift = 13;
    private const int HashSecondShift = 16;
    private const int HashMask = 0xFFFFFF;              // Keeps the lowest 24 bits: the largest number the hash gives.

    // ---- layered noise
    private const float FirstLayerStrength = 0.5f;
    private const float LayerStrengthFalloff = 0.5f;    // Each layer is half as strong as the one before...
    private const int LayerCellGrowth = 2;              // ...and twice as fine.
    private const int StretchFactor = 8;                // Stretched noise is this many times longer along v.

    /// <summary>For one pixel: the color, and the height (0 low, 1 high) that the normal map is made from.</summary>
    private delegate void Painter(float u, float v, out Color color, out float height);

    [MenuItem("Tools/Tunnel/Paint Textures")]
    public static void PaintAll()
    {
        Directory.CreateDirectory(Folder);
        Paint("Concrete", PaintConcrete);
        Paint("Earth", PaintEarth);
        Paint("Metal", PaintMetal);
        Paint("Wood", PaintWood);
        Paint("Cloth", PaintCloth);
        Paint("Sack", PaintSack);
        Paint("WhiteSack", PaintWhiteSack);
        Paint("PalestinianFlag", PaintPalestinianFlag);
        Paint("HamasFlag", PaintHamasFlag);
        Paint("WallMap", PaintWallMap);
        PaintTallyMarks();
        PaintPrayerSign();
        File.WriteAllText(VersionFile, Version.ToString());
        AssetDatabase.Refresh();
        foreach (string name in new[] { "Concrete", "Earth", "Metal", "Wood", "Cloth", "Sack", "WhiteSack", "PalestinianFlag", "HamasFlag", "WallMap" })
        {
            Import(Folder + name + ".png", TextureImporterType.Default);
            Import(Folder + name + "_Normal.png", TextureImporterType.NormalMap);
        }
    }

    /// <summary>True when the textures were not painted yet, or were painted by an older version of this file, so the scene builder knows to paint them first.</summary>
    public static bool IsMissing => !File.Exists(VersionFile) || File.ReadAllText(VersionFile) != Version.ToString();

    private static void Paint(string name, Painter painter)
    {
        var colors = new Color[Size * Size];
        var heights = new float[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                painter((float)x / Size, (float)y / Size, out colors[y * Size + x], out heights[y * Size + x]);
            }
        }
        Save(name + ".png", colors);
        Save(name + "_Normal.png", NormalsFrom(heights));
    }

    /// <summary>
    /// Turns heights into a normal map. The slope of the height in X and in Y tilts the normal away from "straight out".
    /// A normal (x, y, z) between -1 and 1 is stored as a color between 0 and 1.
    /// </summary>
    private static Color[] NormalsFrom(float[] heights)
    {
        var normals = new Color[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // % Size wraps around the edge, so the normal map repeats without a seam too.
                float left = heights[y * Size + (x + Size - 1) % Size];
                float right = heights[y * Size + (x + 1) % Size];
                float down = heights[((y + Size - 1) % Size) * Size + x];
                float up = heights[((y + 1) % Size) * Size + x];
                Vector3 normal = new Vector3((left - right) * BumpStrength, (down - up) * BumpStrength, 1f).normalized;
                normals[y * Size + x] = new Color(normal.x * NormalToColorScale + NormalToColorOffset, normal.y * NormalToColorScale + NormalToColorOffset, normal.z * NormalToColorScale + NormalToColorOffset, 1f);
            }
        }
        return normals;
    }

    private static void Save(string fileName, Color[] pixels)
    {
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(Folder + fileName, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
    }

    /// <summary>Sets how a painted texture is read: its kind, and sharp also from the side.</summary>
    private static void Import(string path, TextureImporterType type)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null && (importer.textureType != type || importer.anisoLevel != SharpFromTheSide))
        {
            importer.textureType = type;
            importer.anisoLevel = SharpFromTheSide;
            importer.SaveAndReimport();
        }
    }

    // ---------------------------------------------------------------- the surfaces

    /// <summary>Poured concrete: cloudy gray, lines where the casting boards met, dark streaks of damp, and small holes.</summary>
    private static void PaintConcrete(float u, float v, out Color color, out float height)
    {
        float clouds = Fbm(u, v, ConcreteCloudCells, ConcreteCloudLayers, ConcreteCloudSeed);
        float mottle = Fbm(u, v, ConcreteMottleCells, ConcreteMottleLayers, ConcreteMottleSeed);
        float grain = Fbm(u, v, ConcreteGrainCells, ConcreteGrainLayers, ConcreteGrainSeed);
        // The board lines across the texture. Groove is 1 on a line and falls to 0 next to it.
        float groove = Line(v * ConcreteBoardLines, ConcreteGrooveWidth);
        // Thinner lines the other way, where one casting board ended and the next began.
        float joint = Line(u * ConcreteJointLines, ConcreteJointWidth);
        // Damp runs down the wall: noise that changes fast sideways and slowly downwards.
        float damp = Ramp(ConcreteDampLow, ConcreteDampHigh, StretchedNoise(u, v, ConcreteDampCells, ConcreteDampLayers, ConcreteDampSeed));
        // A few small air holes, as real poured concrete has.
        float hole = Ramp(ConcreteHoleLow, ConcreteHoleHigh, Fbm(u, v, ConcreteHoleCells, ConcreteHoleLayers, ConcreteHoleSeed));

        height = MiddleHeight + ConcreteCloudHeight * (clouds - Proportions.Half) + ConcreteMottleHeight * (mottle - Proportions.Half) + ConcreteGrainHeight * (grain - Proportions.Half)
            - ConcreteGrooveDepth * groove - ConcreteJointDepth * joint - ConcreteHoleDepth * hole;
        float shade = ConcreteBaseShade + ConcreteCloudShade * (clouds - Proportions.Half) + ConcreteMottleShade * (mottle - Proportions.Half) + ConcreteGrainShade * (grain - Proportions.Half)
            - ConcreteGrooveShade * groove - ConcreteJointShade * joint - ConcreteHoleShade * hole - ConcreteDampShade * damp;
        color = Tint(ConcreteColor, shade);
    }

    /// <summary>The floor: packed earth with small stones.</summary>
    private static void PaintEarth(float u, float v, out Color color, out float height)
    {
        float lumps = Fbm(u, v, EarthLumpCells, EarthLumpLayers, EarthLumpSeed);
        float grit = Fbm(u, v, EarthGritCells, EarthGritLayers, EarthGritSeed);
        float stone = Ramp(EarthStoneLow, EarthStoneHigh, Fbm(u, v, EarthStoneCells, EarthStoneLayers, EarthStoneSeed));

        height = EarthBaseHeight + EarthLumpHeight * (lumps - Proportions.Half) + EarthGritHeight * (grit - Proportions.Half) + EarthStoneHeight * stone;
        float shade = EarthBaseShade + EarthLumpShade * lumps + EarthGritShade * (grit - Proportions.Half);
        color = Color.Lerp(Tint(EarthColor, shade), EarthStoneColor, stone * EarthStoneCover);
    }

    /// <summary>The door: dark painted metal with scratches, rust at the edges and a row of rivets around it.</summary>
    private static void PaintMetal(float u, float v, out Color color, out float height)
    {
        float wear = Fbm(u, v, MetalWearCells, MetalWearLayers, MetalWearSeed);
        float scratch = Ramp(MetalScratchLow, MetalScratchHigh, StretchedNoise(v, u, MetalScratchCells, MetalScratchLayers, MetalScratchSeed));
        float rust = Ramp(MetalRustLow, MetalRustHigh, Fbm(u, v, MetalRustCells, MetalRustLayers, MetalRustSeed));
        float rivet = Rivets(u, v);

        height = MiddleHeight + MetalWearHeight * (wear - Proportions.Half) - MetalScratchDepth * scratch + MetalRivetHeight * rivet - MetalRustDepth * rust;
        Color paint = Tint(MetalPaintColor, MetalPaintBaseShade + MetalPaintWearShade * wear + MetalScratchShine * scratch);
        color = Color.Lerp(paint, Tint(MetalRustColor, MetalRustBaseShade + MetalRustWearShade * wear), rust * MetalRustCover);
    }

    /// <summary>A crate: planks with grain along them and dark gaps between.</summary>
    private static void PaintWood(float u, float v, out Color color, out float height)
    {
        float plank = Mathf.Floor(v * WoodPlanks);
        // Every plank gets its own shade and its own grain, by giving the noise a different seed.
        float grain = StretchedNoise(v + plank * WoodPlankGrainShift, u, WoodGrainCells, WoodGrainLayers, WoodGrainSeed + (int)plank);
        float gap = Line(v * WoodPlanks, WoodGapWidth);
        float plankShade = WoodPlankBaseShade + WoodPlankShadeRange * Hash((int)plank, WoodPlankShadeRow, WoodPlankShadeSeed);

        height = MiddleHeight + WoodGrainHeight * (grain - Proportions.Half) - WoodGapDepth * gap;
        color = Tint(WoodColor, plankShade * (WoodGrainBaseShade + WoodGrainShade * grain) * (1f - WoodGapShade * gap));
    }

    /// <summary>The mattress: thin striped cloth, worn and stained.</summary>
    private static void PaintCloth(float u, float v, out Color color, out float height)
    {
        float weave = ClothWeaveBase + ClothWeaveStrength * Mathf.Sin(u * Size * ClothWeaveFrequency) * Mathf.Sin(v * Size * ClothWeaveFrequency);
        float stain = Fbm(u, v, ClothStainCells, ClothStainLayers, ClothStainSeed);
        float crease = Fbm(u, v, ClothCreaseCells, ClothCreaseLayers, ClothCreaseSeed);
        // Thin pale-blue stripes along the cloth. The edge of a stripe is soft, like a printed pattern.
        float stripe = Ramp(ClothStripeEdgeLow, ClothStripeEdgeHigh, Mathf.Abs(Mathf.Repeat(u * ClothStripes, 1f) - Proportions.Half));

        height = MiddleHeight + ClothWeaveHeight * (weave - Proportions.Half) + ClothCreaseHeight * (crease - Proportions.Half);
        Color cloth = Color.Lerp(ClothColor, ClothStripeColor, stripe);
        color = Tint(cloth, ClothBaseShade + ClothStainShade * stain + ClothCreaseShade * (crease - Proportions.Half));
    }

    /// <summary>A sandbag: rough woven sack.</summary>
    private static void PaintSack(float u, float v, out Color color, out float height)
    {
        PaintSackcloth(SackColor, u, v, out color, out height);
    }

    /// <summary>The white sandbag he writes on: the same rough cloth, pale.</summary>
    private static void PaintWhiteSack(float u, float v, out Color color, out float height)
    {
        PaintSackcloth(WhiteSackColor, u, v, out color, out height);
    }

    private static void PaintSackcloth(Color cloth, float u, float v, out Color color, out float height)
    {
        float weave = SackWeaveBase + SackWeaveStrength * Mathf.Sin(u * Size * SackWeaveFrequency) + SackWeaveStrength * Mathf.Sin(v * Size * SackWeaveFrequency);
        float dirt = Fbm(u, v, SackDirtCells, SackDirtLayers, SackDirtSeed);

        height = MiddleHeight + SackWeaveHeight * (weave - Proportions.Half) + SackDirtHeight * (dirt - Proportions.Half);
        color = Tint(cloth, SackBaseShade + SackDirtShade * dirt + SackWeaveShade * (weave - Proportions.Half));
    }

    /// <summary>
    /// The Palestinian flag, hung on the walls of the corridors and the guards' room (topic 8 of the design):
    /// black, white and green stripes from the top down, and a red triangle at the side of the pole.
    /// The texture is square and the flag's shape is twice as wide as tall, so the picture is stretched across it.
    /// </summary>
    private static void PaintPalestinianFlag(float u, float v, out Color color, out float height)
    {
        float cloth = Fbm(u, v, FlagClothCells, FlagClothLayers, PalestinianFlagSeed);
        height = MiddleHeight + FlagClothHeight * (cloth - Proportions.Half);
        Color stripe;
        if (u < FlagTrianglePoint * (1f - Mathf.Abs(v - Proportions.Half) / Proportions.Half))
        {
            stripe = FlagRed;
        }
        else if (v > FlagTopStripeStart)
        {
            stripe = FlagBlack;
        }
        else if (v > FlagMiddleStripeStart)
        {
            stripe = FlagWhite;
        }
        else
        {
            stripe = FlagGreen;
        }
        color = Tint(stripe, FlagBaseShade + FlagClothShade * cloth);
    }

    /// <summary>
    /// The green flag of Hamas: a green cloth with a band of white writing across the middle.
    /// The writing is drawn as white strokes, not as real letters (real Arabic writing is checked with an Arabic speaker first, as the design says).
    /// </summary>
    private static void PaintHamasFlag(float u, float v, out Color color, out float height)
    {
        float cloth = Fbm(u, v, FlagClothCells, FlagClothLayers, HamasFlagSeed);
        // Thin wavy strokes inside the band, like a line of handwriting.
        float strokes = StretchedNoise(u, v, HamasStrokeCells, HamasStrokeLayers, HamasStrokeSeed);
        bool writing = v > HamasBandBottom && v < HamasBandTop && strokes > HamasStrokeLevel;
        height = MiddleHeight + FlagClothHeight * (cloth - Proportions.Half);
        color = Tint(writing ? HamasWritingColor : HamasGreen, FlagBaseShade + FlagClothShade * cloth);
    }

    /// <summary>The map on the guards' wall: old paper with a grid and the lines of roads and borders.</summary>
    private static void PaintWallMap(float u, float v, out Color color, out float height)
    {
        float paper = Fbm(u, v, MapPaperCells, MapPaperLayers, MapPaperSeed);
        float grid = Mathf.Max(Line(u * MapGridLines, MapGridWidth), Line(v * MapGridLines, MapGridWidth));
        // The roads and borders: where a smooth noise crosses a level.
        float roads = 1f - Ramp(0f, MapRoadWidth, Mathf.Abs(Noise(u, v, MapRoadCells, MapRoadSeed) - Proportions.Half));
        height = MiddleHeight;
        Color baseColor = Tint(MapPaperColor, MapPaperBaseShade + MapPaperShade * paper);
        color = Color.Lerp(baseColor, MapInkColor, Mathf.Max(grid * MapGridInk, roads * MapRoadInk));
    }

    /// <summary>
    /// The counting wall: scratched lines in groups of five (four lines and one across them), on a see-through picture.
    /// The marks of the captives who were here before, and the first five of the hero.
    /// </summary>
    private static void PaintTallyMarks()
    {
        var pixels = new Color[Size * Size];
        var random = new System.Random(TallySeed);

        for (int group = 0; group < TallyGroups; group++)
        {
            // The groups stand in two rows. Every line is a little crooked, like a hand made it.
            float left = TallyLeftMargin + (group % TallyGroupsPerRow) * TallyGroupSpacing;
            float bottom = group < TallyGroupsPerRow ? TallyTopRowBottom : TallyBottomRowBottom;
            for (int line = 0; line < TallyLinesPerGroup; line++)
            {
                float x = left + line * TallyLineSpacing;
                float lean = ((float)random.NextDouble() - Proportions.Half) * TallyLean;
                DrawScratch(
                    pixels,
                    new Vector2(x, bottom),
                    new Vector2(x + lean, bottom + TallyLineHeight + (float)random.NextDouble() * TallyLineExtraHeight),
                    TallyScratchColor);
            }
            Vector2 crossStart = new Vector2(left - TallyCrossOverhang, bottom + TallyCrossStartHeight);
            Vector2 crossEnd = new Vector2(left + TallyCrossLength, bottom + TallyCrossEndHeight);
            DrawScratch(pixels, crossStart, crossEnd, TallyScratchColor);
        }
        Save("TallyMarks.png", pixels);
    }

    private static void PaintPrayerSign()
    {
        var pixels = new Color[Size * Size];
        // Two triangles, one pointing up and one down, make the star.
        foreach (float firstCorner in new[] { QuarterTurn, -QuarterTurn })
        {
            for (int corner = 0; corner < TriangleCorners; corner++)
            {
                DrawSignLine(pixels, StarCorner(firstCorner, corner), StarCorner(firstCorner, corner + 1));
            }
        }
        for (int i = 0; i < SignLetters.Length; i++)
        {
            float left = FirstLetterLeft - i * LetterStep - (i >= LettersInFirstWord ? SpaceBetweenWords : 0f);
            Vector2 box = new Vector2(left, LettersBottom);
            float[] letter = SignLetters[i];
            for (int n = 0; n < letter.Length; n += NumbersInLine)
            {
                DrawSignLine(pixels,
                    box + LetterPoint(letter, n),
                    box + LetterPoint(letter, n + NumbersInPoint));
            }
        }
        Save("PrayerSign.png", pixels);
    }

    /// <summary>A point of a letter, from the corner of its box. Its x is at the given place in the list, and its y is right after it.</summary>
    private static Vector2 LetterPoint(float[] letter, int place)
    {
        return Vector2.Scale(new Vector2(letter[place], letter[place + 1]), LetterSize);
    }

    private static Vector2 StarCorner(float firstCorner, int corner)
    {
        float angle = firstCorner + corner * FullTurn / TriangleCorners;
        return StarCenter + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * StarRadius;
    }

    /// <summary>A line of the sign: scratched a few times side by side, so it is thick enough to be seen from far.</summary>
    private static void DrawSignLine(Color[] pixels, Vector2 from, Vector2 to)
    {
        for (int i = 0; i < SignLineRepeats; i++)
        {
            Vector2 shift = Vector2.one * (i * SignLineShift);
            DrawScratch(pixels, from + shift, to + shift, SignScratchColor);
        }
    }

    /// <summary>Draws one scratched line into a see-through picture. The ends are given from 0 to 1 across the picture.</summary>
    private static void DrawScratch(Color[] pixels, Vector2 from, Vector2 to, Color color)
    {
        Vector2 a = from * Size;
        Vector2 b = to * Size;
        int steps = Mathf.CeilToInt(Vector2.Distance(a, b));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = Vector2.Lerp(a, b, (float)i / steps);
            for (int dy = -ScratchReach; dy <= ScratchReach; dy++)
            {
                for (int dx = -ScratchReach; dx <= ScratchReach; dx++)
                {
                    int x = Mathf.RoundToInt(point.x) + dx;
                    int y = Mathf.RoundToInt(point.y) + dy;
                    if (x < 0 || x >= Size || y < 0 || y >= Size)
                    {
                        continue;
                    }
                    // The line is solid in its middle and fades out at its edge.
                    float alpha = Mathf.Clamp01(ScratchHalfWidth - new Vector2(dx, dy).magnitude) * ScratchOpacity;
                    if (alpha > pixels[y * Size + x].a)
                    {
                        pixels[y * Size + x] = new Color(color.r, color.g, color.b, alpha);
                    }
                }
            }
        }
    }

    // ---------------------------------------------------------------- the noise

    /// <summary>
    /// 0 when x is below "low", 1 when it is above "high", and a soft S-shaped rise between them.
    /// (Unity's own Mathf.SmoothStep is a different thing: it blends between two numbers.)
    /// </summary>
    private static float Ramp(float low, float high, float x)
    {
        float t = Mathf.Clamp01((x - low) / (high - low));
        return t * t * (RampCurveBase - RampCurveSlope * t);
    }

    private static Color Tint(Color color, float shade)
    {
        return new Color(Mathf.Clamp01(color.r * shade), Mathf.Clamp01(color.g * shade), Mathf.Clamp01(color.b * shade), 1f);
    }

    /// <summary>1 exactly on a whole number of "position", falling to 0 at "width" away from it. Used for grooves and gaps.</summary>
    private static float Line(float position, float width)
    {
        float distance = Mathf.Abs(Mathf.Repeat(position + Proportions.Half, 1f) - Proportions.Half);
        return 1f - Ramp(0f, width, distance);
    }

    /// <summary>A bump in the middle of every cell of a grid, kept only near the edges of the texture: the rivets of the door.</summary>
    private static float Rivets(float u, float v)
    {
        float x = Mathf.Repeat(u * RivetGrid, 1f) - Proportions.Half;
        float y = Mathf.Repeat(v * RivetGrid, 1f) - Proportions.Half;
        bool nearEdge = u < RivetEdgeLow || u > RivetEdgeHigh || v < RivetEdgeLow || v > RivetEdgeHigh;
        float distance = new Vector2(x, y).magnitude;
        return nearEdge ? 1f - Ramp(RivetInnerRadius, RivetOuterRadius, distance) : 0f;
    }

    /// <summary>A repeatable "random" number from 0 to 1 for a grid point. The same input always gives the same number.</summary>
    private static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * HashPrimeX + y * HashPrimeY + seed * HashPrimeSeed);
            h = (h ^ (h >> HashFirstShift)) * HashPrimeMix;
            return ((h ^ (h >> HashSecondShift)) & HashMask) / (float)HashMask;
        }
    }

    /// <summary>
    /// Smooth noise that repeats: random numbers on a grid of "cells" by "cells" points across the texture, blended softly between the points.
    /// The grid wraps around, so the right edge continues into the left edge.
    /// </summary>
    private static float Noise(float u, float v, int cells, int seed)
    {
        float x = u * cells;
        float y = v * cells;
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        float tx = Mathf.SmoothStep(0f, 1f, x - x0);
        float ty = Mathf.SmoothStep(0f, 1f, y - y0);
        int xa = ((x0 % cells) + cells) % cells;
        int ya = ((y0 % cells) + cells) % cells;
        int xb = (xa + 1) % cells;
        int yb = (ya + 1) % cells;
        float bottom = Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx);
        float top = Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx);
        return Mathf.Lerp(bottom, top, ty);
    }

    /// <summary>Several layers of noise, each twice as fine and half as strong as the one before. It gives a natural, cloudy look.</summary>
    private static float Fbm(float u, float v, int cells, int layers, int seed)
    {
        float sum = 0f;
        float strength = FirstLayerStrength;
        float total = 0f;
        for (int i = 0; i < layers; i++)
        {
            sum += Noise(u, v, cells, seed + i) * strength;
            total += strength;
            cells *= LayerCellGrowth;
            strength *= LayerStrengthFalloff;
        }
        return sum / total;
    }

    /// <summary>Noise that changes quickly along u and slowly along v: streaks. Used for damp on walls, scratches and wood grain.</summary>
    private static float StretchedNoise(float u, float v, int cells, int layers, int seed)
    {
        float sum = 0f;
        float strength = FirstLayerStrength;
        float total = 0f;
        for (int i = 0; i < layers; i++)
        {
            // The grid has fewer points along v, so the pattern is longer that way.
            sum += StretchedSample(u, v, cells, Math.Max(1, cells / StretchFactor), seed + i) * strength;
            total += strength;
            cells *= LayerCellGrowth;
            strength *= LayerStrengthFalloff;
        }
        return sum / total;
    }

    /// <summary>The same blend as Noise, on a grid that has a different number of points along u and along v.</summary>
    private static float StretchedSample(float u, float v, int cellsU, int cellsV, int seed)
    {
        float x = u * cellsU;
        float y = v * cellsV;
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        float tx = Mathf.SmoothStep(0f, 1f, x - x0);
        float ty = Mathf.SmoothStep(0f, 1f, y - y0);
        int xa = ((x0 % cellsU) + cellsU) % cellsU;
        int ya = ((y0 % cellsV) + cellsV) % cellsV;
        int xb = (xa + 1) % cellsU;
        int yb = (ya + 1) % cellsV;
        float bottom = Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx);
        float top = Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx);
        return Mathf.Lerp(bottom, top, ty);
    }
}
