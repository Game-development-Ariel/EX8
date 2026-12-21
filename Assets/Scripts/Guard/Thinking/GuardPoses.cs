using UnityEngine;

/// <summary>
/// What the body of a guard who thinks does besides walking: he breathes, sits down on the seat itself and drinks, lies down to sleep,
/// smokes, tilts his head to hear, and moves his hand when he talks. When he sits, his flashlight is off and his rifle is put away.
/// It only shows what GuardBrain decided. It runs after GuardBody and changes what the pose needs.
/// </summary>
public class GuardPoses : MonoBehaviour
{
    [SerializeField] private GuardBrain brain;

    [Header("The parts that move. A negative turn brings an arm or a leg forward")]
    [SerializeField] private Transform body;
    [SerializeField] private Transform head;
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    [SerializeField] private Transform freeArm;
    [SerializeField] private Transform flashlightArm;

    [Header("What is seen only sometimes")]
    [SerializeField] private Light flashlight;

    [Tooltip("The light in the air, the lens and the rifle: they are gone while he sits")]
    [SerializeField] private GameObject[] hiddenWhenSeated = new GameObject[0];

    [Tooltip("The burning end of the cigarette")]
    [SerializeField] private GameObject ember;

    [Header("His head, in degrees. Speeds are in radians of the wave in a second")]
    [SerializeField] private float breath = 1.15f;
    [SerializeField] private float breathSpeed = 1.7f;
    [Tooltip("How far he tilts his head to hear")]
    [SerializeField] private float listenTilt = 12.6f;

    [Header("Sitting")]
    [Tooltip("How far his body goes down, in meters")]
    [SerializeField] private float sitDrop = 0.36f;
    [Tooltip("How far his legs turn forward, in degrees")]
    [SerializeField] private float sitLegTurn = 83f;
    [Tooltip("How far the hand with the tea goes up, in degrees")]
    [SerializeField] private float drinkTurn = 63f;
    [SerializeField] private float drinkSpeed = 0.7f;
    [Tooltip("He drinks while the wave is higher than this, from -1 to 1")]
    [SerializeField] private float drinksAbove = 0.75f;

    [Header("Sleeping")]
    [Tooltip("How high his back is, in meters")]
    [SerializeField] private float lieHeight = 0.3f;
    [Tooltip("How far his feet are from the middle of the mattress, in meters")]
    [SerializeField] private float feetFromMiddle = 0.75f;
    [Tooltip("How far each arm goes down to his side, in degrees")]
    [SerializeField] private float freeArmDown = 37.2f;
    [SerializeField] private float flashlightArmDown = 60.2f;

    [Header("Smoking")]
    [Tooltip("How far the hand goes up to his mouth, in degrees")]
    [SerializeField] private float smokeTurn = 88.8f;
    [SerializeField] private float smokeSpeed = 0.9f;
    [Tooltip("The hand is up while the wave is higher than this, from -1 to 1")]
    [SerializeField] private float smokesAbove = 0.2f;

    [Header("Talking")]
    [Tooltip("How far forward his hand is while he talks, and how far it moves around it, in degrees")]
    [SerializeField] private float talkTurn = 25.8f;
    [SerializeField] private float talkSpeed = 5f;
    [Tooltip("Two guards who talk don't move together: this is how far ahead the second one is, in radians")]
    [SerializeField] private float talkAhead = 2f;
    [SerializeField] private float nod = 5.7f;
    [SerializeField] private float nodSpeed = 3f;

    private const float LyingDown = 90f;
    // Less than this of sitting (0 to 1) is standing.
    private const float StartsToSit = 0.01f;

    // After GuardBody moved the body in this frame.
    private void LateUpdate()
    {
        bool isSeated = brain.Sitting > StartsToSit && brain.Activity != null && brain.Activity.HasSeat;
        bool lies = isSeated && brain.Activity.pose == GuardPose.Sleep;
        // Positive x brings an arm back and down, and nods the head forward.
        flashlightArm.localRotation = Turned(lies ? flashlightArmDown : 0f);
        if (isSeated)
        {
            TakeTheSeat(brain.Activity, lies);
        }
        MoveHands();
        MoveHead();
        flashlight.enabled = !brain.IsResting;
        foreach (GameObject thing in hiddenWhenSeated)
        {
            thing.SetActive(!brain.IsResting);
        }
    }

    /// <summary>He goes from the tile where he stands to the seat itself.</summary>
    private void TakeTheSeat(GuardActivity activity, bool lies)
    {
        float part = brain.Sitting;
        Vector3 place = Vector3.Lerp(transform.position, brain.Map.PlaceOf(activity.seat), part);
        if (lies)
        {
            // He falls back from his feet, so his feet are at the end of the mattress.
            place += transform.forward * (feetFromMiddle * part) + Vector3.up * (lieHeight * part);
            body.SetPositionAndRotation(place, transform.rotation * Turned(-LyingDown * part));
            freeArm.localRotation = Turned(freeArmDown);
            return;
        }
        body.position = place + Vector3.down * (sitDrop * part);
        leftLeg.localRotation = Turned(-sitLegTurn * part);
        rightLeg.localRotation = Turned(-sitLegTurn * part);
        freeArm.localRotation = Turned(brain.Wave(1f, drinkSpeed) > drinksAbove ? -drinkTurn : 0f);
    }

    private void MoveHands()
    {
        bool smokes = brain.IsAtActivity && brain.Activity.pose == GuardPose.Smoke;
        ember.SetActive(smokes);
        if (smokes && brain.Wave(1f, smokeSpeed) > smokesAbove)
        {
            freeArm.localRotation = Turned(-smokeTurn);
        }
        if (brain.Talk.IsOn)
        {
            freeArm.localRotation = Turned(-talkTurn - brain.Wave(talkTurn, talkSpeed, brain.Number * talkAhead));
        }
    }

    private void MoveHead()
    {
        float nods = brain.Talk.IsOn ? brain.Wave(nod, nodSpeed, brain.Number) : brain.Wave(breath, breathSpeed);
        head.localRotation = Quaternion.Euler(-nods, 0f, brain.IsListening ? listenTilt : 0f);
    }

    private static Quaternion Turned(float degrees)
    {
        return Quaternion.Euler(degrees, 0f, 0f);
    }
}
