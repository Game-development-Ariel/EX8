using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Builds the rooms of a level from its SceneryPlan: every thing in its place and in its color, and the lamps.
/// A lamp has no shadows, because dozens of shadows are too slow in the browser. Instead, the builder finds which parts of the
/// tunnel every lamp can reach, and it lights only them (see LightOnlyWhatIsReached). So the blue light of the hall doesn't pass through a wall.
/// </summary>
public static class SceneryBuilder
{
    private const string StoneMeshPath = "Assets/Meshes/SceneryStone.asset";
    private const string BeamMeshPath = "Assets/Meshes/SceneryBeam.asset";
    private const string MaterialsPrefix = "Scenery";
    private static readonly Color AmbientColor = new Color(0.229f, 0.245f, 0.276f);
    // The feet of the things are dark, so they stand on the floor and don't float over it.
    private const string DarkAtTheFloor = "_DarkAtTheFloor";
    private const float GoldenRatio = 1.618034f;

    // ---- how shiny the materials are (0 is chalk, 1 is a mirror)
    private const float RoughSmoothness = 0.08f;
    private const float WoodSmoothness = 0.2f;
    private const float MetalSmoothness = 0.45f;
    private const float WaterSmoothness = 0.9f;
    // The floor is seen a little through the water.
    private const float WaterOpacity = 0.72f;
    // Glowing parts are brighter than white, so the bloom effect spreads their light.
    private const float GlowStrength = 1.7f;
    // How much of the beam is seen next to the lamp. It fades to nothing at its end.
    private const float BeamAtLamp = 0.1f;
    private const float BeamAlpha = 0.16f;
    // Turns the beam, which is built forward, to fall down.
    private const float BeamTurn = 90f;

    // ---- what stops people at the piles and the tables. The plan has only their looks.
    private const float PileHeight = 1.75f;
    private const float PileWidth = 1.3f;
    private const float TableHeight = 0.72f;
    private static readonly Vector2 TableTop = new Vector2(1.5f, 0.9f);

    // ---- rendering layers: 32 groups, and a lamp lights only the parts that share a group with it
    // The groups have names in the project's settings (Tags and Layers > Rendering Layers). Unity ignores a group without a name.
    // Every part is in the first group, where the flashlights and the other lights of the game are.
    private const uint EveryLight = 1u;
    private const uint AllGroups = uint.MaxValue;
    private const int GroupsForLamps = 31;
    // To know if a lamp reaches a tile, its middle and four points next to its corners are checked. This is their distance from the middle, in tiles.
    private const float NearTheCorner = 0.45f;
    // To see if a corner of the tunnel sees a lamp, it is moved this far from its wall, and it stays this far inside its tile, in meters.
    private const float InsideTheTile = 0.03f;
    private const float OffTheWall = 0.12f;
    private const int LampsWithShadow = 3;
    // The line from a lamp to a point is checked this often, in tiles.
    private const float LineStep = 0.1f;

    /// <summary>
    /// Builds the things and the lamps under the tunnel, and returns the lamps.
    /// The lamps make the colors of the rooms, so the light that is everywhere is weaker than in the tutorial.
    /// </summary>
    public static List<Light> Build(SceneryPlan plan, LevelLayout layout, Transform tunnel)
    {
        Transform scenery = SetupTools.Child(tunnel, "Scenery").transform;
        RenderSettings.ambientLight = AmbientColor;
        // There is no sky down here, so the water and the metal have nothing blue to mirror.
        RenderSettings.reflectionIntensity = 0f;
        var lamps = new List<Light>();
        Mesh stone = StoneMesh();
        foreach (SceneryThing thing in plan.things)
        {
            Transform parent = SetupTools.Child(scenery, thing.name).transform;
            var glowing = new List<Object>();
            foreach (SceneryPart part in thing.parts)
            {
                GameObject shape = Shape(parent, part, stone);
                if (part.material == SceneryMaterial.Glow)
                {
                    glowing.Add(shape);
                }
            }
            foreach (SceneryLamp lamp in thing.lamps)
            {
                lamps.Add(Lamp(parent, lamp, glowing));
            }
        }
        Blocks(layout, scenery);
        return lamps;
    }

