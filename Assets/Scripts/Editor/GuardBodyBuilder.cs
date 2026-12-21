using UnityEngine;

/// <summary>The parts of a guard's body that move. GuardBodyBuilder gives them to GuardBuilder, which connects them.</summary>
public class GuardBodyParts
{
    /// <summary>All of him. It sits down and lies down.</summary>
    public Transform Body;

    /// <summary>The neck turns to the side, and the head on it nods and tilts.</summary>
    public Transform Neck;
    public Transform Head;
    public Transform LeftLeg;
    public Transform RightLeg;
    public Transform RifleArm;
    public Transform FlashlightArm;
    public GameObject Rifle;

    /// <summary>The burning end of his cigarette, hidden until he smokes.</summary>
    public GameObject Ember;
}

/// <summary>
/// The body of a guard and what he wears: dark green fatigues, a black mask with a slit for the eyes, the green headband,
/// a vest with pouches, gloves and boots, and a rifle across his chest. His left hand holds the rifle, and his right one the flashlight.
/// The legs and the arms hang from pivots (the hip and the shoulder), so GuardBody can swing them and GuardPoses can sit him down.
/// Sizes are in meters, as in the map simulation.
/// </summary>
public static class GuardBodyBuilder
{
    // ---- what he wears. The numbers are the web colors of the simulation.
    private static readonly Color FatiguesColor = Hex(0x343a30);
    private static readonly Color TrousersColor = Hex(0x2a2e27);
    private static readonly Color CuffColor = Hex(0x2a2f27);
    private static readonly Color VestColor = Hex(0x20241d);
    private static readonly Color PouchColor = Hex(0x2c3227);
    private static readonly Color MaskColor = Hex(0x16171a);
    private static readonly Color HeadbandColor = Hex(0x1d6b3a);
    private static readonly Color SkinColor = Hex(0x9c7355);
    private static readonly Color BootsColor = Hex(0x0e0e0f);
    private static readonly Color RifleColor = Hex(0x111214);
    private static readonly Color EmberColor = Hex(0xff7a2a);

    // ---- how he is lit. In the simulation he gets the same light of a lamp from every side, and much less of it than a wall gets.
    // These are his parts of what a wall gets: of a lamp in front of it, and of the light that is everywhere.
    private const string LampPartProperty = "_LampPart";
    private const float LampPart = 0.215f;
    private const string AmbientPartProperty = "_AmbientPart";
    private const float AmbientPart = 0.58f;

    // ---- the upper body. Heights are above the hip.
    private const float HipHeight = 0.84f;
    private const float ShoulderHeight = 0.54f;
    private const float ShoulderWidth = 0.25f;
    private static readonly Vector3 TorsoPlace = new Vector3(0f, 0.28f, 0f);
    private const float TorsoTop = 0.2f;
    private const float TorsoBottom = 0.17f;
    private const float TorsoLength = 0.62f;
    private static readonly Vector3 TorsoFlat = new Vector3(1f, 1f, 0.7f);
    private static readonly Vector3 VestPlace = new Vector3(0f, 0.33f, 0f);
    private static readonly Vector3 VestSize = new Vector3(0.4f, 0.42f, 0.3f);
    private static readonly Vector3 PouchPlace = new Vector3(0f, 0.18f, 0.17f);
    private static readonly Vector3 PouchSize = new Vector3(0.09f, 0.14f, 0.06f);
    private const float PouchSpacing = 0.12f;
    private const int PouchesToEachSide = 1;

    // ---- the head: the mask, the headband around it, and the slit of the eyes
    private const float HeadHeight = 0.74f;
    private const float MaskSize = 0.25f;
    private static readonly Vector3 HeadbandPlace = new Vector3(0f, 0.045f, 0f);
    private static readonly Vector3 HeadbandScale = new Vector3(0.26f, 0.0275f, 0.26f);
    private static readonly Vector3 EyesPlace = new Vector3(0f, 0f, 0.118f);
    private static readonly Vector3 EyesSize = new Vector3(0.15f, 0.035f, 0.02f);

    // ---- an arm: from the shoulder to the elbow, and from it to the fist
    private const float UpperArm = 0.29f;
    private const float UpperArmTop = 0.062f;
    private const float UpperArmBottom = 0.05f;
    // The sleeve of the forearm, and the way from the elbow to the middle of the fist.
    private const float Sleeve = 0.23f;
    private const float SleeveTop = 0.05f;
    private const float SleeveBottom = 0.037f;
    private const float ElbowToFist = 0.335f;
    private const float ShoulderSize = 0.132f;
    private const float ElbowSize = 0.1f;
    private static readonly Vector3 CuffScale = new Vector3(0.082f, 0.015f, 0.082f);
    private const float CuffPlace = 0.22f;
    private static readonly Vector3 FistSize = new Vector3(0.085f, 0.1f, 0.085f);
    // How far each elbow is bent, in degrees.
    private const float RifleElbow = 74f;
    private const float FlashlightElbow = 85.4f;
    // How each arm is held. A negative turn around the shoulder brings it forward, and the left one crosses to the rifle.
    private static readonly Vector3 RifleArmTurn = new Vector3(-43f, 0f, 28.6f);
    private static readonly Vector3 FlashlightArmTurn = new Vector3(-65.9f, 0f, 0f);

