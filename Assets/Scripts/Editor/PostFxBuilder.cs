using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The look of the picture after it is drawn, like the settings of a film camera:
/// bright things glow (bloom), the corners are darker (vignette), there is a little grain, and the colors are set.
/// There are two looks (see PictureLook), and each is one Volume Profile asset that can be tuned in the Inspector.
/// </summary>
public static class PostFxBuilder
{
    public static Volume Build(Camera camera, PictureLook look)
    {
        AssetDatabase.DeleteAsset(look.Path);
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, look.Path);

        Bloom bloom = Add<Bloom>(profile);
        bloom.threshold.Override(look.BloomThreshold);
        bloom.intensity.Override(look.BloomIntensity);
        bloom.scatter.Override(look.BloomScatter);

        Vignette vignette = Add<Vignette>(profile);
        vignette.intensity.Override(look.VignetteIntensity);
        vignette.smoothness.Override(look.VignetteSmoothness);

        FilmGrain grain = Add<FilmGrain>(profile);
        grain.type.Override(FilmGrainLookup.Thin1);
        grain.intensity.Override(look.GrainIntensity);

        ColorAdjustments colors = Add<ColorAdjustments>(profile);
        colors.postExposure.Override(look.Exposure);
        colors.contrast.Override(look.Contrast);
        colors.saturation.Override(look.Saturation);
        colors.colorFilter.Override(look.Filter);

        // Squeezes very bright light into what a screen can show, without burning it to flat white.
        Add<Tonemapping>(profile).mode.Override(look.Squeeze);
        EditorUtility.SetDirty(profile);

        Volume volume = new GameObject("Picture Look").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        // The camera ignores the volume until post-processing is turned on for it.
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        return volume;
    }

    /// <summary>Adds one effect to the profile and saves it inside the profile's asset file.</summary>
    private static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T effect = profile.Add<T>(true);
        AssetDatabase.AddObjectToAsset(effect, profile);
        return effect;
    }
}
