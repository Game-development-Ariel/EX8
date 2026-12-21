using UnityEngine;

/// <summary>
/// The body of a guard and what he wears: dark green fatigues, a black mask with a slit for the eyes, the green headband,
/// a vest with pouches, gloves and boots, and a rifle across his chest. His left hand holds the rifle, and his right one the flashlight.
/// The legs and the arms hang from pivots (the hip and the shoulder), so GuardBody can swing them. Sizes are in meters.
/// </summary>
public static class GuardBodyBuilder
{
    // The parts that GuardBuilder looks for are found by these names.
    public const string UpperBodyName = "Upper Body";
    public const string HeadName = "Head";

    // ---- what he wears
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

    // ---- the upper body. Heights are above the hip.
    private const float HipHeight = 0.84f;
    private const float ShoulderHeight = 0.54f;
    private const float ShoulderWidth = 0.25f;
    private static readonly Vector3 TorsoPlace = new Vector3(0f, 0.28f, 0f);
    // A cylinder primitive is 2 units long, so its Y scale is half its length.
    private static readonly Vector3 TorsoScale = new Vector3(0.38f, 0.31f, 0.27f);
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
    private static readonly Vector3 HeadbandScale = new Vector3(0.262f, 0.0275f, 0.262f);
    private static readonly Vector3 EyesPlace = new Vector3(0f, 0f, 0.118f);
    private static readonly Vector3 EyesSize = new Vector3(0.15f, 0.035f, 0.02f);

    // ---- an arm: from the shoulder to the elbow, and from it to the fist
    private const float UpperArm = 0.26f;
    private const float Forearm = 0.25f;
    private const float UpperArmWidth = 0.115f;
    private const float ForearmWidth = 0.09f;
    private const float ShoulderSize = 0.132f;
    private const float ElbowSize = 0.1f;
    private static readonly Vector3 CuffScale = new Vector3(0.1f, 0.015f, 0.1f);
    private const float CuffPlace = 0.22f;
    private static readonly Vector3 FistSize = new Vector3(0.085f, 0.1f, 0.085f);
    // How far each elbow is bent, in degrees.
    private const float RifleElbow = 74f;
    private const float FlashlightElbow = 85f;
    // How each arm is held. A negative turn around the shoulder brings it forward, and the left one crosses to the rifle.
    private static readonly Vector3 RifleArmTurn = new Vector3(-43f, 0f, 28f);
    private static readonly Vector3 FlashlightArmTurn = new Vector3(-66f, 0f, 0f);

    // ---- a leg and its boot
    private const float HipWidth = 0.1f;
    private static readonly Vector3 LegScale = new Vector3(0.155f, 0.4f, 0.155f);
    private static readonly Vector3 BootPlace = new Vector3(0f, -0.8f, 0.04f);
    private static readonly Vector3 BootSize = new Vector3(0.11f, 0.08f, 0.24f);

    // ---- the rifle in front of his chest
    private static readonly Vector3 RiflePlace = new Vector3(0.02f, 0.24f, 0.24f);
    private static readonly Vector3 RifleSize = new Vector3(0.05f, 0.09f, 0.72f);
    private static readonly Vector3 RifleTurn = new Vector3(-20f, -43f, 0f);
    // The hand on the rifle hardly moves when he walks, in degrees.
    private const float ArmSwing = 4f;

    public static GuardBody Build(GameObject guard)
    {
        Transform upper = SetupTools.Child(guard.transform, UpperBodyName).transform;
        upper.localPosition = Vector3.up * HipHeight;
        Material fatigues = GameAssets.Plain("GuardFatigues", FatiguesColor);
        PropBuilder.Shape(upper, "Torso", PrimitiveType.Cylinder, TorsoPlace, TorsoScale, fatigues);
        PropBuilder.Shape(upper, "Vest", PrimitiveType.Cube, VestPlace, VestSize, GameAssets.Plain("GuardVest", VestColor));
        for (int i = -PouchesToEachSide; i <= PouchesToEachSide; i++)
        {
            PropBuilder.Shape(upper, "Pouch", PrimitiveType.Cube, PouchPlace + Vector3.right * (i * PouchSpacing), PouchSize, GameAssets.Plain("GuardPouch", PouchColor));
        }
        PropBuilder.Shape(upper, "Rifle", PrimitiveType.Cube, RiflePlace, RifleSize, GameAssets.Plain("GuardRifle", RifleColor))
            .transform.localRotation = Quaternion.Euler(RifleTurn);
        BuildHead(upper);

        Transform rifleArm = Arm(upper, "Free Arm", -ShoulderWidth, RifleElbow, RifleArmTurn, fatigues);
        Arm(upper, "Flashlight Arm", ShoulderWidth, FlashlightElbow, FlashlightArmTurn, fatigues);

        GuardBody body = guard.AddComponent<GuardBody>();
        SetupTools.SetField(body, "leftLeg", Leg(guard.transform, "Left Leg", -HipWidth));
        SetupTools.SetField(body, "rightLeg", Leg(guard.transform, "Right Leg", HipWidth));
        SetupTools.SetField(body, "freeArm", rifleArm);
        SetupTools.SetNumber(body, "armSwing", ArmSwing);
        SetupTools.SetField(body, "upperBody", upper);
        return body;
    }

