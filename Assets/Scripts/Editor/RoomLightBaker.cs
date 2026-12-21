using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Computes the light of the rooms' lamps once, when the scene is built, for every corner of the tunnel and of the things in it,
/// as the map simulation does. The light of the weak lamps is kept apart, so it can dip (RoomPower), and both go down when the power falls.
/// Then it joins everything that never moves into a few large shapes, one for every material in every part of the map,
/// because a thousand small shapes are much slower to draw. Call it last, when everything in the scene is built.
/// </summary>
public static class RoomLightBaker
{
    // Where a corner keeps the light, in the shader too: the steady lamps, and the weak ones. Not in channel 1, because Unity's own shapes use it.
    private const int SteadyChannel = 2;
    private const int WeakChannel = 3;

    // The map is cut into squares of this many tiles, so what is far behind him is not drawn.
    private const int TilesInSquare = 8;
    // To see if a corner sees a lamp, it is moved this far from its wall, and it stays this far inside its tile, in meters.
    private const float OffTheWall = 0.12f;
    private const float InsideTheTile = 0.03f;

    private const string BakedName = "Still Things";
    // Whoever walks is lit from every side by the lamps of his room, and the other lights fall on his sides, like on a wall.
    private const uint WalkerLayers = 0b11;

    /// <summary>What is drawn with the same material in the same part of the map.</summary>
    private readonly struct Pile
    {
        public Pile(Material material, Vector2Int square, ShadowCastingMode shadows)
        {
            Material = material;
            Square = square;
            Shadows = shadows;
        }

        public Material Material { get; }
        public Vector2Int Square { get; }
        public ShadowCastingMode Shadows { get; }
    }

    /// <summary>meshesPath is the asset that keeps the new shapes, one file for every level.</summary>
    public static void Bake(LevelLayout layout, List<RoomLight> lamps, Transform tunnel, string meshesPath)
    {
        ConnectWhoWalks(layout, lamps, tunnel);
        AssetDatabase.DeleteAsset(meshesPath);
        var file = new Mesh { name = BakedName };
        AssetDatabase.CreateAsset(file, meshesPath);

        var piles = new Dictionary<Pile, List<CombineInstance>>();
        var darkShapes = new Dictionary<Mesh, Mesh>();
        foreach (MeshRenderer part in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            if (!part.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null || !IsLitLikeAWall(part))
            {
                continue;
            }
            if (part.GetComponentInParent<LitByRoom>(true) != null)
            {
                filter.sharedMesh = Dark(filter.sharedMesh, darkShapes, file);
                continue;
            }
            Mesh lit = Light(layout, lamps, filter.sharedMesh, part.transform.localToWorldMatrix, out bool isDark);
            if (NeverChanges(part, tunnel))
            {
                Join(layout, part, lit, piles);
                Object.DestroyImmediate(part);
                Object.DestroyImmediate(filter);
            }
            else if (isDark)
            {
                filter.sharedMesh = Dark(filter.sharedMesh, darkShapes, file);
            }
            else
            {
                Save(lit, file);
                filter.sharedMesh = lit;
            }
        }
        BuildPiles(piles, tunnel, file);
    }

    /// <summary>
    /// The same shape with no light of lamps in its corners, one for everything that has this shape. It has to say so:
    /// in a shape that doesn't keep this light at all, Unity gives the material other numbers in its place.
    /// </summary>
    private static Mesh Dark(Mesh shape, Dictionary<Mesh, Mesh> darkShapes, Mesh file)
    {
        if (!darkShapes.TryGetValue(shape, out Mesh dark))
        {
            dark = Object.Instantiate(shape);
            dark.name = shape.name;
            var nothing = new Vector3[shape.vertexCount];
            dark.SetUVs(SteadyChannel, nothing);
            dark.SetUVs(WeakChannel, nothing);
            Save(dark, file);
            darkShapes[shape] = dark;
        }
        return dark;
    }

    /// <summary>Adds the shape to the file. No script reads it while the game runs, so Unity can keep it in half the size.</summary>
    private static void Save(Mesh shape, Mesh file)
    {
        var fields = new SerializedObject(shape);
        fields.FindProperty("m_IsReadable").boolValue = false;
        fields.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.AddObjectToAsset(shape, file);
    }

    private static void ConnectWhoWalks(LevelLayout layout, List<RoomLight> lamps, Transform tunnel)
    {
        RoomLights rooms = tunnel.gameObject.AddComponent<RoomLights>();
        SetupTools.SetField(rooms, "layout", layout);
        var fields = new SerializedObject(rooms);
        SerializedProperty saved = fields.FindProperty("lamps");
        saved.arraySize = lamps.Count;
        for (int i = 0; i < lamps.Count; i++)
        {
            SerializedProperty lamp = saved.GetArrayElementAtIndex(i);
            lamp.FindPropertyRelative(nameof(RoomLight.place)).vector3Value = lamps[i].place;
            lamp.FindPropertyRelative(nameof(RoomLight.light)).vector3Value = lamps[i].light;
            lamp.FindPropertyRelative(nameof(RoomLight.range)).floatValue = lamps[i].range;
            lamp.FindPropertyRelative(nameof(RoomLight.isWeak)).boolValue = lamps[i].isWeak;
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
        foreach (GuardBrain guard in Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None))
        {
            SetupTools.SetField(guard.gameObject.AddComponent<LitByRoom>(), "rooms", rooms);
            foreach (Renderer part in guard.GetComponentsInChildren<Renderer>(true))
            {
                part.renderingLayerMask = WalkerLayers;
            }
        }
    }

