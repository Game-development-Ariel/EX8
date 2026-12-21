using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The player's quick settings: sound volume, mouse speed and brightness.
/// It remembers them between runs (PlayerPrefs) and applies each one to the thing it controls.
/// The pause menu's sliders call the Set methods.
/// </summary>
public class GameSettings : MonoBehaviour
{
    // The names the settings are saved under.
    private const string VolumeKey = "Settings.Volume";
    private const string MouseSpeedKey = "Settings.MouseSpeed";
    private const string BrightnessKey = "Settings.Brightness";

    [Tooltip("The hero's eyes. The mouse speed is given to them")]
    [SerializeField] private MouseLook mouseLook;

    [Tooltip("The look of the picture. Brightness changes its exposure")]
    [SerializeField] private Volume pictureLook;

    [Header("The values before the player changes anything")]
    [Tooltip("The volume of the whole game, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultVolume = 0.8f;

    [Tooltip("1 is the normal mouse speed, 2 is twice as fast")]
    [SerializeField] private float defaultMouseSpeed = 1f;

    [Tooltip("In stops of exposure added to the picture: 0 changes nothing, +1 is twice as bright")]
    [SerializeField] private float defaultBrightness = 0f;

    private ColorAdjustments colors;
    private float baseExposure;

    public float Volume { get; private set; }
    public float MouseSpeed { get; private set; }
    public float Brightness { get; private set; }

    private void Awake()
    {
        // "profile" (not sharedProfile) gives this scene its own copy, so changing it never changes the asset on disk.
        if (pictureLook.profile.TryGet(out colors))
        {
            baseExposure = colors.postExposure.value;
        }
        SetVolume(PlayerPrefs.GetFloat(VolumeKey, defaultVolume));
        SetMouseSpeed(PlayerPrefs.GetFloat(MouseSpeedKey, defaultMouseSpeed));
        SetBrightness(PlayerPrefs.GetFloat(BrightnessKey, defaultBrightness));
    }

    public void SetVolume(float volume)
    {
        Volume = volume;
        // The listener hears every sound of the game, so its volume is the volume of everything.
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }

    public void SetMouseSpeed(float speed)
    {
        MouseSpeed = speed;
        mouseLook.SpeedFactor = speed;
        PlayerPrefs.SetFloat(MouseSpeedKey, speed);
    }

    public void SetBrightness(float brightness)
    {
        Brightness = brightness;
        if (colors != null)
        {
            colors.postExposure.value = baseExposure + brightness;
        }
        PlayerPrefs.SetFloat(BrightnessKey, brightness);
    }
}
