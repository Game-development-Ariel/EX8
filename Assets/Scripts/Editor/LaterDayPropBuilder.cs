using UnityEngine;

/// <summary>
/// Builds the shapes that only the days after day 23 have: the switch of the electricity, the coil of cable, the bulb on its crate,
/// and the page at the dead end. Every shape is built around its own place. Sizes are in meters.
/// </summary>
public static class LaterDayPropBuilder
{
    // A cylinder stands up. Turned a quarter of a circle it lies down.
    private const float QuarterTurn = 90f;

    // ---- the cable: three rings on top of each other, every one smaller than the one under it. A ring is made of short straight parts
    private const int Rings = 3;
    private const int PartsInRing = 22;
    private const float WidestRing = 0.17f;
    private const float RingGetsSmaller = 0.03f;
    private const float LowestRing = 0.03f;
    private const float RingAboveRing = 0.04f;
    private const float CableThickness = 0.044f;
    private static readonly Color CableColor = new Color(0.945f, 0.596f, 0.443f);

    // ---- the bulb: a glass on its metal base, on top of a crate. Its place is the top of the crate
    private const float GlassSize = 0.15f;
    private const float GlassHeight = 0.12f;
    private static readonly Color GlassColor = new Color(1f, 0.974f, 0.882f);
    private static readonly Vector3 BaseSize = new Vector3(0.07f, 0.04f, 0.07f);
    private const float BaseHeight = 0.01f;
    private static readonly Color BaseColor = new Color(0.8f, 0.8f, 0.8f);
    private static readonly Vector3 CrateSize = new Vector3(0.5f, 0.68f, 0.5f);
    private const float CrateMiddle = -0.38f;
    private static readonly Color CrateColor = new Color(0.729f, 0.647f, 0.538f);

    // ---- the switch: a plate on the wall, two blades that turn around a pin, and a red handle across their ends
    private static readonly Vector3 PlateSize = new Vector3(0.34f, 0.8f, 0.03f);
    private static readonly Color PlateColor = new Color(0.931f, 0.825f, 0.365f);
    private const float PinFromWall = 0.075f;
    private const float BladeToTheSide = 0.07f;
    private static readonly Vector3 BladeSize = new Vector3(0.014f, 0.33f, 0.026f);
    private const float BladeMiddle = 0.165f;
    private static readonly Color CopperColor = new Color(0.882f, 0.721f, 0.522f);
    private const float HandleHeight = 0.345f;
    // A cylinder primitive is 2 units long, so its Y scale is half its length.
    private static readonly Vector3 HandleSize = new Vector3(0.042f, 0.1f, 0.042f);
    private static readonly Color HandleColor = new Color(0.922f, 0.443f, 0.365f);

    // ---- the page: an old sheet on the floor
    private static readonly Vector3 PageSize = new Vector3(0.15f, 0.006f, 0.2f);
    private static readonly Color PageColor = new Color(0.98f, 0.96f, 0.93f);

    /// <summary>A coil of torn cable on the floor.</summary>
    public static void Cable(Transform parent)
    {
        Material copper = GameAssets.Plain("TornCable", CableColor);
        for (int ring = 0; ring < Rings; ring++)
        {
            float radius = WidestRing - ring * RingGetsSmaller;
            float partLength = Waves.FullTurn * radius / PartsInRing;
            Vector3 middle = Vector3.up * (LowestRing + ring * RingAboveRing);
            for (int i = 0; i < PartsInRing; i++)
            {
                Quaternion around = Quaternion.Euler(0f, Waves.FullTurn * Mathf.Rad2Deg * i / PartsInRing, 0f);
                PropBuilder.Shape(parent, "Cable", PrimitiveType.Cylinder, middle + around * Vector3.forward * radius,
                    new Vector3(CableThickness, partLength * Proportions.Half, CableThickness), copper)
                    .transform.localRotation = around * Quaternion.Euler(0f, 0f, QuarterTurn);
            }
        }
    }

    /// <summary>A crate with a bulb on it. Returns the bulb, which is hidden when the hero takes it.</summary>
    public static GameObject BulbOnCrate(Transform parent)
    {
        PropBuilder.Shape(parent, "Crate", PrimitiveType.Cube, Vector3.up * CrateMiddle, CrateSize, GameAssets.Plain("BulbCrate", CrateColor));
        GameObject bulb = SetupTools.Child(parent, "Bulb");
        PropBuilder.Shape(bulb.transform, "Glass", PrimitiveType.Sphere, Vector3.up * GlassHeight, Vector3.one * GlassSize, GameAssets.Plain("BulbGlass", GlassColor));
        PropBuilder.Shape(bulb.transform, "Base", PrimitiveType.Cylinder, Vector3.up * BaseHeight, BaseSize, GameAssets.Plain("BulbBase", BaseColor));
        return bulb;
    }

    /// <summary>The switch on the wall. The parent's forward (+Z) points into the room. Returns the part that turns, and the handle at its end.</summary>
    public static Transform Lever(Transform parent, out Transform handle)
    {
        PropBuilder.Shape(parent, "Plate", PrimitiveType.Cube, Vector3.forward * (PlateSize.z * Proportions.Half), PlateSize, GameAssets.Plain("LeverPlate", PlateColor));
        Transform bar = SetupTools.Child(parent, "Bar").transform;
        bar.localPosition = Vector3.forward * PinFromWall;
        Material copper = GameAssets.Plain("Copper", CopperColor);
        foreach (float side in new[] { -BladeToTheSide, BladeToTheSide })
        {
            PropBuilder.Shape(bar, "Blade", PrimitiveType.Cube, new Vector3(side, BladeMiddle, 0f), BladeSize, copper);
        }
        handle = SetupTools.Child(bar, "Handle").transform;
        handle.localPosition = Vector3.up * HandleHeight;
        PropBuilder.Shape(handle, "Grip", PrimitiveType.Cylinder, Vector3.zero, HandleSize, GameAssets.Plain("LeverHandle", HandleColor))
            .transform.localRotation = Quaternion.Euler(0f, 0f, QuarterTurn);
        return bar;
    }

    /// <summary>A page that somebody left on the floor.</summary>
    public static void Page(Transform parent)
    {
        PropBuilder.Shape(parent, "Page", PrimitiveType.Cube, Vector3.up * (PageSize.y * Proportions.Half), PageSize, GameAssets.Plain("OldPage", PageColor));
    }
}
