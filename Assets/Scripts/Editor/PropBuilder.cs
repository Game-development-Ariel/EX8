using UnityEngine;

/// <summary>
/// Builds the things that stand in the tunnel, each from a few simple shapes: the hanging bulbs, the mattress, the bucket,
/// the journal, the marks on the wall, the door, the crates with the water, the puddle, and the pipes and cables along the corridors.
/// Sizes are in meters.
/// </summary>
public static class PropBuilder
{
    // ---- bulbs
    private static readonly Color BulbLight = new Color(1f, 0.82f, 0.6f);
    // Brighter than white (above 1), so the bloom effect makes the glass glow.
    private static readonly Color BulbGlass = new Color(3f, 2.1f, 1.1f);
    private const float BulbRange = 9f;
    private const float BulbIntensity = 3.4f;
    private const float BulbDrop = 0.5f;        // How far below the ceiling the bulb hangs.
    private const float BulbSize = 0.09f;
    private const float WireThickness = 0.012f;
    private const float HaloSize = 0.9f;
    public const string HaloName = "Halo";
    private static readonly Color HaloColor = new Color(1f, 0.7f, 0.4f, 0.22f);
    private const float HumVolume = 0.12f;
    private const float HumMaxDistance = 6f;

    // ---- the cell
    private static readonly Vector3 MattressSize = new Vector3(0.85f, 0.12f, 1.85f);
    // The pillow lies at the head of the mattress, turned a little.
    private static readonly Vector3 PillowSize = new Vector3(0.5f, 0.1f, 0.3f);
    private const float PillowForward = 0.7f;
    private const float PillowTurn = 8f;
    // The blanket lies over the foot of the mattress, thrown a little crooked.
    private static readonly Vector3 BlanketSize = new Vector3(0.8f, 0.05f, 0.9f);
    private static readonly Color BlanketColor = new Color(0.25f, 0.24f, 0.26f);
    private const float BlanketSideways = 0.03f;
    private const float BlanketForward = -0.4f;
    private const float BlanketTurn = -6f;
    private const float BlanketTilt = 2f;
    // The bucket stands this far from the middle of its tile, in the corner.
    private static readonly Vector3 BucketSize = new Vector3(0.3f, 0.16f, 0.3f);
    private const float BucketSideways = -0.35f;
    private const float BucketForward = -0.3f;
    // The journal, a loose page next to it, and a weak light above them.
    private static readonly Vector3 JournalSize = new Vector3(0.2f, 0.03f, 0.28f);
    private static readonly Color JournalCover = new Color(0.3f, 0.16f, 0.1f);
    private const float JournalTurn = 25f;
    private static readonly Color PaperColor = new Color(0.85f, 0.8f, 0.65f);
    private static readonly Vector3 PagePlace = new Vector3(0.22f, 0.005f, 0.08f);
    private static readonly Vector3 PageSize = new Vector3(0.15f, 0.004f, 0.21f);
    private const float PageTurn = -15f;
    private const float JournalGlowRange = 2.2f;
    private const float JournalGlowIntensity = 0.45f;
    private const float JournalGlowHeight = 0.4f;
    // The marks on the wall, a little to the side of the tile's middle.
    private static readonly Vector2 TallySize = new Vector2(1.1f, 0.9f);
    private const float TallyHeight = 1.25f;
    private const float TallySideways = 0.3f;
    // The sign of a place to pray, at the height of the eyes.
    private static readonly Vector2 PrayerSignSize = new Vector2(0.9f, 0.9f);
    private const float PrayerSignHeight = 1.4f;
    // A decal floats this far in front of its wall, so the two don't flicker through each other.
    private const float DecalGap = 0.01f;

    // ---- the door
    private const float DoorThickness = 0.07f;
    private static readonly Vector3 HandleSize = new Vector3(0.12f, 0.04f, 0.2f);
    private const float HandleHeight = 1.05f;
    private const float HandleFromEdge = 0.2f; // How far the handle is from the edge of the door that opens.
    private static readonly Vector3 HatchSize = new Vector3(0.09f, 0.22f, 0.4f);
    private const float HatchHeight = 1.55f;
    private const float QuarterTurn = 90f; // In degrees.

