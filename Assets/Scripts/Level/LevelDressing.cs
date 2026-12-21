using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The things that dress the areas of the tunnel, from the world-building chapter of the design (topic 8).</summary>
public enum PropKind
{
    // Hanging from the ceiling.
    HangingBulb,
    StrongLamp,
    BrokenLamp,
    // On a wall.
    PalestinianFlag,
    HamasFlag,
    WallMap,
    ElectricPanel,
    // On the floor.
    PlasticChair,
    TeaTable,
    Radio,
    Fan,
    Rifle,
    GuardMattress,
    SnackBags,
    AidCrate,
    WaterPack,
    FlourSack,
    Bucket,
    Journal,
}

/// <summary>How many of one kind of thing an area gets.</summary>
[Serializable]
public class PropCount
{
    public PropKind kind;
    [Min(0)] public int count = 1;

    /// <summary>Where this kind of thing stands: from the ceiling, on a wall, or on the floor.</summary>
    public static PropPlace PlaceOf(PropKind kind)
    {
        switch (kind)
        {
            case PropKind.HangingBulb:
            case PropKind.StrongLamp:
            case PropKind.BrokenLamp:
                return PropPlace.Ceiling;
            case PropKind.PalestinianFlag:
            case PropKind.HamasFlag:
            case PropKind.WallMap:
            case PropKind.ElectricPanel:
                return PropPlace.Wall;
            default:
                return PropPlace.Floor;
        }
    }
}

/// <summary>What the floor of an area is made of.</summary>
public enum FloorKind
{
    Earth,
    Concrete,
    Metal,
}

/// <summary>The look of one area: its floor, the color of its walls and the things in it.</summary>
[Serializable]
public class ZoneDressing
{
    public Zone zone;

    public FloorKind floor;

    [Tooltip("Multiplies the texture of the floor")]
    public Color floorTint = Color.white;

    [Tooltip("Multiplies the concrete of the walls and the ceiling")]
    public Color wallTint = Color.white;

    [Tooltip("The things in this area. The builder spreads them over the area's tiles")]
    public List<PropCount> props = new List<PropCount>();
}

/// <summary>
/// The dressing shared by all the levels: what every area looks like and what stands in it, the layers of earth
/// in the tunnel the hero digs, and the soft light that marks a quiet place. One asset, so the same area looks
/// the same in every level, and a change here changes all of them. Nothing here is code: a new thing in an area is a new line.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Level Dressing")]
public class LevelDressing : ScriptableObject
{
    [Tooltip("One line for every area")]
    public List<ZoneDressing> zones = new List<ZoneDressing>();

    [Tooltip("The colors of the earth the hero digs through, from the sandbags outward: sand, wet brown earth, dark earth")]
    public Color[] earthLayers = new Color[0];

    [Header("Places to pray (the mattress and the hiding places)")]
    [Tooltip("The color of the soft light on the sign of a place to pray")]
    public Color quietLightColor = Color.white;

    [Tooltip("How bright it is. 0 turns the marking off")]
    [Min(0f)] public float quietLightIntensity = 1f;

    [Tooltip("How far it reaches, in meters")]
    [Min(0f)] public float quietLightRange = 2f;

    /// <summary>The dressing of an area, or null if the asset has no line for it.</summary>
    public ZoneDressing For(Zone zone)
    {
        return zones.Find(dressing => dressing.zone == zone);
    }

    /// <summary>
    /// The earth layer of a tunnel tile, from how many steps it is from the sandbags and how many steps the whole tunnel is.
    /// The tunnel is cut into equal parts, one for each layer: the first part is sand, the last is dark earth.
    /// </summary>
    public static int LayerAt(int steps, int longest, int layerCount)
    {
        if (layerCount <= 0)
        {
            return 0;
        }
        if (longest <= 0)
        {
            return 0;
        }
        // Step 1 is the first tile after the sandbags, and the longest step is the last tile: both ends are inside the range.
        int layer = (steps - 1) * layerCount / longest;
        return Mathf.Clamp(layer, 0, layerCount - 1);
    }
}