    private static GameObject Shape(Transform parent, SceneryPart part, Mesh stone)
    {
        PrimitiveType type = part.shape switch
        {
            SceneryShape.Cylinder => PrimitiveType.Cylinder,
            SceneryShape.Ball => PrimitiveType.Sphere,
            SceneryShape.Sheet => PrimitiveType.Quad,
            _ => PrimitiveType.Cube,
        };
        Vector3 scale = part.size;
        if (part.shape == SceneryShape.Cylinder)
        {
            // A cylinder primitive is 2 units long.
            scale.y *= Proportions.Half;
        }
        GameObject shape = PropBuilder.Shape(parent, part.shape.ToString(), type, part.place, scale, MaterialOf(part));
        shape.transform.localRotation = Quaternion.Euler(part.turn);
        if (part.shape == SceneryShape.Stone)
        {
            shape.GetComponent<MeshFilter>().sharedMesh = stone;
        }
        return shape;
    }

    /// <summary>The material of a part. Parts of the same stuff and the same color share one.</summary>
    private static Material MaterialOf(SceneryPart part)
    {
        Material material = PlainMaterialOf(part);
        if (material.HasProperty(DarkAtTheFloor))
        {
            material.SetFloat(DarkAtTheFloor, 1f);
        }
        return material;
    }

    private static Material PlainMaterialOf(SceneryPart part)
    {
        string name = MaterialsPrefix + part.material + ColorUtility.ToHtmlStringRGB(part.color * Proportions.Half);
        switch (part.material)
        {
            case SceneryMaterial.Metal:
                return GameAssets.Surface(name, "Metal", part.color, MetalSmoothness);
            case SceneryMaterial.Wood:
                return GameAssets.Surface(name, "Wood", part.color, WoodSmoothness);
            case SceneryMaterial.Plain:
                return GameAssets.Plain(name, part.color);
            case SceneryMaterial.Water:
                Material water = GameAssets.SeeThrough(name, part.color, WaterOpacity);
                water.SetFloat(GameAssets.SmoothnessProperty, WaterSmoothness);
                return water;
            case SceneryMaterial.TallyMarks:
                return GameAssets.Decal("TallyMarks", "TallyMarks");
            case SceneryMaterial.Glow:
                return GameAssets.Glowing(name, part.color * GlowStrength);
            default:
                // The rest are pictures with the same name: concrete, earth, sacks, cloth, flags and the map.
                return GameAssets.Surface(name, part.material.ToString(), part.color, RoughSmoothness);
        }
    }

    /// <summary>A lamp. When the power falls it goes almost dark, with the glass that glows.</summary>
    private static Light Lamp(Transform parent, SceneryLamp lamp, List<Object> glowing)
    {
        GameObject thing = SetupTools.Child(parent, "Lamp");
        thing.transform.localPosition = lamp.place;
        Light light = thing.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = lamp.color;
        light.intensity = lamp.strength;
        light.range = lamp.range;
        light.shadows = LightShadows.None;

        var glows = new List<Object>(glowing.ConvertAll(part => (Object)((GameObject)part).GetComponent<Renderer>()));
        if (lamp.beamLength > 0f)
        {
            GameObject beam = SetupTools.Child(thing.transform, "Beam");
            beam.transform.localRotation = Quaternion.Euler(BeamTurn, 0f, 0f);
            beam.AddComponent<MeshFilter>().sharedMesh = GuardBuilder.BeamMesh(BeamMeshPath, lamp.beamAngle, lamp.beamLength, BeamAtLamp, 0f);
            Color color = lamp.color;
            color.a = BeamAlpha;
            MeshRenderer air = beam.AddComponent<MeshRenderer>();
            air.sharedMaterial = GameAssets.Additive(MaterialsPrefix + "Beam", null, color);
            glows.Add(air);
        }
        RoomLamp room = thing.AddComponent<RoomLamp>();
        SetupTools.SetField(room, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(room, "powerBack", GameAssets.PowerBack);
        SetupTools.SetField(room, "bulb", light);
        SetupTools.SetArray(room, "glowing", glows.ToArray());
        SetupTools.SetFlag(room, "isWeak", lamp.flickers);
        return light;
    }

    /// <summary>What nobody walks through: a pile of crates or a shelf, which also hides whoever is behind it, and a low table, which doesn't.</summary>
    private static void Blocks(LevelLayout layout, Transform scenery)
    {
        foreach (Vector2Int tile in layout.FindAll(LevelLayout.Crates))
        {
            Block(layout, scenery, tile, new Vector3(PileWidth, PileHeight, PileWidth)).layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
        }
        foreach (Vector2Int tile in layout.FindAll(LevelLayout.LowTable))
        {
            Block(layout, scenery, tile, new Vector3(TableTop.x, TableHeight, TableTop.y));
        }
    }

    private static GameObject Block(LevelLayout layout, Transform scenery, Vector2Int tile, Vector3 size)
    {
        GameObject block = SetupTools.Child(scenery, "Block");
        block.transform.position = layout.TileCenter(tile) + Vector3.up * (size.y * Proportions.Half);
        block.AddComponent<BoxCollider>().size = size;
        return block;
    }

    /// <summary>
    /// Puts every lamp in a group of its own, and every part of the tunnel in the groups of the lamps that reach it.
    /// What moves (the guards, the doors, the hero's hands) is in all the groups, because it can be anywhere.
    /// Call it last, when everything in the scene is built.
    /// </summary>
    public static void LightOnlyWhatIsReached(LevelLayout layout, List<Light> lamps, Transform tunnel)
    {
        for (int i = 0; i < lamps.Count; i++)
        {
            lamps[i].GetUniversalAdditionalLightData().renderingLayers = GroupOf(i);
        }
        var groups = new Dictionary<Vector2Int, uint>();
        foreach (Renderer part in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!part.transform.IsChildOf(tunnel))
            {
                part.renderingLayerMask = AllGroups;
                continue;
            }
            Vector2Int tile = OpenTileAt(layout, part.bounds.center);
            if (!groups.TryGetValue(tile, out uint reached))
            {
                reached = EveryLight;
                for (int i = 0; i < lamps.Count; i++)
                {
                    reached |= Reaches(layout, lamps[i], tile) ? GroupOf(i) : 0u;
                }
                groups[tile] = reached;
            }
            part.renderingLayerMask = reached;
            if (part.transform.parent.name == TunnelBuilder.TilesName)
            {
                KeepWhatEveryCornerSees(layout, lamps, tile, part);
            }
        }
        RoomLightBuilder.Build(layout, groups, tunnel);
    }

