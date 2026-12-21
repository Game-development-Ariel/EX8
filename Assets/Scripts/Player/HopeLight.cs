using UnityEngine;

/// <summary>
/// The rule of the game "hope is power": the more hope the hero has, the better he sees in the dark.
/// It sets the reach and the strength of the weak light around him, and moves to a new value softly.
/// </summary>
public class HopeLight : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private Light lightAroundHero;

    [Header("With no hope at all")]
    [Tooltip("How far the light reaches, in meters")]
    [SerializeField] private float rangeWithNoHope = 5f;

    [Tooltip("How strong the light is")]
    [SerializeField] private float intensityWithNoHope = 0.7f;

    [Header("With full hope")]
    [Tooltip("How far the light reaches, in meters")]
    [SerializeField] private float rangeWithFullHope = 11f;

    [Tooltip("How strong the light is")]
    [SerializeField] private float intensityWithFullHope = 2.2f;

    [Tooltip("How fast the light follows a change of hope, as a part of the whole way per second")]
    [SerializeField] private float followSpeed = 0.5f;

    private float shownPart;

    private void Start()
    {
        shownPart = hope.Part;
    }

    private void Update()
    {
        shownPart = Mathf.MoveTowards(shownPart, hope.Part, followSpeed * Time.deltaTime);
        lightAroundHero.range = Mathf.Lerp(rangeWithNoHope, rangeWithFullHope, shownPart);
        lightAroundHero.intensity = Mathf.Lerp(intensityWithNoHope, intensityWithFullHope, shownPart);
    }
}
