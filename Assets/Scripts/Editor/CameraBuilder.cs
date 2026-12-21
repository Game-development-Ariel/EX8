using UnityEngine;

/// <summary>
/// Builds a security camera on a wall tile, like the one of the map simulation: a small gray box under the ceiling with a red light on it,
/// and a red beam in the air that shows where it looks. CameraSweep turns it from side to side, and CameraEyes sees with it.
/// Sizes are in meters.
/// </summary>
public static class CameraBuilder
{
    // The camera hangs this far into the room from the wall's face, this far to the side of the middle of its tile, and this high.
    private const float OutFromWall = 0.3f;
    private const float BesideTheMiddle = 0.675f;
    private const float MountHeight = 2.65f;
    private const float TiltDown = 24f;

    private static readonly Vector3 BodySize = new Vector3(0.16f, 0.14f, 0.34f);
    private static readonly Color BodyColor = new Color(0.604f, 0.639f, 0.651f);
    private static readonly Vector3 RedLightPlace = new Vector3(0.05f, 0.09f, 0.17f);
    private const float RedLightSize = 0.06f;
    private static readonly Color RedLightColor = new Color(1f, 0.165f, 0.102f);

    // The beam: this long, and as wide at its end as a light of this angle, in degrees.
    private const float BeamLength = 5f;
    private const float BeamAngle = 33.4f;
    private const string BeamMeshPath = "Assets/Meshes/CameraBeam.asset";
    private static readonly Color BeamColor = new Color(1f, 0.353f, 0.267f);

    // How long the camera has to see him until it is sure, and how long until it forgets him, in seconds.
    private const float SecondsToBeSure = 0.625f;
    private const float SecondsToForget = 1f;

    /// <summary>
    /// Builds a camera on the wall tile, facing the open tile next to it. Returns its eyes, for the danger meter.
    /// The camera's number in the level (0, 1, 2...) sets where it starts in its sweep, so the cameras don't turn together.
    /// </summary>
    public static CameraEyes Build(LevelLayout layout, Vector2Int wallTile, int cameraNumber, LevelSettings level, Transform heroHead)
    {
        Vector3 toOpen = LevelLayout.WorldDirection(layout.FirstOpenSide(wallTile));
        Quaternion looksOut = Quaternion.LookRotation(toOpen);
        var camera = new GameObject("Security Camera");
        camera.transform.SetPositionAndRotation(
            layout.TileCenter(wallTile) + looksOut * new Vector3(-BesideTheMiddle, MountHeight, layout.tileSize * Proportions.Half + OutFromWall),
            looksOut * Quaternion.Euler(0f, level.cameraTurn, 0f));

        // The head tilts down to the floor. The sweep turns the whole camera around the up axis, and the tilt stays.
        Transform head = SetupTools.Child(camera.transform, "Head").transform;
        head.localRotation = Quaternion.Euler(TiltDown, 0f, 0f);
        PropBuilder.Shape(head, "Body", PrimitiveType.Cube, Vector3.zero, BodySize, GameAssets.Plain("CameraBody", BodyColor));
        PropBuilder.Shape(head, "Red Light", PrimitiveType.Sphere, RedLightPlace, Vector3.one * RedLightSize, GameAssets.Glowing("CameraLens", RedLightColor));

        GameObject beam = SetupTools.Child(head, "Beam");
        beam.AddComponent<MeshFilter>().sharedMesh = GuardBuilder.BeamMesh(BeamMeshPath, BeamAngle, BeamLength, 1f, 1f);
        MeshRenderer beamLook = beam.AddComponent<MeshRenderer>();
        beamLook.sharedMaterial = GameAssets.Additive("CameraBeam", null, BeamColor);

        CameraSweep sweep = camera.AddComponent<CameraSweep>();
        SetupTools.SetNumber(sweep, "sweepAngle", level.cameraSweepAngle);
        SetupTools.SetNumber(sweep, "sweepSeconds", level.cameraSweepSeconds);
        SetupTools.SetNumber(sweep, "startOffset", CameraSweep.SpreadOffset(cameraNumber));

        CameraEyes eyes = camera.AddComponent<CameraEyes>();
        SetupTools.SetField(eyes, "target", heroHead);
        SetupTools.SetField(eyes, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(eyes, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetNumber(eyes, "walls", LayerMask.GetMask(GameAssets.WallsLayer));
        SetupTools.SetNumber(eyes, "secondsToNoticeNear", SecondsToBeSure);
        SetupTools.SetNumber(eyes, "secondsToNoticeFar", SecondsToBeSure);
        SetupTools.SetNumber(eyes, "secondsToForget", SecondsToForget);
        SetupTools.SetNumber(eyes, "sightMeters", level.cameraRange);
        SetupTools.SetNumber(eyes, "halfOfView", level.cameraConeAngle * Proportions.Half);
        SetupTools.SetField(eyes, "heroLamp", heroHead.GetComponentInParent<Lamp>());
        SetupTools.SetField(eyes, "beam", beamLook);
        return eyes;
    }
}
