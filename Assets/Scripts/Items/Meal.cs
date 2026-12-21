using UnityEngine;

/// <summary>
/// Food or water that the hero tastes on the spot when he takes it. The rest goes home with him.
/// It remembers the mouthfuls that were taken, so being caught and taking it again doesn't feed him twice.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class Meal : MonoBehaviour
{
    [Tooltip("The hero's meals: they show the hand and feed him")]
    [SerializeField] private MealInHand hand;

    [Tooltip("What is seen in his hand: a child of the head")]
    [SerializeField] private Transform shapeInHand;

    [Tooltip("The part of the shape that gets smaller with every mouthful. Empty for a bottle")]
    [SerializeField] private Transform shrinks;

    [Tooltip("How the shape is held at the mouth, in degrees. A bottle is tilted")]
    [SerializeField] private Vector3 turnAtMouth;

    [Tooltip("Where the shape is when it is at the mouth, as seen from the head")]
    [SerializeField] private Vector3 placeAtMouth;

    [Tooltip("How many mouthfuls he takes")]
    [SerializeField] private int mouthfuls = 3;

    [Tooltip("How much every mouthful fills him, out of 100")]
    [SerializeField] private float foodInMouthful = 10f;

    [Tooltip("Raised at every mouthful. The sound listens to it")]
    [SerializeField] private GameEvent mouthfulTaken;

    private Interactable thing;
    private int taken;

    public Transform ShapeInHand => shapeInHand;
    public Transform Shrinks => shrinks;
    public Vector3 TurnAtMouth => turnAtMouth;
    public Vector3 PlaceAtMouth => placeAtMouth;
    public int MouthfulsLeft => mouthfuls - taken;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        thing.Used += Begin;
    }

    private void OnDisable()
    {
        thing.Used -= Begin;
    }

    /// <summary>One mouthful. Returns how much it fills him.</summary>
    public float TakeMouthful()
    {
        taken++;
        mouthfulTaken.Raise();
        return foodInMouthful;
    }

    private void Begin()
    {
        if (MouthfulsLeft > 0)
        {
            hand.Eat(this);
        }
    }
}
