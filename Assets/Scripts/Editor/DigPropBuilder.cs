using UnityEngine;

/// <summary>
/// Builds the shapes of the digging from a few simple shapes each: the rough face of a block of earth, the stone inside it,
/// the heap of loose earth a dug meter leaves, the sack cloth over the mouth of the tunnel, the spoon (stuck in the earth,
/// and in the hero's hand), the bulb of his lamp, and the earth and dust that fly when the spoon hits.
/// Sizes are in meters.
/// </summary>
public static class DigPropBuilder
{
    // ---- the face of a block of earth: a grid of boxes, each with its own uneven end
    private const int FaceColumns = 5;
    private const int FaceRows = 6;

    // Every box is a little wider and taller than its place in the grid, so no gap opens between two boxes.
    private const float FaceOverlap = 1.25f;

    // Every box leans a little its own way, in degrees, so the face is not a neat grid.
    private const float FaceLean = 3.5f;

    // Half of the boxes are turned upside down, so the same picture of earth is not repeated on all of them.
    private const float UpsideDown = 180f;
    private const int FaceSeed = 23; // A fixed seed, so the earth looks the same every time the level is built.

    // ---- the lumps of earth on the face: small flat clods and pebbles of many sizes, in meters
    private const int LumpsOnFace = 36;
    private const float LumpNarrowest = 0.04f;
    private const float LumpWidest = 0.13f;
    private const float LumpThinnest = 0.02f;
    private const float LumpThickest = 0.05f;
    // The lumps stay this far from the walls and the ceiling, so they don't stick through them.
    private const float LumpFromTheEdge = 0.15f;
    private const float FullTurn = 360f;

    // ---- the stone inside a meter of earth
    private static readonly Vector3 StoneSize = new Vector3(0.17f, 0.12f, 0.15f);
    private static readonly Color StoneColor = new Color(0.19f, 0.21f, 0.24f);
    private static readonly Vector3 StoneTurn = new Vector3(20f, 35f, 10f);

    // A second, smaller lump on the first one, turned another way, so the stone has no clear shape.
    private static readonly Vector3 StoneBumpSize = new Vector3(0.11f, 0.1f, 0.13f);
    private static readonly Vector3 StoneBumpPlace = new Vector3(0.04f, 0.03f, 0.01f);
    private static readonly Vector3 StoneBumpTurn = new Vector3(35f, 20f, 50f);
    // The stone sticks this far out of the earth around it.
    private const float StoneSticksOut = 0.04f;

    // ---- the heap of loose earth at the side of a dug meter
    private static readonly Vector3 HeapSize = new Vector3(0.55f, 0.32f, 0.95f);
    // The heap lies this far to the side of the middle of the tile, against the wall.
    private const float HeapToTheSide = 0.52f;
    private const float HeapTurn = 12f;

    // ---- the sack cloth over the mouth of the tunnel
    private const float ClothThickness = 0.03f;
    // The cloth is made of narrow folds, each a little wider than its share so no gap opens between two of them.
    private const int ClothFolds = 10;
    private const float FoldOverlap = 1.15f;
    // The lower edge is torn: a fold can end up to this much higher than the others, in meters.
    private const float ClothTear = 0.28f;
    // Any fraction that doesn't repeat quickly, so the tears look random.
    private const float TearSpread = 0.37f;
    // The cloth hangs from just under the ceiling and ends a little above the floor.
    private const float ClothBelowCeiling = 0.04f;
    private const float ClothAboveFloor = 0.22f;
    private const float ClothSmoothness = 0.05f;
    private static readonly Color ClothTint = new Color(0.3f, 0.29f, 0.31f); // Dark and gray, so it does not look like the sandbags.
    private const float RopeThickness = 0.035f;
    // A cylinder stands up. Turned a quarter of a circle it lies across the passage.
    private const float QuarterTurn = 90f;

    // ---- the spoon
    private static readonly Vector3 HandleSize = new Vector3(0.018f, 0.005f, 0.15f);
    private static readonly Vector3 BowlSize = new Vector3(0.05f, 0.012f, 0.07f);
    // The bowl is bent up a little from the handle, in degrees, and its edge is worn from the digging.
    private const float BowlBend = -14f;
    // Until he takes it, the spoon stands in a small mound of earth with its handle up, so it is seen from the mouth of the tunnel.
    private static readonly Vector3 SpoonMoundSize = new Vector3(0.5f, 0.3f, 0.45f);
    // Its handle leans to the side. 90 degrees would be straight up.
    private static readonly Vector3 StuckSpoonTurn = new Vector3(68f, 110f, 0f);
    private const float StuckSpoonHandleHeight = 0.4f;
    // A little bigger than the one in his hand, because it is seen from farther away.
    private const float StuckSpoonSize = 1.4f;
    // A weak light on it, like the one on the cables: behind the cloth there is no other light.
    private static readonly Color SpoonGlowColor = new Color(1f, 0.85f, 0.6f);
    private const float SpoonGlowRange = 1.6f;
    private const float SpoonGlowIntensity = 0.6f;
    private const float SpoonGlowHeight = 0.65f;

