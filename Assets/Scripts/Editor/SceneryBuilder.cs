using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the rooms of a level from its SceneryPlan: every thing in its place and in its color, and the lamps.
/// A lamp is not a live light, because dozens of them are too slow in the browser. RoomLightBaker computes their light once, when the scene is built.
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
    // How much light a beam adds to what is behind it, and how wide it is at the lamp, in meters.
    private const float BeamAlpha = 0.03f;
    private const float BeamWidthAtLamp = 0.5f;
    // Turns the beam, which is built forward, to fall down.
    private const float BeamTurn = 90f;

    // ---- what stops people at the piles and the tables. The plan has only their looks.
    private const float PileHeight = 1.75f;
    private const float PileWidth = 1.3f;
    private const float TableHeight = 0.72f;
    private static readonly Vector2 TableTop = new Vector2(1.5f, 0.9f);

    /// <summary>
    /// Builds the things and the lamps under the tunnel, and returns the lamps.
    /// The lamps make the colors of the rooms, so the light that is everywhere is weaker than in the tutorial.
    /// </summary>
    public static List<RoomLight> Build(SceneryPlan plan, LevelLayout layout, Transform tunnel)
    {
        Transform scenery = SetupTools.Child(tunnel, "Scenery").transform;
        RenderSettings.ambientLight = AmbientColor;
        // There is no sky down here, so the water and the metal have nothing blue to mirror.
        RenderSettings.reflectionIntensity = 0f;
        var lamps = new List<RoomLight>();
        var glowing = new List<Object>();
        var glowingWeakly = new List<Object>();
        Mesh stone = StoneMesh();
        foreach (SceneryThing thing in plan.things)
        {
            Transform parent = SetupTools.Child(scenery, thing.name).transform;
            // Everything that glows in a thing glows with its lamp.
            List<Object> glows = thing.lamps.Exists(lamp => lamp.flickers) ? glowingWeakly : glowing;
            foreach (SceneryPart part in thing.parts)
            {
                GameObject shape = Shape(parent, part, stone);
                if (part.material == SceneryMaterial.Glow)
                {
                    glows.Add(shape.GetComponent<Renderer>());
                }
            }
            foreach (SceneryLamp lamp in thing.lamps)
            {
                lamps.Add(new RoomLight(parent.TransformPoint(lamp.place), lamp.color, lamp.strength, lamp.range, lamp.flickers));
                if (lamp.beamLength > 0f)
                {
                    glows.Add(Beam(parent, lamp));
                }
            }
        }
        // On the tunnel itself, because the things under a script are not joined into large shapes (RoomLightBaker).
        RoomPower power = tunnel.gameObject.AddComponent<RoomPower>();
        SetupTools.SetField(power, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(power, "powerBack", GameAssets.PowerBack);
        SetupTools.SetArray(power, "glowing", glowing.ToArray());
        SetupTools.SetArray(power, "glowingWeakly", glowingWeakly.ToArray());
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

    /// <summary>The light that is seen falling through the air under a strong lamp.</summary>
    private static Renderer Beam(Transform parent, SceneryLamp lamp)
    {
        GameObject beam = SetupTools.Child(parent, "Beam");
        beam.transform.localPosition = lamp.place;
        beam.transform.localRotation = Quaternion.Euler(BeamTurn, 0f, 0f);
        beam.AddComponent<MeshFilter>().sharedMesh = GuardBuilder.BeamMesh(BeamMeshPath, lamp.beamAngle, lamp.beamLength, 1f, 1f, BeamWidthAtLamp);
        Color color = lamp.color;
        color.a = BeamAlpha;
        MeshRenderer air = beam.AddComponent<MeshRenderer>();
        air.sharedMaterial = GameAssets.Additive(MaterialsPrefix + "Beam", null, color);
        return air;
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
