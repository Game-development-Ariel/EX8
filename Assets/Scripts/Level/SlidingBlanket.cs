using UnityEngine;

/// <summary>
/// The look of the blanket that hides the way, and of the small crate that holds it down. He draws it over the hole, or gathers it
/// to one side, and the crate goes with it. The box that stops him is not here: it belongs to HiddenWay.
/// </summary>
public class SlidingBlanket : MonoBehaviour
{
    // How fast it slides: the part of the way that is left which it goes every second.
    private const float SlideSpeed = 6f;

    // Gathered, it loses this part of its width, and its middle and the crate move to the side, in meters.
    private const float LostWidth = 0.74f;
    private const float MovesAside = 0.53f;
    private const float CrateMovesAside = 0.55f;

    [SerializeField] private HiddenWay way;

    [Tooltip("The cloth. Its own X goes to the side it is gathered to, turned around")]
    [SerializeField] private Transform cloth;

    [Tooltip("The small crate at its foot")]
    [SerializeField] private Transform crate;

    private Vector3 clothPlace;
    private Vector3 cratePlace;
    private float gathered;

    private void Awake()
    {
        clothPlace = cloth.localPosition;
        cratePlace = crate.localPosition;
    }

    private void Update()
    {
        bool isHere = way.WasFound || way.IsCovered;
        cloth.gameObject.SetActive(isHere);
        crate.gameObject.SetActive(isHere);
        gathered = Mathf.Lerp(gathered, way.IsCovered ? 0f : 1f, SlideSpeed * Time.deltaTime);
        cloth.localScale = new Vector3(1f - LostWidth * gathered, 1f, 1f);
        cloth.localPosition = clothPlace + Vector3.left * (MovesAside * gathered);
        crate.localPosition = cratePlace + Vector3.left * (CrateMovesAside * gathered);
    }
}
