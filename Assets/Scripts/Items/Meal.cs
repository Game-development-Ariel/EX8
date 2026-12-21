using UnityEngine;

/// <summary>
/// Bread or water the hero can eat or drink, on the same object as its Pickup. It remembers the mouthfuls that were taken, so losing it and taking it again doesn't feed him twice.
/// </summary>
[RequireComponent(typeof(Pickup))]
public class Meal : MonoBehaviour
{
    [Tooltip("The words next to the eating key, for example: eat the bread")]
    [SerializeField] private string prompt = "eat";

    [Tooltip("What is seen in his hand: a child of the head")]
    [SerializeField] private Transform shapeInHand;

    [Tooltip("The part of the shape that gets smaller with every mouthful. Empty for a bottle")]
    [SerializeField] private Transform shrinks;

    [Tooltip("How the shape is held at the mouth, in degrees. A bottle is tilted")]
    [SerializeField] private Vector3 turnAtMouth;

    [Tooltip("Where the shape is when it is at the mouth, as seen from the head")]
    [SerializeField] private Vector3 placeAtMouth;

    [Tooltip("How many mouthfuls it has")]
    [SerializeField] private int mouthfuls = 3;

    [Tooltip("How much every mouthful fills him, out of 100")]
    [SerializeField] private float foodInMouthful = 10f;

    [Tooltip("Raised at every mouthful. The sound listens to it")]
    [SerializeField] private GameEvent mouthfulTaken;

    public string Prompt => prompt;
    public Transform ShapeInHand => shapeInHand;
    public Transform Shrinks => shrinks;
    public Vector3 TurnAtMouth => turnAtMouth;
    public Vector3 PlaceAtMouth => placeAtMouth;
    public int Mouthfuls => mouthfuls;
    public int MouthfulsTaken { get; private set; }
    public int MouthfulsLeft => mouthfuls - MouthfulsTaken;

    /// <summary>Part of it was already eaten the day before.</summary>
    public void LeaveOnly(int mouthfulsLeft)
    {
        MouthfulsTaken = mouthfuls - mouthfulsLeft;
    }

    /// <summary>One mouthful. Returns how much it fills him.</summary>
    public float TakeMouthful()
    {
        MouthfulsTaken++;
        mouthfulTaken.Raise();
        return foodInMouthful;
    }
}