    // ---- the hero's hand and arm, as he sees them
    private static readonly Color SkinColor = new Color(0.27f, 0.2f, 0.155f);
    private static readonly Color SleeveColor = new Color(0.1f, 0.095f, 0.09f);
    private static readonly Vector3 FistSize = new Vector3(0.085f, 0.07f, 0.1f);
    // A capsule primitive is 2 units long, so this arm is 0.7 meters long: its far end is always out of the view.
    private static readonly Vector3 ArmSize = new Vector3(0.07f, 0.35f, 0.07f);
    // The arm goes from the fist back, down and out to the side, toward his shoulder.
    private static readonly Vector3 ArmPlace = new Vector3(0.05f, -0.09f, -0.36f);
    private static readonly Vector3 ArmTurn = new Vector3(76f, -8f, 0f);
    // The spoon sticks out of the front of the fist.
    private static readonly Vector3 SpoonInFist = new Vector3(0f, 0.012f, 0.05f);

    // ---- the bulb of his lamp, held low on the left
    private static readonly Vector3 BulbPlace = new Vector3(-0.38f, -0.3f, 0.55f);
    private const float BulbSize = 0.045f;
    private static readonly Color BulbColor = new Color(1.6f, 1.25f, 0.8f); // Above 1, so the glass looks lit from inside.

    // A soft glow around the glass. It is flat and faces his eyes, because it is under his head.
    private const float BulbHaloSize = 0.3f;
    private static readonly Color BulbHaloColor = new Color(1f, 0.7f, 0.4f, 0.3f);
    private static readonly Vector3 BulbBaseSize = new Vector3(0.024f, 0.03f, 0.024f);
    private static readonly Vector3 BulbBasePlace = new Vector3(0f, -0.04f, 0f);
    private static readonly Vector3 BulbFistPlace = new Vector3(0f, -0.1f, -0.01f);

    // ---- the crumbs of earth that fall from a stroke
    private const int MostCrumbs = 160;
    private const float CrumbSmallest = 0.012f;
    private const float CrumbBiggest = 0.04f;
    private const float CrumbSlowest = 0.5f;
    private const float CrumbFastest = 1.7f;
    // A crumb falls from the height of the hit to the floor in about half a second, and then it is gone.
    private const float CrumbShortestLife = 0.42f;
    private const float CrumbLongestLife = 0.52f;
    private const float CrumbSpread = 38f;
    private const float CrumbStartRadius = 0.09f;

    // ---- the dust that hangs in the lamp light
    private const int MostDust = 40;
    private static readonly Color DustColor = new Color(0.9f, 0.75f, 0.55f, 0.16f);
    private const float DustSmallest = 0.25f;
    private const float DustBiggest = 0.5f;
    private const float DustSlowest = 0.08f;
    private const float DustFastest = 0.3f;
    private const float DustShortestLife = 1.2f;
    private const float DustLongestLife = 2.2f;
    private const float DustSpread = 50f;
    private const float DustStartRadius = 0.15f;
    // The dust is at its thickest after this part of its life, and fades from then on.
    private const float DustFullAt = 0.15f;
    // The dust grows to this many times its size while it fades.
    private const float DustGrowth = 2f;
    // A negative gravity: the dust rises very slowly instead of falling.
    private const float DustGravity = -0.01f;

    private static Mesh CubeMesh => Resources.GetBuiltinResource<Mesh>("Cube.fbx");

    /// <summary>
    /// The face of a block of earth: a grid of boxes under the block, each from the far end of the tile toward the digger.
    /// The block is turned so its forward (+Z) points at the digger. Returns the boxes, for EarthBlock to move.
    /// </summary>
    public static Transform[] EarthFace(Transform block, LevelLayout layout, Material earth)
    {
        var pieces = new Transform[FaceColumns * FaceRows];
        var random = new System.Random(FaceSeed);
        float width = layout.tileSize / FaceColumns;
        float height = layout.wallHeight / FaceRows;
        for (int row = 0; row < FaceRows; row++)
        {
            for (int column = 0; column < FaceColumns; column++)
            {
                var place = new Vector3((column - (FaceColumns - 1) * Proportions.Half) * width, (row + Proportions.Half) * height, 0f);
                var size = new Vector3(width * FaceOverlap, height * FaceOverlap, layout.tileSize);
                Transform piece = PropBuilder.Shape(block, "Earth", PrimitiveType.Cube, place, size, earth).transform;
                float roll = (random.NextDouble() < Proportions.Half ? 0f : UpsideDown) + Lean(random);
                piece.localRotation = Quaternion.Euler(Lean(random), Lean(random), roll);
                pieces[row * FaceColumns + column] = piece;
            }
        }
        return pieces;
    }