    // ---- the burning end of the cigarette, from the shoulder of the arm that holds it
    private static readonly Vector3 EmberPlace = new Vector3(0f, -0.52f, 0.05f);
    private const float EmberSize = 0.032f;

    // ---- a leg and its boot
    private const float HipWidth = 0.1f;
    private const float LegLength = 0.8f;
    private const float LegTop = 0.085f;
    private const float LegBottom = 0.068f;
    private static readonly Vector3 BootPlace = new Vector3(0f, -0.8f, 0.04f);
    private static readonly Vector3 BootSize = new Vector3(0.11f, 0.08f, 0.24f);

    // ---- the rifle in front of his chest. It lies across the chest, and one end is higher. The turns are in degrees.
    private static readonly Vector3 RiflePlace = new Vector3(0.02f, 0.24f, 0.24f);
    private static readonly Vector3 RifleSize = new Vector3(0.05f, 0.09f, 0.72f);
    private const float RifleAcross = -43f;
    private const float RifleLeans = -20f;

    // Where the red and the green are in the number of a color, in bits.
    private const int RedShift = 16;
    private const int GreenShift = 8;

    /// <summary>Builds his body, with the part that makes it walk (GuardBody).</summary>
    public static GuardBodyParts Build(GameObject guard)
    {
        var parts = new GuardBodyParts { Body = SetupTools.Child(guard.transform, "Body").transform };
        Transform upper = SetupTools.Child(parts.Body, "Upper Body").transform;
        upper.localPosition = Vector3.up * HipHeight;
        BuildChest(upper);
        parts.Rifle = PropBuilder.Shape(upper, "Rifle", PrimitiveType.Cube, RiflePlace, RifleSize, Cloth("GuardRifle", RifleColor));
        // First across, and then it leans: a turn around two axes at once comes out in the other order.
        parts.Rifle.transform.localRotation = Quaternion.Euler(RifleLeans, 0f, 0f) * Quaternion.Euler(0f, RifleAcross, 0f);
        BuildHead(upper, parts);

        parts.RifleArm = Arm(upper, "Rifle Arm", -ShoulderWidth, RifleElbow, RifleArmTurn);
        parts.FlashlightArm = Arm(upper, "Flashlight Arm", ShoulderWidth, FlashlightElbow, FlashlightArmTurn);
        // It hangs from the way the arm is held, so it goes up to his mouth with the hand.
        parts.Ember = PropBuilder.Shape(parts.RifleArm, "Ember", PrimitiveType.Sphere,
            Quaternion.Euler(RifleArmTurn) * EmberPlace, Vector3.one * EmberSize, GameAssets.Glowing("GuardEmber", EmberColor));
        parts.Ember.SetActive(false);
        parts.LeftLeg = Leg(parts.Body, "Left Leg", -HipWidth);
        parts.RightLeg = Leg(parts.Body, "Right Leg", HipWidth);

        GuardBody walk = guard.AddComponent<GuardBody>();
        SetupTools.SetField(walk, "leftLeg", parts.LeftLeg);
        SetupTools.SetField(walk, "rightLeg", parts.RightLeg);
        SetupTools.SetField(walk, "freeArm", parts.RifleArm);
        SetupTools.SetField(walk, "body", parts.Body);
        return parts;
    }

    /// <summary>The material of something a guard wears or holds: a plain color that the lamps light as they light him in the simulation.</summary>
    public static Material Cloth(string name, Color color)
    {
        Material material = GameAssets.Plain(name, color);
        material.SetFloat(LampPartProperty, LampPart);
        material.SetFloat(AmbientPartProperty, AmbientPart);
        return material;
    }

    /// <summary>
    /// A color from its web number, like 0x1d6b3a. In the simulation these numbers are amounts of light,
    /// so they are turned into the colors of the screen (gamma).
    /// </summary>
    public static Color Hex(int rgb)
    {
        Color light = new Color32((byte)(rgb >> RedShift), (byte)(rgb >> GreenShift), (byte)rgb, byte.MaxValue);
        return light.gamma;
    }

    /// <summary>A round part that is wider at its top.</summary>
    public static GameObject Round(Transform parent, string name, Mesh mesh, Vector3 place, Material material)
    {
        GameObject part = PropBuilder.Shape(parent, name, PrimitiveType.Cylinder, place, Vector3.one, material);
        part.GetComponent<MeshFilter>().sharedMesh = mesh;
        return part;
    }

