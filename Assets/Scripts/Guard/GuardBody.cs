using UnityEngine;

/// <summary>
/// Makes the guard's body walk: the legs and the arms swing forward and back with every step, and the body rises and falls a little.
/// The swing follows the distance he really moved, so the feet don't slide and he stands still when he stops.
/// </summary>
public class GuardBody : MonoBehaviour
{
    [Header("The parts that swing. Each turns around its own top: the hip or the shoulder")]
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    [SerializeField] private Transform freeArm;

    [Tooltip("The part that rises and falls: everything above the legs")]
    [SerializeField] private Transform upperBody;

    [Tooltip("How far a leg swings to each side, in degrees")]
    [SerializeField] private float legSwing = 28f;

    [Tooltip("How far the free arm swings, in degrees")]
    [SerializeField] private float armSwing = 18f;

    [Tooltip("How many meters of walking two steps are (left and right)")]
    [SerializeField] private float strideLength = 1.5f;

    [Tooltip("How far the body rises and falls, in meters")]
    [SerializeField] private float bobHeight = 0.03f;

    [Tooltip("How fast the limbs return to rest when he stops, in degrees per second")]
    [SerializeField] private float returnSpeed = 120f;

    [Header("Sitting")]
    [Tooltip("How far his body goes down when he sits, in meters")]
    [SerializeField] private float sitDrop = 0.45f;

    [Tooltip("How far his legs turn forward when he sits, in degrees")]
    [SerializeField] private float sitLegTurn = 80f;

    [Tooltip("Seconds to sit down or to get up")]
    [SerializeField] private float sitSeconds = 0.8f;

    private bool wantsToSit;
    private float sitting; // From 0 (stands) to 1 (sits).
    private float hipHeight;

    private Vector3 lastPosition;
    private float stridePart; // How far into the current pair of steps he is, from 0 to 1.
    private float swing;      // From -1 to 1: where the limbs are in their swing.
    private float upperBodyRestHeight;

    private void Awake()
    {
        lastPosition = transform.position;
        upperBodyRestHeight = upperBody.localPosition.y;
        hipHeight = leftLeg.localPosition.y;
    }

    /// <summary>Sits him down, or gets him up. It takes a moment.</summary>
    public void Sit(bool sits)
    {
        wantsToSit = sits;
    }

    private void Update()
    {
        float moved = (transform.position - lastPosition).magnitude;
        lastPosition = transform.position;

        if (moved > Waves.Tiny)
        {
            stridePart = Mathf.Repeat(stridePart + moved / strideLength, 1f);
            swing = Waves.Sine(stridePart);
        }
        else
        {
            swing = Mathf.MoveTowards(swing, 0f, returnSpeed / legSwing * Time.deltaTime);
        }

        // The legs swing opposite to each other, and the free arm swings with the opposite leg.
        sitting = Mathf.MoveTowards(sitting, wantsToSit ? 1f : 0f, Time.deltaTime / sitSeconds);
        // A negative turn around the hip brings a leg forward.
        float forward = -sitLegTurn * sitting;
        leftLeg.localRotation = Quaternion.Euler(forward + swing * legSwing, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(forward - swing * legSwing, 0f, 0f);
        SetHeight(leftLeg, hipHeight - sitDrop * sitting);
        SetHeight(rightLeg, hipHeight - sitDrop * sitting);
        freeArm.localRotation = Quaternion.Euler(-swing * armSwing, 0f, 0f);

        // The body is highest when the legs pass each other, twice in every pair of steps.
        SetHeight(upperBody, upperBodyRestHeight - sitDrop * sitting + (1f - Mathf.Abs(swing)) * bobHeight);
    }

    private static void SetHeight(Transform part, float height)
    {
        Vector3 position = part.localPosition;
        position.y = height;
        part.localPosition = position;
    }
}