    // ---- the water
    private static readonly Vector3 CrateSize = new Vector3(0.7f, 0.6f, 0.7f);
    private const float CrateTurn = 12f;
    // The small crate stands next to the big one, turned the other way.
    private static readonly Vector3 SmallCrateSize = new Vector3(0.45f, 0.4f, 0.5f);
    private const float SmallCrateSideways = 0.1f;
    private const float SmallCrateForward = 0.55f;
    private const float SmallCrateTurn = -20f;
    private static readonly Vector3 BottleSize = new Vector3(0.09f, 0.13f, 0.09f);
    private static readonly Vector3 BottleCapSize = new Vector3(0.04f, 0.015f, 0.04f);
    private static readonly Color WaterColor = new Color(0.55f, 0.95f, 1.5f); // Blue above 1, so it glows a little.
    private static readonly Color WaterGlow = new Color(0.55f, 0.8f, 1f);
    private const float WaterGlowRange = 3.5f;
    private const float WaterGlowIntensity = 0.9f;
    private const float WaterGlowHeight = 0.35f; // Above the foot of the bottle.

    // ---- pipes and cables
    private const float PipeThickness = 0.09f;
    private const float PipeHeight = 0.35f;
    private const float CableThickness = 0.025f;
    private const float CableHeight = 1.6f;
    private static readonly Color CableColor = new Color(0.05f, 0.05f, 0.05f);

    // ---- the puddle
    private static readonly Color PuddleColor = new Color(0.03f, 0.035f, 0.04f);
    private const float PuddleSmoothness = 0.95f;
    private const float PuddleSize = 1.1f;
    private const float PuddleThickness = 0.003f;
    private const float PuddleNarrowing = 0.7f; // The puddle is this much narrower one way, so it is not a perfect circle.
    private const float PuddleSideways = 0.1f;
    private const float PuddleForward = -0.2f;
    private const float PuddleTurn = 30f;

    // ---- how shiny the materials are (0 is chalk, 1 is a mirror)
    private const float MetalSmoothness = 0.45f;
    private const float WoodSmoothness = 0.2f;
    private const float ClothSmoothness = 0.05f;

    public static Material Metal => GameAssets.Surface("Metal", "Metal", Color.white, MetalSmoothness);
    public static Material Wood => GameAssets.Surface("Wood", "Wood", Color.white, WoodSmoothness);
    public static Material Cloth => GameAssets.Surface("Cloth", "Cloth", Color.white, ClothSmoothness);
    public static Material CableBlack => GameAssets.Plain("Cable", CableColor);

    /// <summary>A child with a primitive shape and no collider. The position is relative to the parent.</summary>
    public static GameObject Shape(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<MeshRenderer>().sharedMaterial = material;
        return shape;
    }

    /// <summary>A weak light with no shadows, for a small thing that should be noticed in the dark.</summary>
    public static Light Glow(Transform parent, Color color, float range, float intensity)
    {
        Light glow = SetupTools.Child(parent, "Glow").AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = color;
        glow.range = range;
        glow.intensity = intensity;
        return glow;
    }

    /// <summary>
    /// A bulb that hangs from the ceiling on a wire: the glass, the light with its flicker, and a soft halo.
    /// Shadows cost a lot for a light that shines all around, so a level with many bulbs builds most of them without.
    /// </summary>
    public static void Bulb(Transform parent, Vector3 floorPlace, float ceilingHeight, bool castShadows = true)
    {
        GameObject bulb = SetupTools.Child(parent, "Bulb");
        bulb.transform.position = floorPlace + Vector3.up * (ceilingHeight - BulbDrop);

        // A cylinder primitive is 2 units tall, so its Y scale is half the length of the wire.
        Shape(bulb.transform, "Wire", PrimitiveType.Cylinder, Vector3.up * (BulbDrop * Proportions.Half),
            new Vector3(WireThickness, BulbDrop * Proportions.Half, WireThickness), GameAssets.Plain("Cable", CableColor));
        Shape(bulb.transform, "Glass", PrimitiveType.Sphere, Vector3.zero, Vector3.one * BulbSize, GameAssets.Glowing("BulbGlass", BulbGlass));

        GameObject halo = Shape(bulb.transform, HaloName, PrimitiveType.Quad, Vector3.zero, Vector3.one * HaloSize,
            GameAssets.Additive("Halo", GameAssets.GlowTexture, HaloColor));
        halo.AddComponent<Billboard>();

        Light light = bulb.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = BulbLight;
        light.range = BulbRange;
        light.intensity = BulbIntensity;
        light.shadows = castShadows ? LightShadows.Soft : LightShadows.None;
        bulb.AddComponent<LightFlicker>();
    }

