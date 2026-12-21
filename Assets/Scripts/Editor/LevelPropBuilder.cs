using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the things of the levels from a few simple shapes each: the things the map marks with a symbol (sandbags, rubble,
/// hiding places, food, cables) and the dressing of every area (LevelDressing).
/// Things that stand against a wall are built on an "anchor": an empty object on the wall's face whose forward (+Z)
/// points into the room, so every thing is described once, the same way, whatever wall it stands against.
/// As topic 8 of the design says, the hero walks through most things, and only crates, chairs and sandbags block the way.
/// Sizes are in meters.
/// </summary>
public static class LevelPropBuilder
{
    // A thing stands this far from its wall, so the two don't flicker through each other.
    private const float WallGap = 0.02f;

    // ---- angles, in degrees
    private const float QuarterTurn = 90f;
    private const float FullCircle = 360f;

    // ---- how shiny the sacks and the cloth on the walls are (0 is chalk, 1 is a mirror)
    private const float SackSmoothness = 0.05f;
    private const float WallClothSmoothness = 0.05f;

    // ---- hiding places and sandbags
    private static readonly Vector3 HidingCrateSize = new Vector3(0.62f, 0.85f, 0.55f);
    private const int HidingCrateStack = 2; // Two crates on each other are taller than the hero's eyes.
    public static readonly Vector3 SandbagSize = new Vector3(0.64f, 0.25f, 0.42f);
    private const int SandbagRows = 6;
    // The bags are soft: each lies a little into the one below it. This is from one row to the next, and from one bag to the next in a row.
    private const float SandbagRowHeight = 0.19f;
    private const float SandbagStep = 0.56f;
    // Every second row is moved to the side, like bricks.
    private const float SandbagShift = 0.2f;
    private const float LowestSandbag = 0.11f;
    private const string SandbagName = "Sandbag";
    private const int SandbagsInRow = 2;
    // When the hero has already dug behind the sandbags, he pulled them to one side, and the pile is this deep.
    private const float PulledAsidePileDepth = 0.45f;
    private const float SignLightDistance = 0.6f; // How far in front of the wall the light of a prayer sign is.

    // ---- rubble
    private const int RubbleStones = 7;
    private const float RubbleStoneSize = 0.32f;
    // A stone is between this part of the stone size and this part plus one.
    private const float RubbleSmallestStone = 0.5f;
    // A stone is lower and less deep than it is wide.
    private const float RubbleStoneHeightPart = 0.6f;
    private const float RubbleStoneDepthPart = 0.8f;
    private const float RubbleMaxTilt = 40f;
    private const float RubbleTriggerHeight = 1f;
    private const int RubbleSeed = 140; // A fixed seed, so the stones lie the same way every time the level is built.

    // ---- lamps
    public const string StrongLampName = "Strong Lamp";
    private static readonly Color StrongLightColor = new Color(1f, 0.95f, 0.85f);
    private const float StrongLightIntensity = 6f;
    private const float StrongLightRange = 10f;
    private static readonly Color LampShadeColor = new Color(0.2f, 0.22f, 0.2f);
    private static readonly Vector3 LampShadeSize = new Vector3(0.36f, 0.1f, 0.36f);
    private static readonly Color BrokenGlassColor = new Color(0.4f, 0.42f, 0.4f);
    private const float LampDrop = 0.45f;
    private const float LampWireThickness = 0.012f;
    private const float BrokenGlassTilt = 40f;

    // ---- things on the walls
    private static readonly Vector2 FlagSize = new Vector2(1f, 0.5f);
    private static readonly Vector2 MapSize = new Vector2(0.8f, 0.55f);
    private const float ClothThickness = 0.01f;
    private const float WallThingHeight = 1.35f; // Below where the arch of a corridor starts, so it hangs on the straight wall.
    private static readonly Vector3 PanelSize = new Vector3(0.6f, 0.9f, 0.18f);
    private const float PanelHeight = 1.3f;
    private static readonly Vector3 SwitchSize = new Vector3(0.06f, 0.1f, 0.05f);
    private const int SwitchesInPanel = 4;

    // ---- the guards' room
    private static readonly Color PlasticColor = new Color(0.85f, 0.84f, 0.78f);
    private static readonly Vector3 SeatSize = new Vector3(0.45f, 0.05f, 0.45f);
    private const float SeatHeight = 0.45f;
    private static readonly Vector3 ChairBackSize = new Vector3(0.45f, 0.45f, 0.04f);
    private const float LegThickness = 0.03f;
    private static readonly Vector3 TableTopSize = new Vector3(0.7f, 0.04f, 0.45f);
    private const float TableHeight = 0.5f;
    // The kettle stands left of the table's middle, and the two glasses right of it: one nearer the wall, one farther.
    private static readonly Vector3 KettleSize = new Vector3(0.14f, 0.1f, 0.14f);
    private const float KettleSideways = -0.15f;
    private static readonly Vector3 CupSize = new Vector3(0.06f, 0.04f, 0.06f);
    private static readonly Color TeaGlassColor = new Color(0.75f, 0.45f, 0.2f);
    private const float NearGlassSideways = 0.1f;
    private const float NearGlassTowardWall = 0.08f;
    private const float FarGlassSideways = 0.2f;
    private const float FarGlassFromWall = 0.06f;
    // The radio, with its antenna a third of its width from its middle, leaning.
    private static readonly Vector3 RadioSize = new Vector3(0.32f, 0.18f, 0.12f);
    private static readonly Color RadioColor = new Color(0.12f, 0.12f, 0.12f);
    private const float AntennaLength = 0.35f;
    private const float AntennaPartOfWidth = 3f;
    private const float AntennaLean = -20f;
    private const float FanBaseSize = 0.3f;
    private const float FanPoleHeight = 1.1f;
    private const float FanHeadSize = 0.4f;
    private static readonly Vector3 RifleSize = new Vector3(0.05f, 0.9f, 0.07f);
    private const float RifleLean = 15f;
    private static readonly Vector3 GuardMattressSize = new Vector3(1.3f, 0.1f, 0.65f);
    private static readonly Color GuardMattressColor = new Color(0.55f, 0.3f, 0.28f);
    // The bags of snacks lie in a row: each a little farther from the wall and turned more than the one before.
    private static readonly Vector3 SnackSize = new Vector3(0.16f, 0.06f, 0.22f);
    private const float SnackSpacing = 1.2f; // In widths of a bag, from middle to middle.
    private const float SnackStepFromWall = 0.05f;
    private const float SnackTurnStep = 25f;
    private static readonly Color[] SnackColors = { new Color(0.9f, 0.3f, 0.2f), new Color(0.95f, 0.75f, 0.2f), new Color(0.3f, 0.5f, 0.85f) };

    // ---- the storeroom
    private static readonly Vector3 AidCrateSize = new Vector3(0.7f, 0.55f, 0.6f);
    private static readonly Vector3 BottleSize = new Vector3(0.08f, 0.13f, 0.08f);
    private static readonly Color WaterColor = new Color(0.55f, 0.8f, 1f);
    private const int BottlesInPack = 3; // A pack is 3 by 2 bottles.
    private const int BottleRowsInPack = 2;
    private const float BottleSpacing = 1.1f; // In widths of a bottle, from middle to middle.
    private static readonly Vector3 SackSize = new Vector3(0.55f, 0.32f, 0.4f);
    private const float SackTurn = 8f;
    private static readonly Color BreadColor = new Color(0.8f, 0.6f, 0.35f);
    private static readonly Vector3 BreadSize = new Vector3(0.14f, 0.1f, 0.14f);
    private const int BreadLoaves = 3;
    private const float BreadSpacing = 1.3f; // In widths of a loaf, from middle to middle.
    private static readonly Color LooseBulbColor = new Color(0.9f, 0.88f, 0.75f);
    private const float LooseBulbSize = 0.09f;

    // ---- the cables and the electrical room
    private const int CableCoilParts = 10;
    private const float CableCoilRadius = 0.18f;
    private static readonly Color CableGlowColor = new Color(1f, 0.85f, 0.6f);
    private const float CableGlowRange = 1.8f;
    private const float CableGlowIntensity = 0.5f;
    private const float CableGlowHeight = 0.4f;

    // ---- the tunnel he digs
    private static readonly Color NightAirColor = new Color(0.55f, 0.65f, 0.9f);
    private const float NightAirIntensity = 0.5f;
    private const float NightAirRange = 3f;

    private static Material Sack => GameAssets.Surface("Sack", "Sack", Color.white, SackSmoothness);
    private static Material Stone => GameAssets.ConcreteWall;

    /// <summary>The things every map can have, the tutorial's too: bulbs, the bucket, puddles, and the pipe and cable along every corridor.</summary>
    public static void MapProps(LevelLayout layout, Transform tunnel)
    {
        Transform props = SetupTools.Child(tunnel, "Props").transform;
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                Vector3 place = layout.TileCenter(column, row);
                switch (layout.SymbolAt(column, row))
                {
                    case LevelLayout.Bulb:
                        PropBuilder.Bulb(props, place, layout.HeightAt(new Vector2Int(column, row)));
                        break;
                    case LevelLayout.Bucket:
                        PropBuilder.Bucket(props, place);
                        break;
                    case LevelLayout.Puddle:
                        PropBuilder.Puddle(props, place);
                        break;
                }

                Vector3 corridor = TunnelBuilder.CorridorDirection(layout, column, row);
                // The tunnel he digs with his hands and the low shaft have no pipes: nobody built them.
                bool isBuilt = !layout.IsDigTile(new Vector2Int(column, row)) && !IsShaft(layout.SymbolAt(column, row));
                if (corridor != Vector3.zero && isBuilt)
                {
                    PropBuilder.PipeAndCable(props, layout, place, corridor);
                }
            }
        }
    }

    private static bool IsShaft(char symbol)
    {
        return symbol == LevelLayout.ShaftFloor || symbol == LevelLayout.Stones;
    }

    /// <summary>
    /// The things the levels' maps mark with a symbol that never move or change. The things the hero uses (food, water,
    /// cables, sandbags, the earth he digs) are built by LevelGameBuilder, and the doors, the mattress and the cameras
    /// by the level's builder. hasTallyWalls: the tally marks are built by MarksBuilder. hasScenery: the chairs, the tables and the crates
    /// are built by SceneryBuilder.
    /// </summary>
    public static void SymbolProps(LevelLayout layout, Transform tunnel, bool hasTallyWalls, bool hasScenery)
    {
        Transform props = SetupTools.Child(tunnel, "Level Things").transform;
        for (int row = 0; row < layout.RowCount; row++)
        {
            for (int column = 0; column < layout.ColumnCount; column++)
            {
                var tile = new Vector2Int(column, row);
                switch (layout.SymbolAt(tile))
                {
                    case LevelLayout.Hiding:
                        HidingPlace(props, layout, tile);
                        break;
                    case LevelLayout.TallyMarks when !hasTallyWalls:
                        PropBuilder.TallyMarksOnWall(props, layout, tile);
                        break;
                    case LevelLayout.BrokenLamp:
                        BrokenLamp(props, layout, tile);
                        break;
                    case LevelLayout.GuardSeat when !hasScenery:
                        PlasticChair(Anchor(props, "Guard's Chair", layout, tile), false);
                        break;
                    case LevelLayout.Crates when !hasScenery:
                        ShaftPropBuilder.CratePile(props, layout, tile);
                        break;
                    case LevelLayout.LowTable when !hasScenery:
                        ShaftPropBuilder.LowTable(props, layout, tile);
                        break;
                    case LevelLayout.Rubble:
                        Rubble(props, layout, tile);
                        break;
                    case LevelLayout.WayOut:
                        PropBuilder.Glow(props, NightAirColor, NightAirRange, NightAirIntensity).transform.position =
                            layout.TileCenter(tile) + Vector3.up * layout.HeightAt(tile);
                        break;
                }
            }
        }
    }

    /// <summary>
    /// Spreads the things of every area over its tiles, as the dressing lists them. Floor things never stand on the
    /// tiles in guardsWay, so a guard never walks through a chair. Returns the tiles that the floor things took.
    /// </summary>
    public static List<Vector2Int> Dress(LevelLayout layout, LevelDressing dressing, HashSet<Vector2Int> guardsWay, Transform tunnel)
    {
        Transform parent = SetupTools.Child(tunnel, "Dressing").transform;
        var taken = new List<Vector2Int>();
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);
        foreach (ZoneDressing zone in dressing.zones)
        {
            // Not every level has every area: the electrical room opens only on day 140.
            if (!zones.ContainsValue(zone.zone))
            {
                continue;
            }
            foreach (PropPlace place in new[] { PropPlace.Floor, PropPlace.Wall, PropPlace.Ceiling })
            {
                // Every thing of this area that stands in this kind of place, one entry for each copy.
                var things = new List<PropKind>();
                foreach (PropCount count in zone.props)
                {
                    if (PropCount.PlaceOf(count.kind) == place)
                    {
                        for (int i = 0; i < count.count; i++)
                        {
                            things.Add(count.kind);
                        }
                    }
                }
                List<Vector2Int> candidates = LevelZones.Candidates(layout, zones, zone.zone, place, guardsWay);
                List<Vector2Int> spots = LevelZones.PickEvenly(candidates, things.Count);
                if (spots.Count < things.Count)
                {
                    Debug.LogWarning($"The {zone.zone} of this map has room for {spots.Count} of its {things.Count} {place} things.");
                }
                for (int i = 0; i < spots.Count; i++)
                {
                    Build(things[i], parent, layout, spots[i]);
                }
                if (place == PropPlace.Floor)
                {
                    taken.AddRange(spots);
                }
            }
        }
        return taken;
    }

    private static void Build(PropKind kind, Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Vector3 ceiling = layout.TileCenter(tile);
        switch (kind)
        {
            case PropKind.HangingBulb:
                PropBuilder.Bulb(parent, ceiling, layout.HeightAt(tile), false);
                break;
            case PropKind.StrongLamp:
                StrongLamp(parent, layout, tile);
                break;
            case PropKind.BrokenLamp:
                BrokenLamp(parent, layout, tile);
                break;
            case PropKind.PalestinianFlag:
                WallCloth(Anchor(parent, "Palestinian Flag", layout, tile), "PalestinianFlag", FlagSize);
                break;
            case PropKind.HamasFlag:
                WallCloth(Anchor(parent, "Hamas Flag", layout, tile), "HamasFlag", FlagSize);
                break;
            case PropKind.WallMap:
                WallCloth(Anchor(parent, "Map", layout, tile), "WallMap", MapSize);
                break;
            case PropKind.ElectricPanel:
                ElectricPanel(Anchor(parent, "Electric Panel", layout, tile));
                break;
            case PropKind.PlasticChair:
                PlasticChair(Anchor(parent, "Plastic Chair", layout, tile), true);
                break;
            case PropKind.TeaTable:
                TeaTable(Anchor(parent, "Tea Table", layout, tile));
                break;
            case PropKind.Radio:
                Radio(Anchor(parent, "Radio", layout, tile));
                break;
            case PropKind.Fan:
                Fan(Anchor(parent, "Fan", layout, tile));
                break;
            case PropKind.Rifle:
                Rifle(Anchor(parent, "Rifle", layout, tile));
                break;
            case PropKind.GuardMattress:
                GuardMattress(Anchor(parent, "Guard's Mattress", layout, tile));
                break;
            case PropKind.SnackBags:
                SnackBags(Anchor(parent, "Snacks", layout, tile));
                break;
            case PropKind.AidCrate:
                AidCrate(Anchor(parent, "Aid Crate", layout, tile));
                break;
            case PropKind.WaterPack:
                WaterPack(Anchor(parent, "Water Pack", layout, tile));
                break;
            case PropKind.FlourSack:
                FlourSack(Anchor(parent, "Flour Sack", layout, tile));
                break;
            case PropKind.Bucket:
                PropBuilder.Bucket(parent, layout.TileCenter(tile));
                break;
            case PropKind.Journal:
                PropBuilder.JournalShapes(Anchor(parent, "Journal", layout, tile));
                break;
        }
    }

    /// <summary>
    /// An empty object on the face of the first wall next to a tile, turned so its forward (+Z) points away from the wall,
    /// into the tile. A tile with no wall gets an anchor in its middle.
    /// </summary>
    public static Transform Anchor(Transform parent, string name, LevelLayout layout, Vector2Int tile)
    {
        Transform anchor = SetupTools.Child(parent, name).transform;
        Vector2Int side = layout.FirstWallSide(tile);
        Vector3 toWall = LevelLayout.WorldDirection(side);
        Vector3 place = layout.TileCenter(tile) + toWall * (layout.tileSize * Proportions.Half - WallGap);
        Quaternion facing = side == Vector2Int.zero ? Quaternion.identity : Quaternion.LookRotation(-toWall);
        anchor.SetPositionAndRotation(side == Vector2Int.zero ? layout.TileCenter(tile) : place, facing);
        return anchor;
    }

    /// <summary>A shape that stops the hero and hides him from the guards' eyes, like a wall.</summary>
    public static GameObject Solid(GameObject shape)
    {
        shape.AddComponent<BoxCollider>();
        shape.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        return shape;
    }

    // ---------------------------------------------------------------- the things of the map

    /// <summary>
    /// A hiding place. A dead end (walls on three sides) is a niche, and the rock itself hides the hero.
    /// Anywhere else it is a stack of crates against the wall, taller than his eyes, to stand behind.
    /// </summary>
    private static void HidingPlace(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        if (layout.IsNiche(tile))
        {
            return;
        }
        Transform anchor = Anchor(parent, "Hiding Crates", layout, tile);
        for (int i = 0; i < HidingCrateStack; i++)
        {
            Solid(PropBuilder.Shape(anchor, "Crate", PrimitiveType.Cube,
                new Vector3(0f, HidingCrateSize.y * (i + Proportions.Half), HidingCrateSize.z * Proportions.Half), HidingCrateSize, PropBuilder.Wood));
        }
    }

    /// <summary>
    /// Marks every place where he can pray: the sign on the wall next to it, and a soft light on the sign, so the player
    /// sees it from far. The dressing sets the color and the strength of the light.
    /// </summary>
    public static void PrayerSigns(LevelSettings level, LevelDressing dressing, Transform tunnel)
    {
        Transform signs = SetupTools.Child(tunnel, "Prayer Signs").transform;
        foreach (Vector2Int tile in level.PrayerTiles())
        {
            Transform sign = PropBuilder.PrayerSignOnWall(signs, level.layout, level.layout.WallToLookAt(tile), tile);
            if (dressing.quietLightIntensity > 0f)
            {
                Light glow = PropBuilder.Glow(signs, dressing.quietLightColor, dressing.quietLightRange, dressing.quietLightIntensity);
                glow.name = "Light on the Sign";
                glow.transform.position = sign.position - sign.forward * SignLightDistance;
            }
        }
    }

    /// <summary>
    /// A pile of sandbags against the wall of a tile. The full wall goes across the whole tile and blocks the way.
    /// The pile "pulled aside" is what is left after the hero moved the bags: thin, with the way into his tunnel open.
    /// Returns the pile, so the game can show one and hide the other.
    /// </summary>
    public static GameObject Sandbags(Transform parent, LevelLayout layout, Vector2Int tile, bool pulledAside)
    {
        Transform anchor = Anchor(parent, pulledAside ? "Sandbags Pulled Aside" : "Sandbags", layout, tile);
        float depth = pulledAside ? PulledAsidePileDepth : layout.tileSize - WallGap * Proportions.BothSides;
        for (int row = 0; row < SandbagRows; row++)
        {
            for (int along = 0; along < SandbagsInRow; along++)
            {
                float shift = row % Proportions.EvenAndOdd == 0 ? 0f : SandbagShift;
                float x = (along - (SandbagsInRow - 1) * Proportions.Half) * SandbagStep + shift;
                var place = new Vector3(x, LowestSandbag + row * SandbagRowHeight, depth * Proportions.Half);
                PropBuilder.Shape(anchor, SandbagName, PrimitiveType.Sphere, place, SandbagSize, Sack);
            }
        }
        // One box blocks the way and the guards' eyes, instead of a collider on every bag.
        GameObject block = SetupTools.Child(anchor, "Block");
        block.transform.localPosition = new Vector3(0f, SandbagRowHeight * SandbagRows * Proportions.Half, depth * Proportions.Half);
        BoxCollider box = block.AddComponent<BoxCollider>();
        box.size = new Vector3(layout.tileSize, SandbagRowHeight * SandbagRows, depth);
        block.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        return anchor.gameObject;
    }

    /// <summary>All the bags of a wall of sandbags, without the box that blocks the way.</summary>
    public static Object[] BagsOf(Transform wall)
    {
        var bags = new List<Object>();
        foreach (Transform part in wall)
        {
            if (part.name == SandbagName)
            {
                bags.Add(part);
            }
        }
        return bags.ToArray();
    }

    /// <summary>The white sandbag the hero writes on, on top of a pile (see WhiteSandbagBuilder).</summary>
    public static GameObject WhiteSandbag(Transform pile)
    {
        var place = new Vector3(0f, LowestSandbag + SandbagRows * SandbagRowHeight, SandbagSize.z * Proportions.Half);
        return WhiteSandbagBuilder.Build(pile, place, SandbagSize);
    }

    /// <summary>Food on a crate in the storeroom: loaves of bread. Returns the bread, which is hidden when the hero takes it.</summary>
    public static GameObject Food(Transform anchor)
    {
        AidCrate(anchor);
        GameObject bread = SetupTools.Child(anchor, "Bread");
        for (int i = 0; i < BreadLoaves; i++)
        {
            Loaf(bread.transform, new Vector3((i - 1) * BreadSize.x * BreadSpacing, AidCrateSize.y + BreadSize.y * Proportions.Half, AidCrateSize.z * Proportions.Half));
        }
        return bread;
    }

    /// <summary>One loaf of bread.</summary>
    public static void Loaf(Transform parent, Vector3 place)
    {
        Loaf(parent, place, GameAssets.Plain("Bread", BreadColor));
    }

    /// <summary>The loaf in another material: the one in the hero's hand is darker, because it is right at his eyes.</summary>
    public static void Loaf(Transform parent, Vector3 place, Material bread)
    {
        PropBuilder.Shape(parent, "Loaf", PrimitiveType.Sphere, place, BreadSize, bread);
    }

    /// <summary>The bulb that is left in the broken lamp: a small glass that hangs under the lamp's shade, at the given place.</summary>
    public static GameObject LooseBulb(Transform parent, Vector3 place)
    {
        GameObject bulb = PropBuilder.Shape(parent, "Bulb", PrimitiveType.Sphere, Vector3.zero, Vector3.one * LooseBulbSize,
            GameAssets.Plain("LooseBulb", LooseBulbColor));
        bulb.transform.position = place;
        return bulb;
    }

    /// <summary>How far under the ceiling the shade of a hanging lamp is, in meters. The loose bulb hangs right under it.</summary>
    public static float LampDropFromCeiling => LampDrop + LampShadeSize.y;

    /// <summary>A lamp fixture hanging from the ceiling, its glass broken. No light: the design takes its bulb for the hero's lamp.</summary>
    private static void BrokenLamp(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform lamp = LampFixture(parent, "Broken Lamp", layout, tile);
        PropBuilder.Shape(lamp, "Broken Glass", PrimitiveType.Sphere, Vector3.down * LampShadeSize.y, Vector3.one * LampShadeSize.y,
            GameAssets.Plain("BrokenGlass", BrokenGlassColor)).transform.localRotation = Quaternion.Euler(0f, 0f, BrokenGlassTilt);
    }

    /// <summary>The guards' strong light: a fixture with a bright bulb that doesn't flicker. Their room is lit, his cell is not.</summary>
    private static void StrongLamp(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform lamp = LampFixture(parent, StrongLampName, layout, tile);
        Light light = lamp.gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = StrongLightColor;
        light.intensity = StrongLightIntensity;
        light.range = StrongLightRange;
    }

    /// <summary>A shade on a wire, hanging from the middle of a tile's ceiling. The returned object is the shade.</summary>
    private static Transform LampFixture(Transform parent, string name, LevelLayout layout, Vector2Int tile)
    {
        Transform lamp = SetupTools.Child(parent, name).transform;
        lamp.position = layout.TileCenter(tile) + Vector3.up * (layout.HeightAt(tile) - LampDrop);
        PropBuilder.Shape(lamp, "Wire", PrimitiveType.Cylinder, Vector3.up * (LampDrop * Proportions.Half),
            new Vector3(LampWireThickness, LampDrop * Proportions.Half, LampWireThickness), PropBuilder.CableBlack);
        PropBuilder.Shape(lamp, "Shade", PrimitiveType.Cylinder, Vector3.zero, LampShadeSize, GameAssets.Plain("LampShade", LampShadeColor));
        return lamp;
    }

    /// <summary>A coil of cable on the floor, with a faint glow: one of the parts he takes to build his lamp. Returns the coil.</summary>
    public static GameObject CableCoil(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform coil = Anchor(parent, "Cable", layout, tile);
        float partLength = Waves.FullTurn * CableCoilRadius / CableCoilParts;
        for (int i = 0; i < CableCoilParts; i++)
        {
            float angle = FullCircle * i / CableCoilParts;
            Quaternion around = Quaternion.Euler(0f, angle, 0f);
            Vector3 place = new Vector3(0f, LegThickness, CableCoilRadius * Proportions.RadiusToWidth) + around * (Vector3.forward * CableCoilRadius);
            // A cylinder stands along Y, so it is laid down and turned along the circle.
            PropBuilder.Shape(coil, "Coil", PrimitiveType.Cylinder, place, new Vector3(LegThickness, partLength * Proportions.Half, LegThickness), PropBuilder.CableBlack)
                .transform.localRotation = around * Quaternion.Euler(0f, QuarterTurn, QuarterTurn);
        }
        PropBuilder.Glow(coil, CableGlowColor, CableGlowRange, CableGlowIntensity).transform.localPosition = new Vector3(0f, CableGlowHeight, CableCoilRadius * Proportions.RadiusToWidth);
        return coil.gameObject;
    }

    /// <summary>Rubble of the corridor that fell in: broken stones, and a trigger that slows the hero to half his speed.</summary>
    private static void Rubble(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform rubble = SetupTools.Child(parent, "Rubble").transform;
        rubble.position = layout.TileCenter(tile);
        var random = new System.Random(RubbleSeed + tile.x * layout.RowCount + tile.y);
        for (int i = 0; i < RubbleStones; i++)
        {
            var place = new Vector3(((float)random.NextDouble() - Proportions.Half) * layout.tileSize, 0f, ((float)random.NextDouble() - Proportions.Half) * layout.tileSize);
            float size = RubbleStoneSize * (RubbleSmallestStone + (float)random.NextDouble());
            PropBuilder.Shape(rubble, "Stone", PrimitiveType.Cube, place, new Vector3(size, size * RubbleStoneHeightPart, size * RubbleStoneDepthPart), Stone)
                .transform.localRotation = Quaternion.Euler((float)random.NextDouble() * RubbleMaxTilt, (float)random.NextDouble() * FullCircle, 0f);
        }
        BoxCollider trigger = rubble.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(layout.tileSize, RubbleTriggerHeight, layout.tileSize);
        trigger.center = Vector3.up * (RubbleTriggerHeight * Proportions.Half);
        rubble.gameObject.AddComponent<SlowZone>();
    }

    // ---------------------------------------------------------------- the dressing of the areas

    /// <summary>A flag or a map: a thin cloth with a painted picture, on the wall at the height of the eyes.</summary>
    private static void WallCloth(Transform anchor, string texture, Vector2 size)
    {
        PropBuilder.Shape(anchor, "Cloth", PrimitiveType.Cube, new Vector3(0f, WallThingHeight, ClothThickness),
            new Vector3(size.x, size.y, ClothThickness), GameAssets.Surface(texture, texture, Color.white, WallClothSmoothness));
    }

    private static void ElectricPanel(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Panel", PrimitiveType.Cube, new Vector3(0f, PanelHeight, PanelSize.z * Proportions.Half), PanelSize, PropBuilder.Metal);
        for (int i = 0; i < SwitchesInPanel; i++)
        {
            float x = (i - (SwitchesInPanel - 1) * Proportions.Half) * PanelSize.x / SwitchesInPanel;
            PropBuilder.Shape(anchor, "Switch", PrimitiveType.Cube, new Vector3(x, PanelHeight, PanelSize.z + SwitchSize.z * Proportions.Half), SwitchSize, PropBuilder.CableBlack);
        }
    }

    /// <summary>A white plastic chair. A chair blocks the way, as topic 8 says, unless blocks is false (the guard stands at his chair).</summary>
    private static void PlasticChair(Transform anchor, bool blocks)
    {
        Material plastic = GameAssets.Plain("Plastic", PlasticColor);
        float middle = SeatSize.z * Proportions.Half + WallGap;
        GameObject seat = PropBuilder.Shape(anchor, "Seat", PrimitiveType.Cube, new Vector3(0f, SeatHeight, middle), SeatSize, plastic);
        PropBuilder.Shape(anchor, "Back", PrimitiveType.Cube, new Vector3(0f, SeatHeight + ChairBackSize.y * Proportions.Half, ChairBackSize.z * Proportions.Half), ChairBackSize, plastic);
        Legs(anchor, new Vector2(SeatSize.x, SeatSize.z), SeatHeight, middle, plastic);
        if (blocks)
        {
            // The collider covers the chair from the floor to the seat.
            BoxCollider box = seat.AddComponent<BoxCollider>();
            box.center = Vector3.down * (SeatHeight * Proportions.Half / SeatSize.y);
            box.size = new Vector3(1f, (SeatHeight + SeatSize.y) / SeatSize.y, 1f);
        }
    }

    /// <summary>A low table with a kettle and glasses of tea.</summary>
    private static void TeaTable(Transform anchor)
    {
        float middle = TableTopSize.z * Proportions.Half + WallGap;
        PropBuilder.Shape(anchor, "Top", PrimitiveType.Cube, new Vector3(0f, TableHeight, middle), TableTopSize, PropBuilder.Wood);
        Legs(anchor, new Vector2(TableTopSize.x, TableTopSize.z), TableHeight, middle, PropBuilder.Wood);
        float onTop = TableHeight + TableTopSize.y * Proportions.Half;
        PropBuilder.Shape(anchor, "Kettle", PrimitiveType.Cylinder, new Vector3(KettleSideways, onTop + KettleSize.y, middle), KettleSize, PropBuilder.Metal);
        Material tea = GameAssets.Plain("Tea", TeaGlassColor);
        PropBuilder.Shape(anchor, "Glass", PrimitiveType.Cylinder, new Vector3(NearGlassSideways, onTop + CupSize.y, middle - NearGlassTowardWall), CupSize, tea);
        PropBuilder.Shape(anchor, "Glass", PrimitiveType.Cylinder, new Vector3(FarGlassSideways, onTop + CupSize.y, middle + FarGlassFromWall), CupSize, tea);
    }

    /// <summary>Four thin legs under a top of this size, standing on the floor.</summary>
    private static void Legs(Transform anchor, Vector2 top, float height, float middle, Material material)
    {
        foreach (float x in new[] { -1f, 1f })
        {
            foreach (float z in new[] { -1f, 1f })
            {
                var place = new Vector3(x * (top.x * Proportions.Half - LegThickness), height * Proportions.Half, middle + z * (top.y * Proportions.Half - LegThickness));
                PropBuilder.Shape(anchor, "Leg", PrimitiveType.Cube, place, new Vector3(LegThickness, height, LegThickness), material);
            }
        }
    }

    private static void Radio(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Radio", PrimitiveType.Cube, new Vector3(0f, RadioSize.y * Proportions.Half, RadioSize.z * Proportions.Half + WallGap), RadioSize,
            GameAssets.Plain("Radio", RadioColor));
        PropBuilder.Shape(anchor, "Antenna", PrimitiveType.Cylinder, new Vector3(RadioSize.x / AntennaPartOfWidth, RadioSize.y + AntennaLength * Proportions.Half, RadioSize.z * Proportions.Half),
            new Vector3(LegThickness * Proportions.Half, AntennaLength * Proportions.Half, LegThickness * Proportions.Half), PropBuilder.Metal).transform.localRotation = Quaternion.Euler(0f, 0f, AntennaLean);
    }

    private static void Fan(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Base", PrimitiveType.Cylinder, new Vector3(0f, LegThickness, FanBaseSize), new Vector3(FanBaseSize, LegThickness, FanBaseSize), PropBuilder.Metal);
        PropBuilder.Shape(anchor, "Pole", PrimitiveType.Cylinder, new Vector3(0f, FanPoleHeight * Proportions.Half, FanBaseSize),
            new Vector3(LegThickness, FanPoleHeight * Proportions.Half, LegThickness), PropBuilder.Metal);
        // The head is a flat round cage that faces into the room.
        PropBuilder.Shape(anchor, "Head", PrimitiveType.Cylinder, new Vector3(0f, FanPoleHeight, FanBaseSize),
            new Vector3(FanHeadSize, LegThickness, FanHeadSize), GameAssets.Plain("Plastic", PlasticColor)).transform.localRotation = Quaternion.Euler(QuarterTurn, 0f, 0f);
    }

    /// <summary>A rifle that leans against the wall.</summary>
    private static void Rifle(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Rifle", PrimitiveType.Cube, new Vector3(0f, RifleSize.y * Proportions.Half, RifleSize.z + Mathf.Sin(RifleLean * Mathf.Deg2Rad) * RifleSize.y * Proportions.Half),
            RifleSize, PropBuilder.CableBlack).transform.localRotation = Quaternion.Euler(-RifleLean, 0f, 0f);
    }

    /// <summary>A guard's mattress, thicker and softer looking than the hero's, lying along the wall.</summary>
    private static void GuardMattress(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Mattress", PrimitiveType.Cube, new Vector3(0f, GuardMattressSize.y * Proportions.Half, GuardMattressSize.z * Proportions.Half + WallGap),
            GuardMattressSize, GameAssets.Plain("GuardMattress", GuardMattressColor));
    }

    private static void SnackBags(Transform anchor)
    {
        for (int i = 0; i < SnackColors.Length; i++)
        {
            PropBuilder.Shape(anchor, "Snack", PrimitiveType.Cube, new Vector3((i - 1) * SnackSize.x * SnackSpacing, SnackSize.y * Proportions.Half, SnackSize.z * Proportions.Half + SnackStepFromWall * i),
                SnackSize, GameAssets.Plain("Snack" + i, SnackColors[i])).transform.localRotation = Quaternion.Euler(0f, i * SnackTurnStep, 0f);
        }
    }

    /// <summary>A crate of humanitarian aid. A crate blocks the way, as topic 8 says.</summary>
    public static void AidCrate(Transform anchor)
    {
        Solid(PropBuilder.Shape(anchor, "Aid Crate", PrimitiveType.Cube, new Vector3(0f, AidCrateSize.y * Proportions.Half, AidCrateSize.z * Proportions.Half + WallGap),
            AidCrateSize, PropBuilder.Wood));
    }

    /// <summary>A pack of 3 by 2 water bottles.</summary>
    private static void WaterPack(Transform anchor)
    {
        Material water = GameAssets.Plain("WaterPack", WaterColor);
        for (int x = 0; x < BottlesInPack; x++)
        {
            for (int z = 0; z < BottleRowsInPack; z++)
            {
                var place = new Vector3((x - 1) * BottleSize.x * BottleSpacing, BottleSize.y, (z + Proportions.Half) * BottleSize.z * BottleSpacing + WallGap);
                PropBuilder.Shape(anchor, "Bottle", PrimitiveType.Cylinder, place, BottleSize, water);
            }
        }
    }

    private static void FlourSack(Transform anchor)
    {
        PropBuilder.Shape(anchor, "Flour Sack", PrimitiveType.Cube, new Vector3(0f, SackSize.y * Proportions.Half, SackSize.z * Proportions.Half + WallGap), SackSize, Sack)
            .transform.localRotation = Quaternion.Euler(0f, SackTurn, 0f);
    }
}
