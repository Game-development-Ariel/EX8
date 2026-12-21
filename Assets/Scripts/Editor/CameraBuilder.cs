using UnityEngine;

/// <summary>
/// Builds a security camera on a wall tile: a box with a lens on a bracket, a cone of light, and a quiet hum.
/// The rule of the game is "light is being seen", so the camera sees with the same GuardVision as the guards,
/// and its eyes are its light: what the light touches is what it sees. CameraSweep turns it from side to side.
/// Sizes are in meters.
/// </summary>
public static class CameraBuilder
{
    // The camera hangs this far into the tunnel from the wall's face, and this high. Inside the arch of a corridor too.
    private const float OutFromWall = 0.25f;
    private const float MountHeight = 2f;
    private const float TiltDown = 25f;

    private static readonly Vector3 BodySize = new Vector3(0.16f, 0.14f, 0.3f);
    private static readonly Vector3 BracketSize = new Vector3(0.04f, 0.04f, 0.3f);
    private const float LensSize = 0.07f;
    private static readonly Color BodyColor = new Color(0.82f, 0.82f, 0.8f);
    private static readonly Color LensColor = new Color(3f, 0.4f, 0.3f); // A red eye, above 1 so it glows.

    private static readonly Color LightColor = new Color(0.85f, 0.9f, 1f);
    private const float LightIntensity = 8f;
    private const float BeamLength = 2f;
    public const string BeamName = "Beam";

    private const float HumVolume = 0.15f;
    private const float HumMaxDistance = 7f;

    /// <summary>
    /// Builds a camera on the wall tile, facing the open tile next to it. Returns its eyes, for the danger meter.
    /// The camera's number in the level (0, 1, 2...) sets where it starts in its sweep, so the cameras don't turn together.
    /// </summary>
    public static GuardVision Build(LevelLayout layout, Vector2Int wallTile, int cameraNumber, LevelSettings level, Transform heroHead)
    {
        Vector3 toOpen = LevelLayout.WorldDirection(layout.FirstOpenSide(wallTile));
        var camera = new GameObject("Security Camera");
        camera.transform.SetPositionAndRotation(
            layout.TileCenter(wallTile) + toOpen * (layout.tileSize * Proportions.Half + OutFromWall) + Vector3.up * MountHeight,
            Quaternion.LookRotation(toOpen) * Quaternion.Euler(0f, level.cameraTurn, 0f));

        PropBuilder.Shape(camera.transform, "Bracket", PrimitiveType.Cube, Vector3.back * (OutFromWall * Proportions.Half), BracketSize, PropBuilder.Metal);
        // The head tilts down to the floor. The sweep turns the whole camera around the up axis, and the tilt stays.
        Transform head = SetupTools.Child(camera.transform, "Head").transform;
        head.localRotation = Quaternion.Euler(TiltDown, 0f, 0f);
        PropBuilder.Shape(head, "Body", PrimitiveType.Cube, Vector3.zero, BodySize, GameAssets.Plain("CameraBody", BodyColor));
        PropBuilder.Shape(head, "Lens", PrimitiveType.Sphere, Vector3.forward * (BodySize.z * Proportions.Half), Vector3.one * LensSize,
            GameAssets.Glowing("CameraLens", LensColor));

        Light eye = SetupTools.Child(head, "Light").AddComponent<Light>();
        eye.transform.localPosition = Vector3.forward * (BodySize.z * Proportions.Half);
        eye.type = LightType.Spot;
        eye.color = LightColor;
        eye.range = level.cameraRange;
        eye.spotAngle = level.cameraConeAngle;
        eye.innerSpotAngle = level.cameraConeAngle * Proportions.Half;
        eye.intensity = LightIntensity;
        // So the light stops at the walls, as the camera's sight does. Hard shadows cost much less than soft ones in the browser,
        // and the edge of a camera's light can be sharp.
        eye.shadows = LightShadows.Hard;

        GameObject beam = SetupTools.Child(eye.transform, BeamName);
        string beamPath = "Assets/Meshes/CameraBeam" + level.sceneName + ".asset";
        beam.AddComponent<MeshFilter>().sharedMesh = GuardBuilder.BeamMesh(beamPath, level.cameraConeAngle, BeamLength);
        beam.AddComponent<MeshRenderer>().sharedMaterial = GameAssets.Additive("CameraBeam", null, LightColor);

        CameraSweep sweep = camera.AddComponent<CameraSweep>();
        var sweepFields = new UnityEditor.SerializedObject(sweep);
        sweepFields.FindProperty("sweepAngle").floatValue = level.cameraSweepAngle;
        sweepFields.FindProperty("sweepSeconds").floatValue = level.cameraSweepSeconds;
        sweepFields.FindProperty("startOffset").floatValue = CameraSweep.SpreadOffset(cameraNumber);
        sweepFields.ApplyModifiedPropertiesWithoutUndo();

        GuardVision vision = camera.AddComponent<GuardVision>();
        SetupTools.SetField(vision, "target", heroHead);
        SetupTools.SetField(vision, "flashlight", eye);
        SetupTools.SetField(vision, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(vision, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetText(vision, "reason", "a camera saw me");
        var visionFields = new UnityEditor.SerializedObject(vision);
        visionFields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        visionFields.ApplyModifiedPropertiesWithoutUndo();

        AudioSource hum = camera.AddComponent<AudioSource>();
        hum.clip = GameAssets.Sound("CameraHum");
        hum.loop = true;
        hum.volume = HumVolume;
        hum.spatialBlend = 1f;
        hum.rolloffMode = AudioRolloffMode.Linear;
        hum.maxDistance = HumMaxDistance;
        hum.playOnAwake = false;
        SetupTools.SetField(camera.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);
        return vision;
    }
}
