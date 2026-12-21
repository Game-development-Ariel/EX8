using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The background of the release, at the end of the ending film: it covers the screen in the blue of the night,
/// and turns slowly into the warm color of a sunrise, with a soft light that rises from the horizon at the bottom.
/// Slowly, with no flash.
/// </summary>
public class Sunrise : MonoBehaviour
{
    [SerializeField] private EndingFilm film;

    [Tooltip("Covers the whole screen. Its color is set here every frame")]
    [SerializeField] private Image background;

    [Tooltip("A soft round light at the bottom of the screen: the sun behind the horizon. It gets stronger with the sunrise")]
    [SerializeField] private Image horizonLight;

    [Tooltip("How strong the light of the horizon is at the end, from 0 to 1")]
    [SerializeField] private float strongestHorizonLight = 0.55f;

    [Tooltip("The color of the sky before the sun rises")]
    [SerializeField] private Color nightColor = new Color(0.03f, 0.04f, 0.11f);

    [Tooltip("The color of the sky at the end of the sunrise")]
    [SerializeField] private Color sunriseColor = new Color(0.74f, 0.43f, 0.27f);

    [Tooltip("Seconds the night color takes to cover what was on the screen")]
    [SerializeField] private float coverSeconds = 3f;

    [Tooltip("Seconds from the start of the release until the color is fully the sunrise")]
    [SerializeField] private float sunriseSeconds = 14f;

    private void Update()
    {
        float second = film.SecondsIn(EndingPart.Release);
        // SmoothStep makes the color start to change slowly and settle softly.
        float risen = Mathf.SmoothStep(0f, 1f, second / sunriseSeconds);
        Color color = Color.Lerp(nightColor, sunriseColor, risen);
        color.a = Mathf.Clamp01(second / coverSeconds);
        background.color = color;

        Color light = horizonLight.color;
        light.a = risen * strongestHorizonLight;
        horizonLight.color = light;
    }
}
