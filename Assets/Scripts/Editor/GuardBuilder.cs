using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the guard: his body and clothes (GuardBodyBuilder), a flashlight whose beam is seen in the air, his eyes and his steps.
/// A guard on a fixed route has the flashlight that is built here, and a guard who thinks has the one of GuardFlashlightBuilder.
/// Sizes are in meters.
/// </summary>
public static class GuardBuilder
{
    private const string BeamMeshPath = "Assets/Meshes/FlashlightBeam.asset";

    // The flashlight is in his right fist, in front of him, and points a little down. It doesn't rise and fall with his steps.
    private static readonly Vector3 FlashlightPlace = new Vector3(0.25f, 1.2f, 0.5f);
    private static readonly Color FlashlightBodyColor = new Color(0.09f, 0.094f, 0.1f);
    private static readonly Vector3 FlashlightBodyScale = new Vector3(0.045f, 0.09f, 0.045f);
    private const float FlashlightTiltDown = 7f;
    // A cylinder stands up. This turn, in degrees, lays it down along the light.
    private const float AlongTheLight = 90f;
    private static readonly Color FlashlightColor = new Color(1f, 0.93f, 0.78f);
    private const float FlashlightRange = 10f;
    private const float FlashlightAngle = 56f;
    // The part of the flashlight's cone, from its middle outward, that is fully bright. The rest fades to the edge.
    private const float BrightPartOfFlashlight = 0.6f;
    private const float FlashlightIntensity = 16f;

    // The beam in the air: a see-through cone that is brightest at the flashlight and fades to nothing at its end.
    private const int BeamSides = 28;
    // The beam in the air is much shorter than the light's reach. A long cone would poke through a wall and be seen in the next room,
    // because nothing cuts it where the wall stops the real light.
    private const float BeamLength = 2.4f;
    private const float BeamAlphaAtStart = 0.1f;
    private static readonly Color LensColor = new Color(4f, 3.6f, 2.8f); // Above 1, so it glares.
    private const float LensSize = 0.07f;

    // His boots are heard at full strength up to the first distance, and not at all from the second, in meters.
    private const float StepsFullDistance = 2.5f;
    private const float StepsMaxDistance = 22f;
    private const float StepsVolume = 1f;

    private const float BodyHeight = 1.8f;
    private const float BodyRadius = 0.28f;

    /// <summary>Builds one guard, who walks the given route over the layout. The name tells the guards of a level apart.</summary>
    public static GuardVision Build(LevelLayout layout, GuardRoute route, string name, Transform heroHead)
    {
        Transform routeParent = new GameObject(name + " Route").transform;
        var points = new Object[route.stops.Count];
        var seconds = new float[route.stops.Count];
        for (int i = 0; i < route.stops.Count; i++)
        {
            Transform point = SetupTools.Child(routeParent, "Point " + (i + 1)).transform;
            point.position = layout.TileCenter(route.stops[i].tile);
            points[i] = point;
            seconds[i] = route.stops[i].seconds;
        }

        // He starts at the first point of his route and walks to the second.
        GameObject guard = BuildGuard(name, layout.TileCenter(route.stops[0].tile), out _);
        GuardVision vision = guard.AddComponent<GuardVision>();
        ConnectEyes(vision, heroHead, BuildFlashlight(guard.transform));
        GuardWalk walk = guard.AddComponent<GuardWalk>();
        SetupTools.SetArray(walk, "route", points);
        SetupTools.SetField(walk, "startWalking", GameAssets.OpeningFinished);
        var walkFields = new SerializedObject(walk);
        walkFields.FindProperty("speed").floatValue = route.speed;
        SerializedProperty stand = walkFields.FindProperty("secondsAtPoints");
        stand.arraySize = seconds.Length;
        for (int i = 0; i < seconds.Length; i++)
        {
            stand.GetArrayElementAtIndex(i).floatValue = seconds[i];
        }
        walkFields.ApplyModifiedPropertiesWithoutUndo();
        return vision;
    }