    /// <summary>The quiet hum of a bulb. Only the tutorial has it: in the levels the music is the bed of the sound.</summary>
    public static void AddHum(GameObject bulb)
    {
        AudioSource hum = bulb.AddComponent<AudioSource>();
        hum.clip = GameAssets.Sound("CameraHum");
        hum.loop = true;
        hum.volume = HumVolume;
        hum.spatialBlend = 1f; // A 3D sound: it is heard only near the bulb.
        hum.rolloffMode = AudioRolloffMode.Linear;
        hum.maxDistance = HumMaxDistance;
        // The hum starts when the opening film ends. During the film the tunnel is silent.
        hum.playOnAwake = false;
        SetupTools.SetField(bulb.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);
    }

    public static void MattressShapes(Transform mattress)
    {
        Shape(mattress, "Mattress", PrimitiveType.Cube, Vector3.up * (MattressSize.y * Proportions.Half), MattressSize, Cloth);
        Shape(mattress, "Pillow", PrimitiveType.Cube, new Vector3(0f, MattressSize.y + PillowSize.y * Proportions.Half, PillowForward), PillowSize, Cloth)
            .transform.localRotation = Quaternion.Euler(0f, PillowTurn, 0f);
        Shape(mattress, "Blanket", PrimitiveType.Cube, new Vector3(BlanketSideways, MattressSize.y + BlanketSize.y * Proportions.Half, BlanketForward), BlanketSize,
            GameAssets.Plain("Blanket", BlanketColor)).transform.localRotation = Quaternion.Euler(0f, BlanketTurn, BlanketTilt);
    }

    public static void Bucket(Transform parent, Vector3 floorPlace)
    {
        GameObject bucket = Shape(parent, "Bucket", PrimitiveType.Cylinder, Vector3.zero, BucketSize, Metal);
        // The tile's corner, against the walls, and not its middle.
        bucket.transform.position = floorPlace + new Vector3(BucketSideways, BucketSize.y, BucketForward);
    }

    public static void JournalShapes(Transform journal)
    {
        Shape(journal, "Cover", PrimitiveType.Cube, Vector3.up * (JournalSize.y * Proportions.Half), JournalSize, GameAssets.Plain("JournalCover", JournalCover))
            .transform.localRotation = Quaternion.Euler(0f, JournalTurn, 0f);
        // A loose page next to it catches the light and the eye.
        Shape(journal, "Page", PrimitiveType.Cube, PagePlace, PageSize, GameAssets.Plain("Paper", PaperColor))
            .transform.localRotation = Quaternion.Euler(0f, PageTurn, 0f);
        Glow(journal, PaperColor, JournalGlowRange, JournalGlowIntensity).transform.localPosition = Vector3.up * JournalGlowHeight;
    }

    /// <summary>The marks scratched on the wall north of a tile: a see-through picture just in front of the concrete.</summary>
    public static void TallyMarks(Transform parent, LevelLayout layout, Vector3 floorPlace)
    {
        // A quad primitive is seen from its -Z side, and the hero looks north (+Z) at this wall, so it needs no turning.
        GameObject marks = Shape(parent, "Tally Marks", PrimitiveType.Quad, Vector3.zero, new Vector3(TallySize.x, TallySize.y, 1f),
            GameAssets.Decal("TallyMarks", "TallyMarks"));
        marks.transform.position = floorPlace + new Vector3(TallySideways, TallyHeight, layout.tileSize * Proportions.Half - DecalGap);
    }

