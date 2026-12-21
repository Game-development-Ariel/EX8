using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Builds the flashlight of a guard who thinks, as it is in the map simulation: the torch, a light that gets weaker slowly
/// with the distance, and a long beam that is seen in the air. Sizes are in meters.
/// </summary>
public static class GuardFlashlightBuilder
{
    private const string BeamMeshPath = "Assets/Meshes/GuardBeam.asset";
    public const string BeamName = "Beam";
    public const string LensName = "Lens";

    // In front of his right fist.
    private static readonly Vector3 Place = new Vector3(0.2f, 1.2f, 0.52f);

    // ---- the light. Its numbers mean what they mean in the simulation, because the material of the tunnel treats it the same way.
    private static readonly Color LightColor = GuardBodyBuilder.Hex(0xffeccc);
    private const float Strength = 3.4f;
    private const float Range = 13f;
    private const float Angle = 56f;
    // The part of the cone, from its middle outward, that is fully bright. The rest fades to the edge.
    private const float BrightPart = 0.55f;
    // In the simulation the light itself is over the torch and is turned far down, so it makes a bright place on the floor in front of him,
    // and the player sees where the guard will step. The beam in the air comes out of the torch.
    private const float LightOverTorch = 1f;
    private const float TiltDown = 49.2f;
    private const float NearestShadow = 0.1f;
    // The simulation draws the shadow of the flashlight in 512 x 512 points, URP's middle size, and softens its edge a little.
    // A finer, softer shadow costs more than everything the guards think, every frame.
    private static readonly int ShadowSize = UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium;
    private const SoftShadowQuality ShadowEdge = SoftShadowQuality.Low;
    private const string SavedShadowSize = "m_AdditionalLightsShadowResolutionTier";

    /// <summary>
    /// The groups of light it is in: everything, and one more. That one more tells the material (WornSurface) that this light
    /// belongs to the simulation, and gets weaker with the distance as it does there.
    /// </summary>
    private const uint SimulationLight = 0b11;

    // ---- the torch
    private static readonly Color TorchColor = GuardBodyBuilder.Hex(0x17181a);
    private const float TubeRadius = 0.02f;
    private const float TubeLength = 0.17f;
    private const float TubeBack = 0.09f;
    private const float RimRadius = 0.031f;
    private const float RimBackRadius = 0.022f;
    private const float RimLength = 0.05f;
    private const float RimBack = 0.02f;
    private const float LensSize = 0.07f;
    private static readonly Color LensColor = GuardBodyBuilder.Hex(0xfff2d8);
    // Lays a part that stands along Y down along the light.
    private const float AlongTheLight = 90f;

    // ---- the beam in the air: an open cone that fades along its way
    private const int BeamSides = 24;
    private const int BeamRings = 12;
    private const float BeamLength = 4.6f;
    private const float BeamStartRadius = 0.04f;
    private const float BeamEndRadius = 2.1f;
    // The simulation adds the beam to the finished picture (0.16, and a fade of 2.6). Here it is added to the light, before the picture is made,
    // so these are the numbers that look the same.
    private const float BeamStrength = 0.09f;
    private const float BeamFade = 3.6f;
    // The beam points a little down.
    private const float BeamTiltDown = 6.9f;
    private static readonly Color BeamColor = new Color(1f, 0.9f, 0.7f);

    /// <summary>Builds the flashlight on a guard's body. Returns the torch, which turns with his head. The light is inside it.</summary>
    public static Transform Build(Transform body)
    {
        Transform torch = SetupTools.Child(body, "Flashlight").transform;
        torch.localPosition = Place;
        BuildLight(torch);

        Material plastic = GuardBodyBuilder.Cloth("GuardTorch", TorchColor);
        Part(torch, "Tube", TaperBuilder.Build("GuardTorchTube", TubeRadius, TubeRadius, TubeLength), TubeBack, plastic);
        Part(torch, "Rim", TaperBuilder.Build("GuardTorchRim", RimRadius, RimBackRadius, RimLength), RimBack, plastic);
        PropBuilder.Shape(torch, LensName, PrimitiveType.Sphere, Vector3.zero, Vector3.one * LensSize, GameAssets.Glowing("GuardLens", LensColor));

        GameObject beam = SetupTools.Child(torch, BeamName);
        beam.transform.localRotation = Quaternion.Euler(BeamTiltDown, 0f, 0f);
        beam.AddComponent<MeshFilter>().sharedMesh = BeamMesh();
        beam.AddComponent<MeshRenderer>().sharedMaterial = GameAssets.Additive("GuardBeam", null, BeamColor);
        return torch;
    }

    private static void BuildLight(Transform torch)
    {
        Light light = SetupTools.Child(torch, "Light").AddComponent<Light>();
        light.transform.localPosition = Vector3.up * LightOverTorch;
        light.transform.localRotation = Quaternion.Euler(TiltDown, 0f, 0f);
        light.type = LightType.Spot;
        light.color = LightColor;
        light.intensity = Strength;
        light.range = Range;
        light.spotAngle = Angle;
        light.innerSpotAngle = Angle * BrightPart;
        light.shadows = LightShadows.Soft;
        light.shadowNearPlane = NearestShadow;
        UniversalAdditionalLightData more = light.GetUniversalAdditionalLightData();
        more.renderingLayers = SimulationLight;
        more.softShadowQuality = ShadowEdge;
        // URP reads the size of the shadow only from what is saved in the scene.
        var saved = new SerializedObject(more);
        saved.FindProperty(SavedShadowSize).intValue = ShadowSize;
        saved.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Part(Transform torch, string name, Mesh mesh, float back, Material material)
    {
        GuardBodyBuilder.Round(torch, name, mesh, Vector3.back * back, material).transform.localRotation = Quaternion.Euler(AlongTheLight, 0f, 0f);
    }

    /// <summary>The cone of the beam, in rings along its way. The corners of every ring carry how bright the light in the air is there.</summary>
    private static Mesh BeamMesh()
    {
        var corners = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();
        for (int ring = 0; ring <= BeamRings; ring++)
        {
            float part = (float)ring / BeamRings;
            float radius = Mathf.Lerp(BeamStartRadius, BeamEndRadius, part);
            var color = new Color(1f, 1f, 1f, BeamStrength * Mathf.Pow(1f - part, BeamFade));
            for (int side = 0; side <= BeamSides; side++)
            {
                float angle = Waves.FullTurn * side / BeamSides;
                corners.Add(new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, part * BeamLength));
                colors.Add(color);
                if (ring > 0 && side > 0)
                {
                    int here = corners.Count - 1;
                    int before = here - BeamSides - 1;
                    triangles.AddRange(new[] { before - 1, before, here, before - 1, here, here - 1 });
                }
            }
        }
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(BeamMeshPath);
        bool isNew = mesh == null;
        if (isNew)
        {
            mesh = new Mesh { name = Path.GetFileNameWithoutExtension(BeamMeshPath) };
        }
        mesh.Clear();
        mesh.SetVertices(corners);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        if (isNew)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BeamMeshPath));
            AssetDatabase.CreateAsset(mesh, BeamMeshPath);
        }
        EditorUtility.SetDirty(mesh);
        return mesh;
    }
}