    /// <summary>
    /// The lumps of earth on the face of a block: flat round clods at places spread over the face, each turned its own way.
    /// EarthBlock keeps each one at the end of the piece behind it.
    /// </summary>
    public static Transform[] EarthLumps(Transform block, LevelLayout layout, Material earth)
    {
        var lumps = new Transform[LumpsOnFace];
        var random = new System.Random(FaceSeed);
        float halfWidth = layout.tileSize * Proportions.Half - LumpFromTheEdge;
        for (int i = 0; i < LumpsOnFace; i++)
        {
            var place = new Vector3(Between(random, -halfWidth, halfWidth), Between(random, LumpFromTheEdge, layout.wallHeight - LumpFromTheEdge), 0f);
            var size = new Vector3(Between(random, LumpNarrowest, LumpWidest), Between(random, LumpNarrowest, LumpWidest), Between(random, LumpThinnest, LumpThickest));
            lumps[i] = PropBuilder.Shape(block, "Lump of Earth", PrimitiveType.Sphere, place, size, earth).transform;
            lumps[i].localRotation = Quaternion.Euler(Lean(random), Lean(random), Between(random, 0f, FullTurn));
        }
        return lumps;
    }

    private static float Between(System.Random random, float low, float high)
    {
        return Mathf.Lerp(low, high, (float)random.NextDouble());
    }

    private static float Lean(System.Random random)
    {
        return Mathf.Lerp(-FaceLean, FaceLean, (float)random.NextDouble());
    }

    /// <summary>A stone in the earth, at a place on the face. It is a rough grey lump that sticks out a little.</summary>
    public static Transform Stone(Transform parent, Vector3 placeOnFace)
    {
        Transform stone = SetupTools.Child(parent, "Stone").transform;
        stone.localPosition = placeOnFace + Vector3.forward * StoneSticksOut;
        stone.localRotation = Quaternion.Euler(StoneTurn);
        Material rock = GameAssets.Plain("DigStone", StoneColor);
        PropBuilder.Shape(stone, "Lump", PrimitiveType.Cube, Vector3.zero, StoneSize, rock);
        PropBuilder.Shape(stone, "Lump", PrimitiveType.Cube, StoneBumpPlace, StoneBumpSize, rock).transform.localRotation = Quaternion.Euler(StoneBumpTurn);
        return stone;
    }

    /// <summary>The heap of loose earth that a dug meter leaves at the side of the tunnel. "side" is -1 for the left wall and 1 for the right.</summary>
    public static GameObject Heap(Transform parent, Vector3 tileCenter, Quaternion alongTunnel, float side, Material earth)
    {
        GameObject heap = PropBuilder.Shape(parent, "Loose Earth", PrimitiveType.Sphere, Vector3.zero, HeapSize, earth);
        // Half the heap is under the floor, so what is seen is a low mound.
        heap.transform.SetPositionAndRotation(tileCenter + alongTunnel * (Vector3.right * (side * HeapToTheSide)), alongTunnel * Quaternion.Euler(0f, side * HeapTurn, 0f));
        return heap;
    }