    /// <summary>
    /// The tally marks on a wall tile, on its face toward the open tile next to it: the marks of the captives who were here before.
    /// </summary>
    public static void TallyMarksOnWall(Transform parent, LevelLayout layout, Vector2Int wallTile)
    {
        PictureOnWall(parent, "Tally Marks", TallySize, TallyHeight, layout, wallTile, LevelLayout.WorldDirection(layout.FirstOpenSide(wallTile)));
    }

    /// <summary>
    /// The sign of a place to pray, on the face of a wall tile toward the place: a star of David and the words of the
    /// captives who were here before, "quiet here" in Hebrew.
    /// </summary>
    public static Transform PrayerSignOnWall(Transform parent, LevelLayout layout, Vector2Int wallTile, Vector2Int place)
    {
        Vector3 toPlace = (layout.TileCenter(place) - layout.TileCenter(wallTile)).normalized;
        return PictureOnWall(parent, "Prayer Sign", PrayerSignSize, PrayerSignHeight, layout, wallTile, toPlace);
    }

    /// <summary>A scratched picture on one face of a wall tile. The name without spaces is the name of its texture.</summary>
    private static Transform PictureOnWall(Transform parent, string name, Vector2 size, float height, LevelLayout layout, Vector2Int wallTile, Vector3 toOpen)
    {
        string texture = name.Replace(" ", "");
        GameObject picture = Shape(parent, name, PrimitiveType.Quad, Vector3.zero, new Vector3(size.x, size.y, 1f), GameAssets.Decal(texture, texture));
        // A quad is seen from its -Z side, so its -Z must face the open tile, where the player stands.
        picture.transform.SetPositionAndRotation(
            layout.TileCenter(wallTile) + toOpen * (layout.tileSize * Proportions.Half + DecalGap) + Vector3.up * height, Quaternion.LookRotation(-toOpen));
        return picture.transform;
    }

    /// <summary>
    /// The cell door: a metal panel with a handle and a closed hatch. The returned object is the hinge, at one edge of the doorway.
    /// If there are walls north and south of the door, people pass east-west and the panel lies along Z.
    /// </summary>
    public static GameObject Door(LevelLayout layout, Vector2Int place, string name = "Cell Door")
    {
        bool passEastWest = layout.IsWall(place.x, place.y - 1) && layout.IsWall(place.x, place.y + 1);
        float half = layout.tileSize * Proportions.Half;
        float height = TunnelBuilder.DoorHeight;

        var hinge = new GameObject(name);
        // The panel is built along the hinge's own Z. For a north-south passage the hinge is turned a quarter circle.
        hinge.transform.rotation = Quaternion.Euler(0f, passEastWest ? 0f : QuarterTurn, 0f);
        hinge.transform.position = layout.TileCenter(place.x, place.y) + hinge.transform.forward * half;

        GameObject panel = Shape(hinge.transform, "Panel", PrimitiveType.Cube, new Vector3(0f, height * Proportions.Half, -half),
            new Vector3(DoorThickness, height, layout.tileSize), Metal);
        // The panel keeps a collider on the walls layer, so a closed door stops the hero and hides him from the guard.
        panel.AddComponent<BoxCollider>();
        panel.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);