    private static uint GroupOf(int lamp)
    {
        return EveryLight << GroupNumber(lamp);
    }

    private static int GroupNumber(int lamp)
    {
        return lamp % GroupsForLamps + 1;
    }

    /// <summary>
    /// The shadows of the pillars and the corners. For a lamp that only a part of the tile sees, every corner of the tile's net keeps
    /// if it sees the lamp, and the material makes the edge between them soft. A tile keeps three such lamps, the closest ones.
    /// </summary>
    private static void KeepWhatEveryCornerSees(LevelLayout layout, List<Light> lamps, Vector2Int tile, Renderer tilePart)
    {
        Mesh net = tilePart.GetComponent<MeshFilter>().sharedMesh;
        Vector3[] places = net.vertices;
        Vector3[] normals = net.normals;
        Color[] shades = net.colors;
        Vector3 center = layout.TileCenter(tile);
        float most = layout.tileSize * Proportions.Half - InsideTheTile;
        var partly = new List<(int Lamp, bool[] Seen)>();
        float WrongLight((int Lamp, bool[] Seen) one)
        {
            Light lamp = lamps[one.Lamp];
            float far = Vector3.Distance(lamp.transform.position, center) / lamp.range;
            return HiddenPart(one.Seen) * lamp.intensity * Mathf.Max(0f, 1f - far * far);
        }
        for (int i = 0; i < lamps.Count; i++)
        {
            if (!Reaches(layout, lamps[i], tile))
            {
                continue;
            }
            Vector2 from = OnTheMap(layout, lamps[i].transform.position);
            var seen = new bool[places.Length];
            for (int corner = 0; corner < places.Length; corner++)
            {
                // A little inside the tile, because the corner itself is on the face of the rock, or a little behind it.
                Vector3 away = places[corner] + normals[corner] * OffTheWall - center;
                Vector3 inside = center + new Vector3(Mathf.Clamp(away.x, -most, most), 0f, Mathf.Clamp(away.z, -most, most));
                seen[corner] = IsClear(layout, from, OnTheMap(layout, inside));
            }
            if (System.Array.Exists(seen, isSeen => !isSeen))
            {
                partly.Add((i, seen));
            }
        }
        // The lamps whose light would be the most wrong on the hidden corners come first.
        partly.Sort((a, b) => WrongLight(b).CompareTo(WrongLight(a)));
        var groups = new Vector3();
        for (int kept = 0; kept < Mathf.Min(partly.Count, LampsWithShadow); kept++)
        {
            groups[kept] = GroupNumber(partly[kept].Lamp);
            for (int corner = 0; corner < shades.Length; corner++)
            {
                // Red is the shade, and the three others are the lamps.
                shades[corner][kept + 1] = partly[kept].Seen[corner] ? 1f : 0f;
            }
        }
        // There is no place for more. A lamp that most of the tile doesn't see is left out, and any other lights all of it.
        for (int i = LampsWithShadow; i < partly.Count; i++)
        {
            if (HiddenPart(partly[i].Seen) > Proportions.Half)
            {
                tilePart.renderingLayerMask &= ~GroupOf(partly[i].Lamp);
            }
        }
        net.colors = shades;
        net.SetUVs(1, System.Array.ConvertAll(places, _ => groups));
        EditorUtility.SetDirty(net);
    }