    private static bool IsLitLikeAWall(Renderer part)
    {
        return part.sharedMaterials.All(material => material != null && material.shader.name == GameAssets.SurfaceShader);
    }

    /// <summary>True for a part of the tunnel that no script moves, hides or changes.</summary>
    private static bool NeverChanges(Renderer part, Transform tunnel)
    {
        if (!part.transform.IsChildOf(tunnel) || !part.enabled || !part.gameObject.activeInHierarchy)
        {
            return false;
        }
        for (Transform one = part.transform; one != tunnel; one = one.parent)
        {
            if (one.GetComponent<MonoBehaviour>() != null || one.GetComponent<Animator>() != null)
            {
                return false;
            }
        }
        // What is seen through is drawn from the far to the near, so it stays in its own shape.
        return part.sharedMaterials.All(material => material.renderQueue < (int)RenderQueue.Transparent);
    }

    // ---------------------------------------------------------------- the light

    /// <summary>A copy of the shape that keeps, in every corner, the light that gets there. isDark: no lamp reaches any of them.</summary>
    private static Mesh Light(LevelLayout layout, List<RoomLight> lamps, Mesh shape, Matrix4x4 toWorld, out bool isDark)
    {
        Mesh lit = Object.Instantiate(shape);
        lit.name = shape.name;
        Vector3[] places = shape.vertices;
        Vector3[] normals = shape.normals;
        var steady = new Vector3[places.Length];
        var weak = new Vector3[places.Length];
        Matrix4x4 turns = toWorld.inverse.transpose;
        for (int corner = 0; corner < places.Length; corner++)
        {
            Vector3 place = toWorld.MultiplyPoint3x4(places[corner]);
            Vector3 facing = turns.MultiplyVector(normals[corner]).normalized;
            Vector3 eye = InsideTheRoom(layout, place + facing * OffTheWall);
            foreach (RoomLight lamp in lamps)
            {
                Vector3 light = lamp.At(place, facing);
                if (light == Vector3.zero || !RoomLights.IsClear(layout, lamp.place, eye))
                {
                    continue;
                }
                if (lamp.isWeak)
                {
                    weak[corner] += light;
                }
                else
                {
                    steady[corner] += light;
                }
            }
        }
        lit.SetUVs(SteadyChannel, steady);
        lit.SetUVs(WeakChannel, weak);
        isDark = System.Array.TrueForAll(steady, IsNothing) && System.Array.TrueForAll(weak, IsNothing);
        return lit;
    }

    private static bool IsNothing(Vector3 light)
    {
        return light == Vector3.zero;
    }

    /// <summary>The same place, or the closest one inside an open tile: a corner of the tunnel is on the face of the rock, or a little behind it.</summary>
    private static Vector3 InsideTheRoom(LevelLayout layout, Vector3 place)
    {
        Vector2Int tile = layout.TileAt(place);
        if (layout.IsWall(tile))
        {
            tile = ClosestOpen(layout, place, tile);
        }
        Vector3 center = layout.TileCenter(tile);
        float most = layout.tileSize * Proportions.Half - InsideTheTile;
        Vector3 away = place - center;
        return center + new Vector3(Mathf.Clamp(away.x, -most, most), away.y, Mathf.Clamp(away.z, -most, most));
    }

    private static Vector2Int ClosestOpen(LevelLayout layout, Vector3 place, Vector2Int tile)
    {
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

    // ---------------------------------------------------------------- the large shapes

    private static void Join(LevelLayout layout, MeshRenderer part, Mesh lit, Dictionary<Pile, List<CombineInstance>> piles)
    {
        Vector2Int tile = layout.TileAt(part.bounds.center);
        var square = new Vector2Int(tile.x / TilesInSquare, tile.y / TilesInSquare);
        Material[] materials = part.sharedMaterials;
        for (int i = 0; i < Mathf.Min(materials.Length, lit.subMeshCount); i++)
        {
            var pile = new Pile(materials[i], square, part.shadowCastingMode);
            if (!piles.TryGetValue(pile, out List<CombineInstance> shapes))
            {
                shapes = new List<CombineInstance>();
                piles[pile] = shapes;
            }
            shapes.Add(new CombineInstance { mesh = lit, subMeshIndex = i, transform = part.transform.localToWorldMatrix });
        }
    }

    private static void BuildPiles(Dictionary<Pile, List<CombineInstance>> piles, Transform tunnel, Mesh file)
    {
        Transform parent = SetupTools.Child(tunnel, BakedName).transform;
        foreach (KeyValuePair<Pile, List<CombineInstance>> pile in piles)
        {
            var mesh = new Mesh { name = pile.Key.Material.name + " " + pile.Key.Square, indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(pile.Value.ToArray(), true, true);
            mesh.Optimize();
            Save(mesh, file);
            GameObject shape = SetupTools.Child(parent, mesh.name);
            shape.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer look = shape.AddComponent<MeshRenderer>();
            look.sharedMaterial = pile.Key.Material;
            look.shadowCastingMode = pile.Key.Shadows;
        }
    }
}