    private static void BuildChest(Transform upper)
    {
        Round(upper, "Torso", TaperBuilder.Build("GuardTorso", TorsoTop, TorsoBottom, TorsoLength), TorsoPlace, Cloth("GuardFatigues", FatiguesColor))
            .transform.localScale = TorsoFlat;
        PropBuilder.Shape(upper, "Vest", PrimitiveType.Cube, VestPlace, VestSize, Cloth("GuardVest", VestColor));
        for (int i = -PouchesToEachSide; i <= PouchesToEachSide; i++)
        {
            PropBuilder.Shape(upper, "Pouch", PrimitiveType.Cube, PouchPlace + Vector3.right * (i * PouchSpacing), PouchSize, Cloth("GuardPouch", PouchColor));
        }
    }

    private static void BuildHead(Transform upper, GuardBodyParts parts)
    {
        parts.Neck = SetupTools.Child(upper, "Neck").transform;
        parts.Neck.localPosition = Vector3.up * HeadHeight;
        parts.Head = SetupTools.Child(parts.Neck, "Head").transform;
        PropBuilder.Shape(parts.Head, "Mask", PrimitiveType.Sphere, Vector3.zero, Vector3.one * MaskSize, Cloth("GuardMask", MaskColor));
        PropBuilder.Shape(parts.Head, "Headband", PrimitiveType.Cylinder, HeadbandPlace, HeadbandScale, Cloth("GuardHeadband", HeadbandColor));
        PropBuilder.Shape(parts.Head, "Eyes", PrimitiveType.Cube, EyesPlace, EyesSize, Cloth("GuardSkin", SkinColor));
    }

    /// <summary>
    /// A bent arm. The shoulder's pivot moves in the poses, and the way he holds the arm is on an object inside it, so the two don't mix.
    /// </summary>
    private static Transform Arm(Transform upper, string name, float side, float elbowBend, Vector3 turn)
    {
        Material sleeve = Cloth("GuardFatigues", FatiguesColor);
        Transform shoulder = SetupTools.Child(upper, name).transform;
        shoulder.localPosition = new Vector3(side, ShoulderHeight, 0f);
        Transform held = SetupTools.Child(shoulder, "Held").transform;
        // The bend pulls the elbow back by this much, so the fist stays on the line of the whole arm.
        float bend = elbowBend * Mathf.Deg2Rad;
        float elbowBack = Mathf.Atan2(ElbowToFist * Mathf.Sin(bend), UpperArm + ElbowToFist * Mathf.Cos(bend)) * Mathf.Rad2Deg;
        held.localRotation = Quaternion.Euler(turn) * Quaternion.Euler(elbowBack, 0f, 0f);
        PropBuilder.Shape(held, "Shoulder", PrimitiveType.Sphere, Vector3.zero, Vector3.one * ShoulderSize, sleeve);
        Round(held, "Upper Arm", TaperBuilder.Build("GuardUpperArm", UpperArmTop, UpperArmBottom, UpperArm), Vector3.down * (UpperArm * Proportions.Half), sleeve);

        Transform elbow = SetupTools.Child(held, "Elbow").transform;
        elbow.localPosition = Vector3.down * UpperArm;
        elbow.localRotation = Quaternion.Euler(-elbowBend, 0f, 0f);
        PropBuilder.Shape(elbow, "Joint", PrimitiveType.Sphere, Vector3.zero, Vector3.one * ElbowSize, sleeve);
        Round(elbow, "Forearm", TaperBuilder.Build("GuardForearm", SleeveTop, SleeveBottom, Sleeve), Vector3.down * (Sleeve * Proportions.Half), sleeve);
        PropBuilder.Shape(elbow, "Cuff", PrimitiveType.Cylinder, Vector3.down * CuffPlace, CuffScale, Cloth("GuardCuff", CuffColor));
        PropBuilder.Shape(elbow, "Fist", PrimitiveType.Sphere, Vector3.down * ElbowToFist, FistSize, Cloth("GuardSkin", SkinColor));
        return shoulder;
    }

    private static Transform Leg(Transform body, string name, float side)
    {
        Transform hip = SetupTools.Child(body, name).transform;
        hip.localPosition = new Vector3(side, HipHeight, 0f);
        Mesh leg = TaperBuilder.Build("GuardLeg", LegTop, LegBottom, LegLength);
        Round(hip, "Trousers", leg, Vector3.down * (LegLength * Proportions.Half), Cloth("GuardTrousers", TrousersColor));
        PropBuilder.Shape(hip, "Boot", PrimitiveType.Cube, BootPlace, BootSize, Cloth("GuardBoots", BootsColor));
        return hip;
    }
}
