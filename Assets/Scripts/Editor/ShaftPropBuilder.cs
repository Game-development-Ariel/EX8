using UnityEngine;

/// <summary>
/// Builds the things that belong to the hidden way of day 23: the stones in the wall of the cell, the blanket on its rope,
/// the box of food and the folding spade, and the piles of crates and the low tables of the big rooms. Sizes are in meters.
/// </summary>
public static class ShaftPropBuilder
{
    // ---- the stones that close the shaft: rows of rough stones, a little different from each other
    private const int StoneRows = 5;
    private const int StonesInRow = 5;
    private const float StoneDepth = 0.35f;
    private const float SmallestStonePart = 0.8f;
    private const float StoneSizeChange = 0.3f;
    private const float StoneTilt = 9f;
    private const int StoneSeed = 23; // A fixed seed, so the wall looks the same every time the level is built.
    private static readonly Color StoneTint = new Color(0.62f, 0.6f, 0.56f);
    private const float StoneSmoothness = 0.05f;

    // The first gap: a dark hole between the stones, low in the wall.
    private static readonly Vector3 GapSize = new Vector3(0.55f, 0.42f, 0.02f);
    private const float GapHeight = 0.55f;
    private const float GapInFront = 0.24f;
    private static readonly Color GapColor = new Color(0.01f, 0.01f, 0.01f);

    // ---- the blanket: folds that hang from a rope, like the cloth over the tunnel he digs later
    private const int Folds = 9;
    private const float BlanketHeight = 1.42f;
    private const float BlanketAboveFloor = 0.02f;
    private const float FoldThickness = 0.05f;
    private const float FoldOverlap = 1.15f;
    private const float FoldTurn = 11f;
    private const float AsideTurn = 62f;
    // Pushed aside, the blanket keeps this part of its width, at one side of the hole.
    private const float AsideWidthPart = 0.2f;
    private const float RopeThickness = 0.02f;
    private const float QuarterTurn = 90f;
    private static readonly Color BlanketColor = new Color(0.36f, 0.35f, 0.4f);
    private const float ClothSmoothness = 0.05f;
    // The blanket hangs this far in front of the wall.
    private const float BlanketInFront = 0.14f;

    // ---- the box of food: four boards, a bottom, and a lid that leans open
    private static readonly Vector3 BoxSize = new Vector3(0.6f, 0.34f, 0.42f);
    private const float BoardThickness = 0.03f;
    private const float LidTurn = -105f;

    // ---- the folding spade
    private static readonly Vector3 SpadeHandleSize = new Vector3(0.03f, 0.24f, 0.03f);
    private static readonly Vector3 SpadeGripSize = new Vector3(0.12f, 0.03f, 0.03f);
    private static readonly Vector3 SpadeBladeSize = new Vector3(0.16f, 0.22f, 0.012f);
    private static readonly Color SpadeHandleColor = new Color(0.22f, 0.26f, 0.16f);
    private const float SpadeLean = 24f;
    private const float SpadeFromWall = 0.42f;
    private static readonly Color SpadeGlowColor = new Color(1f, 0.85f, 0.6f);
    private const float SpadeGlowRange = 2.4f;
    private const float SpadeGlowIntensity = 0.8f;
    private const float SpadeGlowHeight = 0.6f;

    // ---- crates and tables of the big rooms
    private static readonly Vector3 BigCrateSize = new Vector3(1.3f, 0.95f, 1.3f);
    private static readonly Vector3 SmallCrateSize = new Vector3(1f, 0.8f, 1.05f);
    private const float SmallCrateTurn = 14f;
    private static readonly Vector3 TableTop = new Vector3(1.5f, 0.06f, 0.9f);
    private const float TableHeight = 0.72f;
    private const float TableLeg = 0.07f;

    /// <summary>The stones that close the way, with one box that stops the hero and the guards' eyes. The parent stands at the wall and faces the cell.</summary>
    public static GameObject Stones(Transform parent, float width, float height)
    {
        Transform stones = SetupTools.Child(parent, "Stones").transform;
        var random = new System.Random(StoneSeed);
        Material stone = GameAssets.Surface("LooseStones", "Concrete", StoneTint, StoneSmoothness);
        var size = new Vector3(width / StonesInRow, height / StoneRows, StoneDepth);
        for (int row = 0; row < StoneRows; row++)
        {
            for (int column = 0; column < StonesInRow; column++)
            {
                // Every second row is moved by half a stone, like bricks.
                float shift = row % Proportions.EvenAndOdd == 0 ? 0f : size.x * Proportions.Half;
                float x = (column - (StonesInRow - 1) * Proportions.Half) * size.x + shift - size.x * Proportions.Half * Proportions.Half;
                float part = SmallestStonePart + StoneSizeChange * (float)random.NextDouble();
                PropBuilder.Shape(stones, "Stone", PrimitiveType.Cube, new Vector3(x, (row + Proportions.Half) * size.y, 0f), size * part, stone)
                    .transform.localRotation = Quaternion.Euler(Tilt(random), Tilt(random), Tilt(random));
            }
        }
        Block(stones, new Vector3(width, height, StoneDepth), height * Proportions.Half);
        return stones.gameObject;
    }

