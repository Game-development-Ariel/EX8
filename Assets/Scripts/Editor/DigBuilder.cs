using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the digging of a level on top of its map: a block of earth on every meter that is not dug yet (with its rough face,
/// sometimes a stone, and the heap it leaves), the spoon that waits in the hole, the tunnel as a dark place behind a cloth,
/// the guards' ears at its mouth, the hero's hand with the spoon, the earth that flies, and the sounds.
/// LevelGameBuilder calls it for a level whose map has earth to dig.
/// </summary>
public static class DigBuilder
{
    // He digs a block from the tile before it: the block's middle is one tile away, and a little more for where he stands in his tile.
    private const float DigReachInTiles = 1.25f;

    // The dig site's own object floats at this height, so the marker of the dig task is at a good height.
    private const float SiteHeight = 0.5f;

    // ---- the stones: every second meter has one, and never the root
    private const int MetersBetweenStones = 2;
    private const int FirstMeterWithStone = 1; // Counted from 0: the second meter.
    // The spoon meets the stone somewhere in the middle of the meter, between these two parts of it.
    private const float EarliestStone = 0.3f;
    private const float LatestStone = 0.65f;
    // The stone is on the face at about the height the spoon hits, a little to one side.
    private const float StoneLowest = 1.15f;
    private const float StoneHighest = 1.35f;
    private const float StoneFarthestToTheSide = 0.18f;
    // The thing the hero uses to knock the stone stands this far in front of the block, inside the tile he digs from.
    private const float StoneThingInFrontOfEarth = 0.1f;
    private const int StoneSeed = 140; // A fixed seed, so the stones are in the same places every time the level is built.

    // ---- the spoon stands this far in front of the first block of earth, and is taken from this close
    private const float SpoonInFrontOfEarth = 0.3f;
    private const float SpoonReach = 1.3f;

    // ---- the roots of the tree across the last block
    private static readonly Color RootColor = new Color(0.2f, 0.14f, 0.09f);
    private const int RootParts = 5;
    private const float RootThickness = 0.05f;
    // A cylinder primitive is 2 units long, so its Y scale is half its length: these roots are 1.8 meters long.
    private const float RootHalfLength = 0.9f;
    private const float RootLowest = 0.35f;
    private const float RootSpacing = 0.42f;
    // Every root leans and turns more than the one under it.
    private const float RootFirstLean = 70f;
    private const float RootLeanStep = 9f;
    private const float RootTurnStep = 37f;

    // ---- the digging sounds: how loud each kind is, from 0 to 1
    private const float ScrapeVolume = 0.55f;
    private const float FallVolume = 0.4f;
    private const float StoneTickVolume = 0.6f;
    private const float StoneKnockVolume = 0.55f;
    private const float ThudVolume = 0.6f;
    private const float RootCrackVolume = 0.8f;
    private const float BreathVolume = 0.45f;

    // The names of the fields of a SoundSet, as the script calls them.
    private const string ClipsField = "clips";
    private const string VolumeField = "volume";

    /// <summary>
    /// Builds the digging. toDig are the tiles of earth in the order they are dug, and steps is the number of steps
    /// of every tile of the tunnel from the sandbags. Returns the dig site.
    /// </summary>
    public static DigSite Build(LevelSettings level, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers,
        Dictionary<Vector2Int, int> steps, List<Vector2Int> toDig, Transform things, GameObject hero, Transform head, LevelGame built)
    {
        LevelLayout layout = level.layout;
        var site = new GameObject("Dig Site");
        site.transform.position = layout.TileCenter(toDig[0]) + Vector3.up * SiteHeight;
        DigSite digSite = site.AddComponent<DigSite>();

        var random = new System.Random(StoneSeed);
        var blocks = new List<Object>();
        for (int i = 0; i < toDig.Count; i++)
        {
            Vector2Int tile = toDig[i];
            bool isRoot = layout.SymbolAt(tile) == LevelLayout.Root;
            bool hasStone = !isRoot && i >= FirstMeterWithStone && (i - FirstMeterWithStone) % MetersBetweenStones == 0;
            Material earth = EarthOf(tile, dressing, digLayers);
            Quaternion towardDigger = Quaternion.LookRotation(LevelLayout.WorldDirection(TileBefore(tile, steps) - tile));
            EarthBlock block = Block(things, layout, tile, towardDigger, earth, isRoot, level.digSecondsPerMeter);
            if (hasStone)
            {
                AddStone(block, things, layout, random);
            }
            // The heap of loose earth this meter leaves is seen when the meter is dug. The heaps change sides, meter by meter.
            GameObject heap = DigPropBuilder.Heap(things, layout.TileCenter(tile), towardDigger, Waves.Alternate(i), earth);
            heap.SetActive(false);
            SetupTools.SetField(block.gameObject.AddComponent<ShownWhenUsed>(), "shown", heap);
            blocks.Add(block);
        }
        HeapsOfDugMeters(things, layout, steps, dressing, digLayers);

        Vector2Int standTile = TileBefore(toDig[0], steps);
        DigTool tool = Spoon(things, layout, toDig[0], standTile, EarthOf(toDig[0], dressing, digLayers));
        built.Spoon = tool.GetComponent<Interactable>();

        SetupTools.SetArray(digSite, "blocks", blocks.ToArray());
        SetupTools.SetField(digSite, "hope", built.Hope);
        SetupTools.SetField(digSite, "lamp", built.Lamp);
        SetupTools.SetField(digSite, "tool", tool);
        SetupTools.SetField(digSite, "hands", built.Hands);
        SetupTools.SetNumber(digSite, "secondsPerMeter", level.digSecondsPerMeter);
        SetupTools.SetField(digSite, "meterDug", GameAssets.MeterDug);
        DigStrokes strokes = site.AddComponent<DigStrokes>();
        SetupTools.SetField(strokes, "digSite", digSite);

        DigTunnel tunnel = Tunnel(layout, steps, hero.transform);
        built.Tunnel = tunnel;
        BuildDarknessAndEars(site, tunnel, digSite, head, built);
        BuildHand(head, digSite, strokes);
        SetupTools.SetField(hero.AddComponent<DigCrawl>(), "digSite", digSite);
        BuildDebris(site.transform, digSite, strokes, built.Lamp, EarthOf(toDig[0], dressing, digLayers));
        return digSite;
    }

    /// <summary>The tile he stands on to dig a tile: the one next to it that is one step closer to the sandbags.</summary>
    private static Vector2Int TileBefore(Vector2Int tile, Dictionary<Vector2Int, int> steps)
    {
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (steps.TryGetValue(tile + side, out int count) && count == steps[tile] - 1)
            {
                return tile + side;
            }
        }
        return tile;
    }

    private static Material EarthOf(Vector2Int tile, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers)
    {
        int layer = digLayers.TryGetValue(tile, out int found) ? found : 0;
        Color color = dressing.earthLayers.Length > 0 ? dressing.earthLayers[layer] : Color.white;
        return GameAssets.EarthLayer(layer, color);
    }

    /// <summary>
    /// One meter of earth: an object in the middle of the tile, turned to the digger, with the rough face under it
    /// and one box that stops the hero and the guards' eyes.
    /// </summary>
    private static EarthBlock Block(Transform things, LevelLayout layout, Vector2Int tile, Quaternion towardDigger, Material earth, bool isRoot, float seconds)
    {
        GameObject block = SetupTools.Child(things, isRoot ? "Root" : "Earth");
        block.transform.SetPositionAndRotation(layout.TileCenter(tile), towardDigger);
        block.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        BoxCollider wall = block.AddComponent<BoxCollider>();
        wall.size = new Vector3(layout.tileSize, layout.wallHeight, layout.tileSize);
        wall.center = Vector3.up * (layout.wallHeight * Proportions.Half);
        Transform[] pieces = DigPropBuilder.EarthFace(block.transform, layout, earth);
        if (isRoot)
        {
            Roots(block.transform);
        }

        Interactable dig = SetupTools.MakeUsable(block, isRoot ? "dig through the root" : "dig", seconds, true);
        // The block fills its tile, so its middle is far from where he stands: he reaches it from the tile before.
        SetupTools.SetNumber(dig, "reach", layout.tileSize * DigReachInTiles);
        SetupTools.SetNumber(dig, "handWork", (int)HandWork.Spade);
        EarthBlock earthBlock = block.AddComponent<EarthBlock>();
        SetupTools.SetArray(earthBlock, "pieces", pieces);
        SetupTools.SetArray(earthBlock, "lumps", DigPropBuilder.EarthLumps(block.transform, layout, earth));
        SetupTools.SetField(earthBlock, "wall", wall);
        SetupTools.SetNumber(earthBlock, "depth", layout.tileSize);
        SetupTools.SetFlag(earthBlock, "isRoot", isRoot);
        return earthBlock;
    }

    /// <summary>The roots of a tree across the last block of earth: the last thing between him and the sky. They show more as he digs.</summary>
    private static void Roots(Transform block)
    {
        Material wood = GameAssets.Plain("Root", RootColor);
        for (int i = 0; i < RootParts; i++)
        {
            var place = new Vector3(0f, RootLowest + i * RootSpacing, 0f);
            PropBuilder.Shape(block, "Root", PrimitiveType.Cylinder, place, new Vector3(RootThickness, RootHalfLength, RootThickness), wood)
                .transform.localRotation = Quaternion.Euler(RootFirstLean + i * RootLeanStep, i * RootTurnStep, 0f);
        }
    }

    /// <summary>
    /// A stone inside a block. The thing the hero knocks on stands just in front of the block and is hidden until the spoon
    /// meets the stone. The stone itself is on the face where the face will be at that moment.
    /// It is built outside the block, because it stays on the floor after the block is gone.
    /// </summary>
    private static void AddStone(EarthBlock block, Transform things, LevelLayout layout, System.Random random)
    {
        float atPart = Mathf.Lerp(EarliestStone, LatestStone, (float)random.NextDouble());
        GameObject thing = SetupTools.Child(things, "Stone to Loosen");
        float halfTile = layout.tileSize * Proportions.Half;
        thing.transform.SetPositionAndRotation(block.transform.TransformPoint(Vector3.forward * (halfTile + StoneThingInFrontOfEarth)), block.transform.rotation);
        Interactable knock = SetupTools.MakeUsable(thing, "knock the stone loose, again and again", 0f, false);
        SetupTools.SetNumber(knock, "reach", layout.tileSize);

        // In the thing's own space the face is behind it: the block's front, and then the part of the meter that is dug by then.
        var onFace = new Vector3(
            Mathf.Lerp(-StoneFarthestToTheSide, StoneFarthestToTheSide, (float)random.NextDouble()),
            Mathf.Lerp(StoneLowest, StoneHighest, (float)random.NextDouble()),
            -StoneThingInFrontOfEarth - atPart * layout.tileSize);
        DigStone stone = thing.AddComponent<DigStone>();
        SetupTools.SetField(stone, "shape", DigPropBuilder.Stone(thing.transform, onFace));
        thing.SetActive(false);

        SetupTools.SetField(block, "stone", stone);
        SetupTools.SetNumber(block, "stoneAtPart", atPart);
    }

    /// <summary>The meters that were dug before this level already have their heaps of loose earth.</summary>
    private static void HeapsOfDugMeters(Transform things, LevelLayout layout, Dictionary<Vector2Int, int> steps, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers)
    {
        foreach (KeyValuePair<Vector2Int, int> entry in steps)
        {
            if (layout.SymbolAt(entry.Key) == LevelLayout.Dug)
            {
                Quaternion alongTunnel = Quaternion.LookRotation(LevelLayout.WorldDirection(TileBefore(entry.Key, steps) - entry.Key));
                DigPropBuilder.Heap(things, layout.TileCenter(entry.Key), alongTunnel, Waves.Alternate(entry.Value), EarthOf(entry.Key, dressing, digLayers));
            }
        }
    }

    /// <summary>The spoon, stuck in the earth in front of the first block, inside the tile he digs it from.</summary>
    private static DigTool Spoon(Transform things, LevelLayout layout, Vector2Int firstBlock, Vector2Int standTile, Material earth)
    {
        Vector3 towardDigger = LevelLayout.WorldDirection(standTile - firstBlock);
        GameObject place = SetupTools.Child(things, "Spoon to Take");
        place.transform.position = layout.TileCenter(firstBlock) + towardDigger * (layout.tileSize * Proportions.Half + SpoonInFrontOfEarth);
        Interactable take = SetupTools.MakeUsable(place, "take the spoon", 0f, true);
        SetupTools.SetNumber(take, "reach", SpoonReach);
        DigTool tool = place.AddComponent<DigTool>();
        SetupTools.SetField(tool, "waiting", DigPropBuilder.SpoonInTheEarth(place.transform, earth));
        return tool;
    }

    /// <summary>
    /// The tunnel as a place: the tile behind the sandbags and every tile he digs. Its object stands at the mouth,
    /// on the edge between the sandbags' tile and the corridor, where the cloth hangs.
    /// </summary>
    private static DigTunnel Tunnel(LevelLayout layout, Dictionary<Vector2Int, int> steps, Transform hero)
    {
        Vector2Int sandbags = layout.FindAll(LevelLayout.Sandbags)[0];
        var mouth = new GameObject("Dig Tunnel");
        Vector3 toCorridor = LevelLayout.WorldDirection(CorridorSide(layout, sandbags));
        mouth.transform.SetPositionAndRotation(layout.TileCenter(sandbags) + toCorridor * (layout.tileSize * Proportions.Half), Quaternion.LookRotation(-toCorridor));
        DigTunnel tunnel = mouth.AddComponent<DigTunnel>();
        SetupTools.SetField(tunnel, "hero", hero);
        SetupTools.SetNumber(tunnel, "tileSize", layout.tileSize);

        var fields = new SerializedObject(tunnel);
        SerializedProperty tiles = fields.FindProperty("tiles");
        tiles.arraySize = steps.Count;
        int next = 0;
        foreach (Vector2Int tile in steps.Keys)
        {
            tiles.GetArrayElementAtIndex(next).vector3Value = layout.TileCenter(tile);
            next++;
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
        return tunnel;
    }

    /// <summary>The side of the sandbags' tile that opens to the corridor: the first side one can walk to that is not part of the tunnel.</summary>
    private static Vector2Int CorridorSide(LevelLayout layout, Vector2Int sandbags)
    {
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (layout.IsWalkable(sandbags + side) && !layout.IsDigTile(sandbags + side))
            {
                return side;
            }
        }
        return Vector2Int.zero;
    }

    /// <summary>The cloth over the mouth of the tunnel. It is built under the pile of bags he pulled aside, so it is there when they are, and it gathers on their side.</summary>
    public static void HangCloth(DigTunnel tunnel, Transform pulledAsidePile, LevelLayout layout)
    {
        DigPropBuilder.Cloth(pulledAsidePile, layout, tunnel, pulledAsidePile.position);
    }

    private static void BuildDarknessAndEars(GameObject site, DigTunnel tunnel, DigSite digSite, Transform head, LevelGame built)
    {
        TunnelDarkness darkness = site.AddComponent<TunnelDarkness>();
        SetupTools.SetField(darkness, "tunnel", tunnel);
        SetupTools.SetField(darkness, "lightAroundHero", head.Find(HeroBuilder.WeakLightName).GetComponent<Light>());

        built.Hearing = site.AddComponent<GuardHearing>();
        SetupTools.SetArray(built.Hearing, "guards", built.Guards);
        SetupTools.SetField(built.Hearing, "tunnel", tunnel);
        SetupTools.SetField(built.Hearing, "digSite", digSite);
        SetupTools.SetField(built.Hearing, "lamp", built.Lamp);
        SetupTools.SetField(built.Hearing, "playerCaught", GameAssets.PlayerCaught);

        DigHints hints = site.AddComponent<DigHints>();
        SetupTools.SetField(hints, "hearing", built.Hearing);
        SetupTools.SetField(hints, "tunnel", tunnel);
        SetupTools.SetField(hints, "lamp", built.Lamp);
        built.Thinkers.Add(hints);
    }

    /// <summary>The hero's hand with the spoon under his head, and the lean of his head with every stroke.</summary>
    private static void BuildHand(Transform head, DigSite digSite, DigStrokes strokes)
    {
        GameObject rig = SetupTools.Child(head, "Dig Hand");
        DigHands hands = rig.AddComponent<DigHands>();
        SetupTools.SetField(hands, "digSite", digSite);
        SetupTools.SetField(hands, "strokes", strokes);
        SetupTools.SetField(hands, "shapes", DigPropBuilder.HandWithSpoon(rig.transform));
        SetupTools.SetField(head.gameObject.AddComponent<DigNod>(), "strokes", strokes);
    }

    private static void BuildDebris(Transform site, DigSite digSite, DigStrokes strokes, Lamp lamp, Material earth)
    {
        DigDebris debris = site.gameObject.AddComponent<DigDebris>();
        SetupTools.SetField(debris, "digSite", digSite);
        SetupTools.SetField(debris, "strokes", strokes);
        SetupTools.SetField(debris, "lamp", lamp);
        SetupTools.SetField(debris, "crumbs", DigPropBuilder.Crumbs(site, earth));
        SetupTools.SetField(debris, "dust", DigPropBuilder.Dust(site));
    }

    /// <summary>The sounds of the digging, under the scene's sounds: three places to play from, and the recordings of every kind.</summary>
    public static void BuildSounds(Transform sounds, DigSite digSite, Hope hope)
    {
        GameObject digging = SetupTools.Child(sounds, "Digging");
        DiggingSound sound = digging.AddComponent<DiggingSound>();
        SetupTools.SetField(sound, "digSite", digSite);
        SetupTools.SetField(sound, "strokes", digSite.GetComponent<DigStrokes>());
        SetupTools.SetField(sound, "hope", hope);
        SetupTools.SetField(sound, "hits", Source(digging.transform, "Hits"));
        SetupTools.SetField(sound, "falls", Source(digging.transform, "Falling Earth"));
        SetupTools.SetField(sound, "breaths", Source(digging.transform, "Breath"));

        SetSounds(sound, "scrape", ScrapeVolume, "DigScrape1", "DigScrape2", "DigScrape3", "DigScrape4", "DigScrape5", "DigScrape6");
        SetSounds(sound, "rootScrape", ScrapeVolume, "DigRoot1", "DigRoot2", "DigRoot3");
        SetSounds(sound, "earthFall", FallVolume, "DigFall1", "DigFall2", "DigFall3", "DigFall4");
        SetSounds(sound, "stoneTick", StoneTickVolume, "DigClink1", "DigClink2", "DigClink3");
        SetSounds(sound, "stoneKnock", StoneKnockVolume, "DigKnock1", "DigKnock2", "DigKnock3");
        SetSounds(sound, "thud", ThudVolume, "DigThud1", "DigThud2");
        SetSounds(sound, "rootCrack", RootCrackVolume, "DigRootCrack");
        SetSounds(sound, "breath", BreathVolume, "DigBreath1", "DigBreath2", "DigBreath3");
    }

    private static AudioSource Source(Transform parent, string name)
    {
        AudioSource source = SetupTools.Child(parent, name).AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    /// <summary>Fills one SoundSet of a script: its recordings, by name, and how loud it is.</summary>
    private static void SetSounds(Object target, string field, float volume, params string[] clipNames)
    {
        var fields = new SerializedObject(target);
        SerializedProperty set = fields.FindProperty(field);
        SerializedProperty clips = set.FindPropertyRelative(ClipsField);
        clips.arraySize = clipNames.Length;
        for (int i = 0; i < clipNames.Length; i++)
        {
            clips.GetArrayElementAtIndex(i).objectReferenceValue = GameAssets.Sound(clipNames[i]);
        }
        set.FindPropertyRelative(VolumeField).floatValue = volume;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }
}