        // The handle and the hatch are on the far edge from the hinge, on both faces of the door.
        foreach (float face in new[] { 1f, -1f })
        {
            float outward = face * (DoorThickness * Proportions.Half + HandleSize.y * Proportions.Half);
            Shape(hinge.transform, "Handle", PrimitiveType.Cube, new Vector3(outward, HandleHeight, -layout.tileSize + HandleFromEdge),
                new Vector3(HandleSize.y, HandleSize.x, HandleSize.z), GameAssets.Plain("Cable", CableColor));
        }
        Shape(hinge.transform, "Hatch", PrimitiveType.Cube, new Vector3(0f, HatchHeight, -half), HatchSize, GameAssets.Plain("Cable", CableColor));
        return hinge;
    }

    /// <summary>Two aid crates with the water bottle standing on the bigger one. The crates block the way like real crates.</summary>
    public static GameObject WaterOnCrates(Vector3 floorPlace, out GameObject visibleBottle)
    {
        var water = new GameObject("Water Bottle");
        water.transform.position = floorPlace;

        GameObject crate = Shape(water.transform, "Crate", PrimitiveType.Cube, Vector3.up * (CrateSize.y * Proportions.Half), CrateSize, Wood);
        crate.transform.localRotation = Quaternion.Euler(0f, CrateTurn, 0f);
        crate.AddComponent<BoxCollider>();
        GameObject small = Shape(water.transform, "Small Crate", PrimitiveType.Cube, new Vector3(SmallCrateSideways, SmallCrateSize.y * Proportions.Half, SmallCrateForward), SmallCrateSize, Wood);
        small.transform.localRotation = Quaternion.Euler(0f, SmallCrateTurn, 0f);
        small.AddComponent<BoxCollider>();

        visibleBottle = SetupTools.Child(water.transform, "Visible Bottle");
        visibleBottle.transform.localPosition = Vector3.up * CrateSize.y;
        BottleShapes(visibleBottle.transform);
        Glow(visibleBottle.transform, WaterGlow, WaterGlowRange, WaterGlowIntensity).transform.localPosition = Vector3.up * WaterGlowHeight;
        return water;
    }

    /// <summary>The bottle itself: the water, glowing a little, and a cap. It stands on its parent's position.</summary>
    public static void BottleShapes(Transform parent)
    {
        BottleShapes(parent, GameAssets.Glowing("Water", WaterColor), GameAssets.Plain("Paper", PaperColor));
    }

    /// <summary>The bottle in other materials: the one in the hero's hand doesn't glow, because it is right at his eyes.</summary>
    public static void BottleShapes(Transform parent, Material water, Material cap)
    {
        // A cylinder primitive is 2 units tall, so the Y scale is half the bottle's height.
        Shape(parent, "Water", PrimitiveType.Cylinder, Vector3.up * BottleSize.y, BottleSize, water);
        Shape(parent, "Cap", PrimitiveType.Cylinder, Vector3.up * (BottleSize.y * Proportions.CylinderHeight + BottleCapSize.y), BottleCapSize, cap);
    }

    public static void Puddle(Transform parent, Vector3 floorPlace)
    {
        // Almost black and very smooth, so it mirrors the lights like still water.
        Material water = GameAssets.Plain("Puddle", PuddleColor);
        water.SetFloat(GameAssets.SmoothnessProperty, PuddleSmoothness);
        // A cylinder squashed until it is a thin round plate.
        GameObject puddle = Shape(parent, "Puddle", PrimitiveType.Cylinder, Vector3.zero, new Vector3(PuddleSize, PuddleThickness, PuddleSize * PuddleNarrowing), water);
        puddle.transform.position = floorPlace + new Vector3(PuddleSideways, PuddleThickness, PuddleForward);
        puddle.transform.rotation = Quaternion.Euler(0f, PuddleTurn, 0f);
    }

    /// <summary>
    /// A water pipe low on one wall and a cable high on the other, along one corridor tile.
    /// Tiles in a row make one long pipe, which is what makes the corridor look built and used.
    /// </summary>
    public static void PipeAndCable(Transform parent, LevelLayout layout, Vector3 floorPlace, Vector3 along)
    {
        float half = layout.tileSize * Proportions.Half;
        Vector3 sideways = Vector3.Cross(Vector3.up, along);
        // Unity's cylinder stands along Y, so it is laid down along the corridor.
        Quaternion lying = Quaternion.FromToRotation(Vector3.up, along);

        GameObject pipe = Shape(parent, "Pipe", PrimitiveType.Cylinder, Vector3.zero, new Vector3(PipeThickness, half, PipeThickness), Metal);
        pipe.transform.SetPositionAndRotation(floorPlace + sideways * (half - PipeThickness) + Vector3.up * PipeHeight, lying);

        GameObject cable = Shape(parent, "Cable", PrimitiveType.Cylinder, Vector3.zero, new Vector3(CableThickness, half, CableThickness),
            GameAssets.Plain("Cable", CableColor));
        cable.transform.SetPositionAndRotation(floorPlace - sideways * (half - CableThickness) + Vector3.up * CableHeight, lying);
    }
}