    /// <summary>
    /// The torn cloth that hangs over the mouth of the tunnel, across the whole passage. The hero walks through it,
    /// and it gathers on the side of the given place when he comes close (TunnelCloth).
    /// The guards' eyes and the light of their flashlights don't: the cloth is on the walls layer as a trigger,
    /// which stops a line of sight and lets a body through.
    /// </summary>
    public static GameObject Cloth(Transform parent, LevelLayout layout, DigTunnel tunnel, Vector3 gatherAt)
    {
        GameObject cloth = SetupTools.Child(parent, "Cloth over the Tunnel");
        cloth.transform.SetPositionAndRotation(tunnel.transform.position, tunnel.transform.rotation);
        float height = layout.wallHeight - ClothBelowCeiling - ClothAboveFloor;
        float middle = ClothAboveFloor + height * Proportions.Half;
        var size = new Vector3(layout.tileSize, height, ClothThickness);
        Material sack = GameAssets.Surface("SackCloth", "Sack", ClothTint, ClothSmoothness);
        float foldWidth = layout.tileSize / ClothFolds;
        float top = ClothAboveFloor + height;
        var folds = new Object[ClothFolds];
        for (int i = 0; i < ClothFolds; i++)
        {
            float foldHeight = height - Waves.Spread(i, TearSpread) * ClothTear;
            var place = new Vector3((i - (ClothFolds - 1) * Proportions.Half) * foldWidth, top - foldHeight * Proportions.Half, 0f);
            folds[i] = PropBuilder.Shape(cloth.transform, "Fold", PrimitiveType.Cube, place,
                new Vector3(foldWidth * FoldOverlap, foldHeight, ClothThickness), sack).transform;
        }
        TunnelCloth curtain = cloth.AddComponent<TunnelCloth>();
        SetupTools.SetField(curtain, "tunnel", tunnel);
        SetupTools.SetArray(curtain, "folds", folds);
        float side = Mathf.Sign(cloth.transform.InverseTransformPoint(gatherAt).x);
        SetupTools.SetNumber(curtain, "gatherPlace", side * layout.tileSize * Proportions.Half);
        // The rope it hangs on, from wall to wall. A cylinder primitive is 2 units long, so its Y scale is half its length.
        PropBuilder.Shape(cloth.transform, "Rope", PrimitiveType.Cylinder, Vector3.up * (layout.wallHeight - ClothBelowCeiling),
            new Vector3(RopeThickness, layout.tileSize * Proportions.Half, RopeThickness), PropBuilder.CableBlack).transform.localRotation = Quaternion.Euler(0f, 0f, QuarterTurn);

        BoxCollider screen = cloth.AddComponent<BoxCollider>();
        screen.isTrigger = true;
        screen.center = Vector3.up * middle;
        screen.size = size;
        cloth.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        return cloth;
    }

    /// <summary>A bent spoon with a worn edge. Its handle points back (-Z) and its bowl forward.</summary>
    public static Transform Spoon(Transform parent, string name)
    {
        Transform spoon = SetupTools.Child(parent, name).transform;
        PropBuilder.Shape(spoon, "Handle", PrimitiveType.Cube, Vector3.forward * (HandleSize.z * Proportions.Half), HandleSize, PropBuilder.Metal);
        Transform bend = SetupTools.Child(spoon, "Bend").transform;
        bend.localPosition = Vector3.forward * HandleSize.z;
        bend.localRotation = Quaternion.Euler(BowlBend, 0f, 0f);
        PropBuilder.Shape(bend, "Bowl", PrimitiveType.Sphere, Vector3.forward * (BowlSize.z * Proportions.Half), BowlSize, PropBuilder.Metal);
        return spoon;
    }

    /// <summary>
    /// The spoon stuck in a small mound of earth, where those before him left it, with a weak light on it.
    /// Returns what is hidden when he takes it: the spoon with its light. The mound stays.
    /// </summary>
    public static GameObject SpoonInTheEarth(Transform parent, Material earth)
    {
        PropBuilder.Shape(parent, "Spoon Mound", PrimitiveType.Sphere, Vector3.zero, SpoonMoundSize, earth);
        GameObject toTake = SetupTools.Child(parent, "Spoon in the Earth");
        Transform spoon = Spoon(toTake.transform, "Spoon");
        spoon.localPosition = Vector3.up * StuckSpoonHandleHeight;
        spoon.localRotation = Quaternion.Euler(StuckSpoonTurn);
        spoon.localScale = Vector3.one * StuckSpoonSize;
        PropBuilder.Glow(toTake.transform, SpoonGlowColor, SpoonGlowRange, SpoonGlowIntensity).transform.localPosition = Vector3.up * SpoonGlowHeight;
        return toTake;
    }

    /// <summary>The hero's right hand with the spoon, as he sees it: a sleeve, a fist, and the spoon out of its front.</summary>
    public static GameObject HandWithSpoon(Transform rig)
    {
        Transform hand = SetupTools.Child(rig, "Hand with Spoon").transform;
        PropBuilder.Shape(hand, "Arm", PrimitiveType.Capsule, ArmPlace, ArmSize, GameAssets.Plain("HeroSleeve", SleeveColor))
            .transform.localRotation = Quaternion.Euler(ArmTurn);
        PropBuilder.Shape(hand, "Fist", PrimitiveType.Sphere, Vector3.zero, FistSize, GameAssets.Plain("HeroSkin", SkinColor));
        Spoon(hand, "Spoon").localPosition = SpoonInFist;
        NoShadows(hand);
        return hand.gameObject;
    }