    private static float HiddenPart(bool[] seen)
    {
        return (float)System.Array.FindAll(seen, isSeen => !isSeen).Length / seen.Length;
    }

    private static Vector2 OnTheMap(LevelLayout layout, Vector3 place)
    {
        return new Vector2(place.x, -place.z) / layout.tileSize;
    }

    /// <summary>The tile a part is in. A flag on a wall is a little inside the rock, so then it is the closest open tile.</summary>
    private static Vector2Int OpenTileAt(LevelLayout layout, Vector3 place)
    {
        Vector2Int tile = layout.TileAt(place);
        if (!layout.IsWall(tile))
        {
            return tile;
        }
        Vector2Int closest = tile;
        float distance = float.MaxValue;
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            float far = (layout.TileCenter(tile + side) - place).sqrMagnitude;
            if (!layout.IsWall(tile + side) && far < distance)
            {
                closest = tile + side;
                distance = far;
            }
        }
        return closest;
    }

    private static bool Reaches(LevelLayout layout, Light lamp, Vector2Int tile)
    {
        Vector2 from = OnTheMap(layout, lamp.transform.position);
        if (Vector2.Distance(from, tile) * layout.tileSize > lamp.range + layout.tileSize)
        {
            return false;
        }
        var offsets = new[]
        {
            Vector2.zero, new Vector2(NearTheCorner, NearTheCorner), new Vector2(-NearTheCorner, NearTheCorner),
            new Vector2(NearTheCorner, -NearTheCorner), new Vector2(-NearTheCorner, -NearTheCorner),
        };
        return System.Array.Exists(offsets, offset => IsClear(layout, from, tile + offset));
    }

    private static bool IsClear(LevelLayout layout, Vector2 from, Vector2 to)
    {
        int steps = Mathf.CeilToInt(Vector2.Distance(from, to) / LineStep);
        for (int i = 1; i <= steps; i++)
        {
            Vector2 at = Vector2.Lerp(from, to, (float)i / steps);
            if (layout.IsWall(Vector2Int.RoundToInt(at)))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>A rough stone, one unit wide: twenty flat faces between twelve corners.</summary>
    private static Mesh StoneMesh()
    {
        Mesh saved = AssetDatabase.LoadAssetAtPath<Mesh>(StoneMeshPath);
        if (saved != null)
        {
            return saved;
        }
        // The corners of the shape are the corners of three golden rectangles, one across each axis.
        var corners = new List<Vector3>();
        foreach (float a in new[] { -1f, 1f })
        {
            foreach (float b in new[] { -GoldenRatio, GoldenRatio })
            {
                corners.Add(new Vector3(0f, a, b).normalized * Proportions.Half);
                corners.Add(new Vector3(a, b, 0f).normalized * Proportions.Half);
                corners.Add(new Vector3(b, 0f, a).normalized * Proportions.Half);
            }
        }
        // Three corners make a face when each two of them are neighbors. The neighbors of a corner are the closest to it.
        float edge = float.MaxValue;
        for (int i = 1; i < corners.Count; i++)
        {
            edge = Mathf.Min(edge, Vector3.Distance(corners[0], corners[i]));
        }
        bool AreNeighbors(int a, int b) => Mathf.Approximately(Vector3.Distance(corners[a], corners[b]), edge);
        var parts = new MeshParts(1, 1f);
        for (int a = 0; a < corners.Count; a++)
        {
            for (int b = a + 1; b < corners.Count; b++)
            {
                for (int c = b + 1; c < corners.Count; c++)
                {
                    if (AreNeighbors(a, b) && AreNeighbors(b, c) && AreNeighbors(a, c))
                    {
                        parts.AddTriangle(0, corners[a], corners[b], corners[c], (corners[a] + corners[b] + corners[c]).normalized);
                    }
                }
            }
        }
        Mesh mesh = parts.ToMesh("Scenery Stone");
        AssetDatabase.CreateAsset(mesh, StoneMeshPath);
        return mesh;
    }
}