    /// <summary>
    /// Builds one guard who thinks for himself: a character of the level's plan. The team, which connects him to the other guards
    /// and to the hero, is given later by GuardTeamBuilder.
    /// </summary>
    public static GuardVision BuildThinking(LevelLayout layout, GuardPlan plan, int characterNumber, Transform heroHead)
    {
        GuardCharacter character = plan.characters[characterNumber];
        GameObject guard = BuildGuard(character.name, layout.TileCenter(character.startTile), out GuardBodyParts parts);
        Transform torch = GuardFlashlightBuilder.Build(parts.Body);
        Light flashlight = torch.GetComponentInChildren<Light>();
        SetupTools.SetArray(guard.AddComponent<GuardMotor>(), "turnsWithHead", new Object[] { parts.Neck, torch });
        ThinkingEyes eyes = guard.AddComponent<ThinkingEyes>();
        ConnectEyes(eyes, heroHead, flashlight);
        SetupTools.SetFlag(eyes, "catchesByItself", false);
        SetupTools.SetNumber(eyes, "secondsToNoticeNear", plan.secondsToBeSureNear);
        SetupTools.SetNumber(eyes, "secondsToNoticeFar", plan.secondsToBeSureFar);
        SetupTools.SetNumber(eyes, "secondsToForget", plan.secondsToForget);

        GuardBrain brain = guard.AddComponent<GuardBrain>();
        SetupTools.SetField(brain, "plan", plan);
        SetupTools.SetNumber(brain, "characterNumber", characterNumber);
        SetupTools.SetField(brain, "startWalking", GameAssets.OpeningFinished);
        SetupTools.SetField(brain, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(brain, "heroRecovered", GameAssets.HeroRecovered);
        ConnectPoses(guard.AddComponent<GuardPoses>(), brain, parts, torch);
        return eyes;
    }

    private static void ConnectPoses(GuardPoses poses, GuardBrain brain, GuardBodyParts parts, Transform torch)
    {
        SetupTools.SetField(poses, "brain", brain);
        SetupTools.SetField(poses, "body", parts.Body);
        SetupTools.SetField(poses, "head", parts.Head);
        SetupTools.SetField(poses, "leftLeg", parts.LeftLeg);
        SetupTools.SetField(poses, "rightLeg", parts.RightLeg);
        SetupTools.SetField(poses, "freeArm", parts.RifleArm);
        SetupTools.SetField(poses, "flashlightArm", parts.FlashlightArm);
        SetupTools.SetField(poses, "flashlight", torch.GetComponentInChildren<Light>());
        SetupTools.SetField(poses, "ember", parts.Ember);
        SetupTools.SetArray(poses, "hiddenWhenSeated", new Object[]
        {
            parts.Rifle, torch.Find(GuardFlashlightBuilder.BeamName).gameObject, torch.Find(GuardFlashlightBuilder.LensName).gameObject,
        });
    }

    /// <summary>What every guard has: a body, and the sound of his boots.</summary>
    private static GameObject BuildGuard(string name, Vector3 place, out GuardBodyParts parts)
    {
        var guard = new GameObject(name);
        guard.transform.position = place;
        CapsuleCollider body = guard.AddComponent<CapsuleCollider>();
        body.height = BodyHeight;
        body.radius = BodyRadius;
        body.center = Vector3.up * (BodyHeight * Proportions.Half);

        parts = GuardBodyBuilder.Build(guard);

        // A 3D sound: it gets weaker with distance and comes from the guard's direction.
        AudioSource stepsSource = guard.AddComponent<AudioSource>();
        stepsSource.playOnAwake = false;
        stepsSource.spatialBlend = 1f;
        stepsSource.rolloffMode = AudioRolloffMode.Linear;
        stepsSource.minDistance = StepsFullDistance;
        stepsSource.maxDistance = StepsMaxDistance;
        // Boots on concrete: heavier than the hero's own soft steps, so the player knows whose steps he hears.
        WalkingSteps steps = guard.AddComponent<WalkingSteps>();
        SetupTools.SetArray(steps, "steps", new Object[]
        {
            GameAssets.Sound("GuardStep1"), GameAssets.Sound("GuardStep2"), GameAssets.Sound("GuardStep3"), GameAssets.Sound("GuardStep4"),
        });
        SetupTools.SetNumber(steps, "volume", StepsVolume);
        return guard;
    }

    /// <summary>What every pair of eyes needs: whom to look for, the light, the walls that hide him, and when to look.</summary>
    private static void ConnectEyes(GuardVision eyes, Transform heroHead, Light flashlight)
    {
        SetupTools.SetField(eyes, "target", heroHead);
        SetupTools.SetField(eyes, "flashlight", flashlight);
        SetupTools.SetField(eyes, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(eyes, "heroAwake", GameAssets.HeroAwake);
        var fields = new SerializedObject(eyes);
        fields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Light BuildFlashlight(Transform guard)
    {
        Light flashlight = SetupTools.Child(guard, "Flashlight").AddComponent<Light>();
        flashlight.transform.localPosition = FlashlightPlace;
        flashlight.transform.localRotation = Quaternion.Euler(FlashlightTiltDown, 0f, 0f);
        flashlight.type = LightType.Spot;
        flashlight.color = FlashlightColor;
        flashlight.range = FlashlightRange;
        flashlight.spotAngle = FlashlightAngle;
        flashlight.innerSpotAngle = FlashlightAngle * BrightPartOfFlashlight;
        flashlight.intensity = FlashlightIntensity;
        flashlight.shadows = LightShadows.Soft;

        // The tube is behind the light, and lies along it.
        PropBuilder.Shape(flashlight.transform, "Tube", PrimitiveType.Cylinder, Vector3.back * FlashlightBodyScale.y, FlashlightBodyScale, GameAssets.Plain("Flashlight", FlashlightBodyColor))
            .transform.localRotation = Quaternion.Euler(AlongTheLight, 0f, 0f);

        GameObject beam = SetupTools.Child(flashlight.transform, "Beam");
        beam.AddComponent<MeshFilter>().sharedMesh = BeamMesh(BeamMeshPath, FlashlightAngle, BeamLength, BeamAlphaAtStart, 0f);
        beam.AddComponent<MeshRenderer>().sharedMaterial = GameAssets.Additive("Beam", null, FlashlightColor);

        PropBuilder.Shape(flashlight.transform, "Lens", PrimitiveType.Sphere, Vector3.zero, Vector3.one * LensSize, GameAssets.Glowing("Lens", LensColor));
        return flashlight;
    }

    /// <summary>
    /// A cone along +Z, as wide as a spot light of this angle and this long, saved as an asset at the path.
    /// The color of every corner carries the brightness: atTip and atEnd are how much is seen, from 0 to 1, at the tip and at the wide end.
    /// The guards' flashlights and the security cameras both use it. tipRadius cuts the tip: the light of a wide lamp starts this wide, in meters.
    /// If the asset is already there, its shape is replaced in place, so every guard already built with it keeps it.
    /// </summary>
    public static Mesh BeamMesh(string path, float angle, float length, float atTip, float atEnd, float tipRadius = 0f)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool isNew = mesh == null;
        if (isNew)
        {
            mesh = new Mesh { name = System.IO.Path.GetFileNameWithoutExtension(path) };
        }
        else
        {
            mesh.Clear();
        }
        // Half the cone's angle and its length give the radius of its wide end.
        float radius = Mathf.Tan(angle * Proportions.Half * Mathf.Deg2Rad) * length;
        var vertices = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();
        var bright = new Color(1f, 1f, 1f, atTip);
        var dim = new Color(1f, 1f, 1f, atEnd);

        for (int i = 0; i < BeamSides; i++)
        {
            float angleA = Waves.FullTurn * i / BeamSides;
            float angleB = Waves.FullTurn * (i + 1) / BeamSides;
            int first = vertices.Count;
            var sideA = new Vector3(Mathf.Cos(angleA), Mathf.Sin(angleA), 0f);
            var sideB = new Vector3(Mathf.Cos(angleB), Mathf.Sin(angleB), 0f);
            Vector3 end = Vector3.forward * length;
            vertices.AddRange(new[] { sideA * tipRadius, end + sideA * radius, end + sideB * radius });
            colors.AddRange(new[] { bright, dim, dim });
            if (tipRadius > 0f)
            {
                vertices.AddRange(new[] { sideA * tipRadius, end + sideB * radius, sideB * tipRadius });
                colors.AddRange(new[] { bright, dim, bright });
            }
            for (int corner = first; corner < vertices.Count; corner++)
            {
                triangles.Add(corner);
            }
        }
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        if (isNew)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            AssetDatabase.CreateAsset(mesh, path);
        }
        else
        {
            EditorUtility.SetDirty(mesh);
        }
        return mesh;
    }
}
