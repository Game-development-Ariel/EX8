using UnityEngine;

/// <summary>
/// Makes the guard's body walk: the legs swing forward and back with every step, the hand on the rifle moves a little with them,
/// and the body rises and falls. The swing follows the distance he really moved, so the feet don't slide and he stands still when he stops.
/// How a guard who thinks sits, sleeps, smokes and talks is in GuardPoses, which comes after it in every frame.
/// </summary>
public class GuardBody : MonoBehaviour
{
    [Header("The parts that swing. Each turns around its own top: the hip or the shoulder")]
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    [SerializeField] private Transform freeArm;

    [Tooltip("All of his body, which rises and falls")]
    [SerializeField] private Transform body;

    [Tooltip("How far a leg swings to each side, in degrees")]
    [SerializeField] private float legSwing = 28.6f;

    [Tooltip("How far the free arm swings, in degrees")]
    [SerializeField] private float armSwing = 4.3f;

    [Tooltip("How many meters of walking two steps are (left and right)")]
    [SerializeField] private float strideLength = 1.85f;

    [Tooltip("How far the body rises and falls, in meters")]
    [SerializeField] private float bobHeight = 0.025f;

    private Vector3 lastPosition;
    private float stridePart; // How far into the current pair of steps he is, from 0 to 1.

    private void Awake()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        float moved = (transform.position - lastPosition).magnitude;
        lastPosition = transform.position;
        stridePart = Mathf.Repeat(stridePart + moved / strideLength, 1f);
        float wave = Waves.Sine(stridePart);
        float swing = moved > Waves.Tiny ? wave : 0f;

        // The legs swing opposite to each other. A negative turn around the hip brings a leg forward.
        leftLeg.localRotation = Quaternion.Euler(-swing * legSwing, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(swing * legSwing, 0f, 0f);
        freeArm.localRotation = Quaternion.Euler(-swing * armSwing, 0f, 0f);
        body.SetLocalPositionAndRotation(Vector3.up * (Mathf.Abs(wave) * bobHeight), Quaternion.identity);
    }
}