    private static float Tilt(System.Random random)
    {
        return ((float)random.NextDouble() - Proportions.Half) * StoneTilt;
    }

    /// <summary>The dark hole that is seen from the moment the first stones are loose.</summary>
    public static GameObject Gap(Transform parent)
    {
        return PropBuilder.Shape(parent, "First Gap", PrimitiveType.Cube, new Vector3(0f, GapHeight, GapInFront), GapSize, GameAssets.Plain("Gap", GapColor));
    }

    /// <summary>The blanket over the hole. It hides it, and stops the hero until he pushes it aside.</summary>
    public static GameObject Blanket(Transform parent, float width)
    {
        GameObject blanket = Curtain(parent, "Blanket", width, 1f, FoldTurn);
        Block(blanket.transform, new Vector3(width, BlanketHeight, FoldThickness), BlanketHeight * Proportions.Half);
        return blanket;
    }

    /// <summary>The same blanket, pushed to one side of the hole.</summary>
    public static GameObject BlanketAside(Transform parent, float width)
    {
        return Curtain(parent, "Blanket Aside", width, AsideWidthPart, AsideTurn);
    }

    /// <summary>The rope the blanket hangs on, from one side of the hole to the other.</summary>
    public static void Rope(Transform parent, float width)
    {
        // A cylinder primitive is 2 units long, so its Y scale is half its length.
        PropBuilder.Shape(parent, "Rope", PrimitiveType.Cylinder, new Vector3(0f, BlanketAboveFloor + BlanketHeight, BlanketInFront),
            new Vector3(RopeThickness, width * Proportions.Half, RopeThickness), PropBuilder.CableBlack).transform.localRotation = Quaternion.Euler(0f, 0f, QuarterTurn);
    }

    private static GameObject Curtain(Transform parent, string name, float width, float widthPart, float turn)
    {
        Transform curtain = SetupTools.Child(parent, name).transform;
        curtain.localPosition = Vector3.forward * BlanketInFront;
        Material cloth = GameAssets.Surface("Blanket", "Cloth", BlanketColor, ClothSmoothness);
        float foldWidth = width / Folds;
        for (int i = 0; i < Folds; i++)
        {
            // From one side of the hole. A gathered blanket takes only a part of the way to the other side.
            float x = -width * Proportions.Half + (i + Proportions.Half) * foldWidth * widthPart;
            PropBuilder.Shape(curtain, "Fold", PrimitiveType.Cube, new Vector3(x, BlanketAboveFloor + BlanketHeight * Proportions.Half, 0f),
                new Vector3(foldWidth * FoldOverlap, BlanketHeight, FoldThickness), cloth).transform.localRotation = Quaternion.Euler(0f, Waves.Alternate(i) * turn, 0f);
        }
        return curtain.gameObject;
    }

    private static void Block(Transform thing, Vector3 size, float middle)
    {
        BoxCollider box = thing.gameObject.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * middle;
        thing.gameObject.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
    }

