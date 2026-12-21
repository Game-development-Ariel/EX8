using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>The numbers of one look of the finished picture. PostFxBuilder makes a Volume Profile from them.</summary>
public class PictureLook
{
    // The simulation divides the light by 0.6 before it squeezes it, which is this many stops (the base-2 logarithm of 1 / 0.6).
    private const float SimulationExposure = 0.737f;

    // How a glow and the dark corners look when a look doesn't say something else.
    // Bloom: only what is brighter than 1, a full white, glows, and the glow spreads over this part of its way to the widest one.
    private const float UsualBloomThreshold = 1f;
    private const float UsualBloomScatter = 0.72f;
    // Vignette: how softly the corners get dark, from 0 (a hard edge) to 1.
    private const float UsualVignetteSmoothness = 0.45f;

    /// <summary>The look of the opening, the tutorial and the ending: a bit faded and warm, with grain and dark corners, like an old film.</summary>
    public static readonly PictureLook Film = new PictureLook
    {
        Path = "Assets/Settings/TunnelLook.asset",
        BloomIntensity = 1.1f,
        VignetteIntensity = 0.34f,
        GrainIntensity = 0.32f,
        Exposure = 0.3f,
        Contrast = 14f,
        Saturation = -14f,
        Filter = new Color(1f, 0.96f, 0.9f),
        Squeeze = TonemappingMode.Neutral,
    };

    /// <summary>The look of the map simulation, for the levels: only the way it turns light into the colors of a screen, and nothing is added.</summary>
    public static readonly PictureLook Simulation = new PictureLook
    {
        Path = "Assets/Settings/LevelLook.asset",
        Exposure = SimulationExposure,
        Filter = Color.white,
        Squeeze = TonemappingMode.ACES,
    };

    /// <summary>Where the profile is saved.</summary>
    public string Path { get; private set; }

    // Only things brighter than the threshold glow. The bulbs' glass, the water and the flashlight's lens are above it.
    public float BloomThreshold { get; private set; } = UsualBloomThreshold;
    public float BloomIntensity { get; private set; }
    public float BloomScatter { get; private set; } = UsualBloomScatter;
    public float VignetteIntensity { get; private set; }
    public float VignetteSmoothness { get; private set; } = UsualVignetteSmoothness;
    public float GrainIntensity { get; private set; }

    /// <summary>In stops: +1 is twice as bright.</summary>
    public float Exposure { get; private set; }

    public float Contrast { get; private set; }
    public float Saturation { get; private set; }
    public Color Filter { get; private set; }

    /// <summary>How very bright light is squeezed into what a screen can show, without burning it to flat white.</summary>
    public TonemappingMode Squeeze { get; private set; }
}