    private static void BuildHead(Transform upper)
    {
        Transform head = SetupTools.Child(upper, HeadName).transform;
        head.localPosition = Vector3.up * HeadHeight;
        PropBuilder.Shape(head, "Mask", PrimitiveType.Sphere, Vector3.zero, Vector3.one * MaskSize, GameAssets.Plain("GuardMask", MaskColor));
        PropBuilder.Shape(head, "Headband", PrimitiveType.Cylinder, HeadbandPlace, HeadbandScale, GameAssets.Plain("GuardHeadband", HeadbandColor));
        PropBuilder.Shape(head, "Eyes", PrimitiveType.Cube, EyesPlace, EyesSize, GameAssets.Plain("GuardSkin", SkinColor));
    }

    /// <summary>
    /// A bent arm. The shoulder's pivot swings when he walks, and the way he holds the arm is on an object inside it, so the two don't mix.
    /// </summary>
    private static Transform Arm(Transform upper, string name, float side, float elbowBend, Vector3 turn, Material sleeve)
    {
        Transform shoulder = SetupTools.Child(upper, name).transform;
        shoulder.localPosition = new Vector3(side, ShoulderHeight, 0f);
        Transform held = SetupTools.Child(shoulder, "Held").transform;
        // The bend pulls the elbow back by this much, so the fist stays on the line of the whole arm.
        float bend = elbowBend * Mathf.Deg2Rad;
        float elbowBack = Mathf.Atan2(Forearm * Mathf.Sin(bend), UpperArm + Forearm * Mathf.Cos(bend)) * Mathf.Rad2Deg;
        held.localRotation = Quaternion.Euler(turn) * Quaternion.Euler(elbowBack, 0f, 0f);
        PropBuilder.Shape(held, "Shoulder", PrimitiveType.Sphere, Vector3.zero, Vector3.one * ShoulderSize, sleeve);
        Part(held, "Upper Arm", UpperArm, UpperArmWidth, sleeve);

        Transform elbow = SetupTools.Child(held, "Elbow").transform;
        elbow.localPosition = Vector3.down * UpperArm;
        elbow.localRotation = Quaternion.Euler(-elbowBend, 0f, 0f);
        PropBuilder.Shape(elbow, "Joint", PrimitiveType.Sphere, Vector3.zero, Vector3.one * ElbowSize, sleeve);
        Part(elbow, "Forearm", Forearm, ForearmWidth, sleeve);
        PropBuilder.Shape(elbow, "Cuff", PrimitiveType.Cylinder, Vector3.down * CuffPlace, CuffScale, GameAssets.Plain("GuardCuff", CuffColor));
        PropBuilder.Shape(elbow, "Fist", PrimitiveType.Sphere, Vector3.down * Forearm, FistSize, GameAssets.Plain("GuardSkin", SkinColor));
        return shoulder;
    }

    private static void Part(Transform parent, string name, float length, float width, Material material)
    {
        float half = length * Proportions.Half;
        PropBuilder.Shape(parent, name, PrimitiveType.Cylinder, Vector3.down * half, new Vector3(width, half, width), material);
    }

    private static Transform Leg(Transform guard, string name, float side)
    {
        Transform hip = SetupTools.Child(guard, name).transform;
        hip.localPosition = new Vector3(side, HipHeight, 0f);
        PropBuilder.Shape(hip, "Trousers", PrimitiveType.Capsule, Vector3.down * LegScale.y, LegScale, GameAssets.Plain("GuardTrousers", TrousersColor));
        PropBuilder.Shape(hip, "Boot", PrimitiveType.Cube, BootPlace, BootSize, GameAssets.Plain("GuardBoots", BootsColor));
        return hip;
    }

    /// <summary>
    /// A color from its web number, like 0x1d6b3a. The numbers come from the map simulation, where they are amounts of light,
    /// so they are turned into the colors of the screen (gamma).
    /// </summary>
    private static Color Hex(int rgb)
    {
        Color light = new Color32((byte)(rgb >> RedShift), (byte)(rgb >> GreenShift), (byte)rgb, byte.MaxValue);
        Color cloth = light.gamma * Shade;
        cloth.a = 1f;
        return cloth;
    }

    // The lamps of the game are stronger than the simulation's, so the clothes are darker, and he stays a dark figure.
    private const float Shade = 0.62f;
    // Where the red and the green are in the number of a color, in bits.
    private const int RedShift = 16;
    private const int GreenShift = 8;
}