    /// <summary>The hero's box, open, against the wall of the anchor.</summary>
    public static void FoodBox(Transform anchor)
    {
        Transform box = SetupTools.Child(anchor, "Box").transform;
        box.localPosition = Vector3.forward * (BoxSize.z * Proportions.Half + BoardThickness);
        PropBuilder.Shape(box, "Bottom", PrimitiveType.Cube, Vector3.up * (BoardThickness * Proportions.Half), new Vector3(BoxSize.x, BoardThickness, BoxSize.z), PropBuilder.Wood);
        foreach (float side in new[] { -1f, 1f })
        {
            PropBuilder.Shape(box, "Long Side", PrimitiveType.Cube, new Vector3(0f, BoxSize.y * Proportions.Half, side * BoxSize.z * Proportions.Half),
                new Vector3(BoxSize.x, BoxSize.y, BoardThickness), PropBuilder.Wood);
            PropBuilder.Shape(box, "Short Side", PrimitiveType.Cube, new Vector3(side * BoxSize.x * Proportions.Half, BoxSize.y * Proportions.Half, 0f),
                new Vector3(BoardThickness, BoxSize.y, BoxSize.z), PropBuilder.Wood);
        }
        // The hinge of the lid is at the top of the side next to the wall.
        Transform hinge = SetupTools.Child(box, "Lid").transform;
        hinge.localPosition = new Vector3(0f, BoxSize.y, -BoxSize.z * Proportions.Half);
        hinge.localRotation = Quaternion.Euler(LidTurn, 0f, 0f);
        PropBuilder.Shape(hinge, "Board", PrimitiveType.Cube, Vector3.forward * (BoxSize.z * Proportions.Half), new Vector3(BoxSize.x, BoardThickness, BoxSize.z), PropBuilder.Wood);
        BoxCollider block = box.gameObject.AddComponent<BoxCollider>();
        block.size = BoxSize;
        block.center = Vector3.up * (BoxSize.y * Proportions.Half);
    }

    /// <summary>The folding spade, leaning where someone left it, with a weak light on it. Returns what is hidden when he takes it.</summary>
    public static GameObject SpadeOnTheGround(Transform place)
    {
        GameObject toTake = SetupTools.Child(place, "Folding Spade");
        Transform spade = SetupTools.Child(toTake.transform, "Spade").transform;
        spade.localPosition = Vector3.left * SpadeFromWall;
        spade.localRotation = Quaternion.Euler(0f, 0f, SpadeLean);
        Material handle = GameAssets.Plain("SpadeHandle", SpadeHandleColor);
        float handleHeight = SpadeBladeSize.y + SpadeHandleSize.y;
        PropBuilder.Shape(spade, "Blade", PrimitiveType.Cube, Vector3.up * (SpadeBladeSize.y * Proportions.Half), SpadeBladeSize, PropBuilder.Metal);
        PropBuilder.Shape(spade, "Handle", PrimitiveType.Cylinder, Vector3.up * handleHeight, SpadeHandleSize, handle);
        PropBuilder.Shape(spade, "Grip", PrimitiveType.Cube, Vector3.up * (handleHeight + SpadeHandleSize.y), SpadeGripSize, handle);
        PropBuilder.Glow(toTake.transform, SpadeGlowColor, SpadeGlowRange, SpadeGlowIntensity).transform.localPosition = Vector3.up * SpadeGlowHeight;
        return toTake;
    }

    /// <summary>A pile of crates in the middle of a tile, taller than the hero: it hides whoever stands behind it.</summary>
    public static void CratePile(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform pile = SetupTools.Child(parent, "Crate Pile").transform;
        pile.position = layout.TileCenter(tile);
        LevelPropBuilder.Solid(PropBuilder.Shape(pile, "Big Crate", PrimitiveType.Cube, Vector3.up * (BigCrateSize.y * Proportions.Half), BigCrateSize, PropBuilder.Wood));
        GameObject small = PropBuilder.Shape(pile, "Small Crate", PrimitiveType.Cube, Vector3.up * (BigCrateSize.y + SmallCrateSize.y * Proportions.Half), SmallCrateSize, PropBuilder.Wood);
        small.transform.localRotation = Quaternion.Euler(0f, SmallCrateTurn, 0f);
        LevelPropBuilder.Solid(small);
    }

    /// <summary>A table. Nobody walks through it, and everybody sees over it, so its box is not on the walls' layer.</summary>
    public static void LowTable(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform table = SetupTools.Child(parent, "Table").transform;
        table.position = layout.TileCenter(tile);
        PropBuilder.Shape(table, "Top", PrimitiveType.Cube, Vector3.up * TableHeight, TableTop, PropBuilder.Wood);
        foreach (float x in new[] { -1f, 1f })
        {
            foreach (float z in new[] { -1f, 1f })
            {
                var place = new Vector3(x * (TableTop.x * Proportions.Half - TableLeg), TableHeight * Proportions.Half, z * (TableTop.z * Proportions.Half - TableLeg));
                PropBuilder.Shape(table, "Leg", PrimitiveType.Cube, place, new Vector3(TableLeg, TableHeight, TableLeg), PropBuilder.Wood);
            }
        }
        BoxCollider box = table.gameObject.AddComponent<BoxCollider>();
        box.size = new Vector3(TableTop.x, TableHeight, TableTop.z);
        box.center = Vector3.up * (TableHeight * Proportions.Half);
    }
}