    /// <summary>The bulb of his lamp in his left hand, low in the view: a glowing glass on its base, held in a fist.</summary>
    public static GameObject BulbInHand(Transform head)
    {
        Transform bulb = SetupTools.Child(head, "Bulb in Hand").transform;
        bulb.localPosition = BulbPlace;
        PropBuilder.Shape(bulb, "Glass", PrimitiveType.Sphere, Vector3.zero, Vector3.one * BulbSize, GameAssets.Glowing("LampBulb", BulbColor));
        PropBuilder.Shape(bulb, "Halo", PrimitiveType.Quad, Vector3.zero, Vector3.one * BulbHaloSize,
            GameAssets.Additive("LampHalo", GameAssets.GlowTexture, BulbHaloColor));
        PropBuilder.Shape(bulb, "Base", PrimitiveType.Cylinder, BulbBasePlace, BulbBaseSize, PropBuilder.CableBlack);
        PropBuilder.Shape(bulb, "Fist", PrimitiveType.Sphere, BulbFistPlace, FistSize, GameAssets.Plain("HeroSkin", SkinColor));
        NoShadows(bulb);
        return bulb.gameObject;
    }

    /// <summary>The hero's closed hand on a thing he holds.</summary>
    public static void Fist(Transform thing, Vector3 place)
    {
        PropBuilder.Shape(thing, "Fist", PrimitiveType.Sphere, place, FistSize, GameAssets.Plain("HeroSkin", SkinColor));
    }

    /// <summary>Things held in front of the eyes cast no shadow: a huge shadow of a hand on the wall would look wrong.</summary>
    public static void NoShadows(Transform parent)
    {
        foreach (MeshRenderer renderer in parent.GetComponentsInChildren<MeshRenderer>())
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    /// <summary>The crumbs of earth: small boxes that fly from the hit toward the digger (+Z) and fall. Nothing is thrown until DigDebris asks.</summary>
    public static ParticleSystem Crumbs(Transform parent, Material earth)
    {
        ParticleSystem crumbs = NewParticles(parent, "Earth Crumbs", MostCrumbs);
        ParticleSystem.MainModule main = crumbs.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(CrumbShortestLife, CrumbLongestLife);
        main.startSpeed = new ParticleSystem.MinMaxCurve(CrumbSlowest, CrumbFastest);
        main.startSize = new ParticleSystem.MinMaxCurve(CrumbSmallest, CrumbBiggest);
        main.startRotation3D = true;
        main.startRotationX = new ParticleSystem.MinMaxCurve(0f, FullTurn * Mathf.Deg2Rad);
        main.startRotationY = new ParticleSystem.MinMaxCurve(0f, FullTurn * Mathf.Deg2Rad);
        main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, FullTurn * Mathf.Deg2Rad);
        main.gravityModifier = 1f;
        Cone(crumbs, CrumbSpread, CrumbStartRadius);

        ParticleSystemRenderer renderer = crumbs.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = CubeMesh;
        renderer.sharedMaterial = earth;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return crumbs;
    }

    /// <summary>The dust: soft see-through puffs that drift from the hit, grow and fade.</summary>
    public static ParticleSystem Dust(Transform parent)
    {
        ParticleSystem dust = NewParticles(parent, "Dust", MostDust);
        ParticleSystem.MainModule main = dust.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(DustShortestLife, DustLongestLife);
        main.startSpeed = new ParticleSystem.MinMaxCurve(DustSlowest, DustFastest);
        main.startSize = new ParticleSystem.MinMaxCurve(DustSmallest, DustBiggest);
        main.startColor = DustColor;
        main.gravityModifier = DustGravity;
        Cone(dust, DustSpread, DustStartRadius);

        // It fades in fast and out slowly, and grows all the while.
        ParticleSystem.ColorOverLifetimeModule fade = dust.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, DustFullAt), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
        ParticleSystem.SizeOverLifetimeModule grow = dust.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(DustGrowth, AnimationCurve.Linear(0f, 1f / DustGrowth, 1f, 1f));

        ParticleSystemRenderer renderer = dust.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = GameAssets.Additive("Dust", GameAssets.GlowTexture, Color.white);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return dust;
    }

    /// <summary>A particle system that lives in the world, makes nothing by itself, and waits to be asked.</summary>
    private static ParticleSystem NewParticles(Transform parent, string name, int most)
    {
        ParticleSystem particles = SetupTools.Child(parent, name).AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.maxParticles = most;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;
        return particles;
    }

    private static void Cone(ParticleSystem particles, float angle, float radius)
    {
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = angle;
        shape.radius = radius;
    }
}
