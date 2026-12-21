using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Walks the hero through the 3D tunnel, seen through his eyes.
/// W and S (and the up and down arrows) go where he faces, and A and D go sideways. Gravity keeps him on the floor.
/// The movement goes through a CharacterController, so walls stop him and he slides along them.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonMovement : MonoBehaviour
{
    // A small push down while standing on the floor keeps the controller touching it, so IsGrounded stays true.
    private const float StickToFloorSpeed = -1f;

    // The design's "speed floor": little hope and rubble together leave him at least half his walking speed. Crawling is not part of it.
    private const float SlowestSpeedPart = 0.5f;

    /// <summary>Slower than this, in meters per second, someone counts as standing. The guard's step sounds use it too.</summary>
    public const float MinSpeedToWalk = 0.1f;

    // The names the Input System gives to four keys that work together as one direction, and to each of the four.
    private const string FourKeysAsDirection = "2DVector";
    private const string Up = "Up";
    private const string Down = "Down";
    private const string Left = "Left";
    private const string Right = "Right";

    [Tooltip("Walking speed, in meters per second. The hero is weak, so he is slow")]
    [SerializeField] private float walkSpeed = 2.6f;

    [Tooltip("How fast falling speeds up, in meters per second every second")]
    [SerializeField] private float gravity = 9.81f;

    [Tooltip("His hands. While they work he stands in his place")]
    [SerializeField] private Interactor[] hands = new Interactor[0];

    [Tooltip("The movement direction. WASD, arrows and the left gamepad stick by default")]
    [SerializeField]
    private InputAction moveAction = new InputAction(type: InputActionType.Value, expectedControlType: nameof(Vector2));

    private CharacterController controller;
    private float fallSpeed;

    /// <summary>How fast the hero moves across the floor right now, in meters per second. The head bob reads it.</summary>
    public float Speed => new Vector2(controller.velocity.x, controller.velocity.z).magnitude;

    // How many pieces of slow ground (SlowZone) the hero stands in right now, and the part of his speed they leave him.
    // Pieces of rubble touch each other, so he enters the next one before he leaves the last: a counter, and not a yes or no.
    private int slowGroundCount;
    private float slowGroundPart = 1f;

    // The part of his speed that his hope leaves him (see HopeSpeed). 1 until someone sets it.
    private float hopeSpeedPart = 1f;

    // The part of his speed that is left when he crawls. 1 while he stands.
    private float crawlSpeedPart = 1f;

    /// <summary>
    /// The part of the walking speed he has right now: 1 normally, less on slow ground, with little hope and while he crawls.
    /// Hope and slow ground never leave him less than the slowest part: he can always get away.
    /// </summary>
    public float SpeedPart => Mathf.Max(SlowestSpeedPart, (slowGroundCount > 0 ? slowGroundPart : 1f) * hopeSpeedPart) * crawlSpeedPart;

    /// <summary>Sets the part of his speed that is left while he crawls. 1 when he stands up.</summary>
    public void SetCrawlSpeed(float part)
    {
        crawlSpeedPart = part;
    }

    /// <summary>Sets the part of his speed that his hope leaves him, from 0 to 1.</summary>
    public void SetHopeSpeed(float part)
    {
        hopeSpeedPart = part;
    }

    /// <summary>The hero stepped onto a piece of slow ground that leaves him this part of his speed.</summary>
    public void EnterSlowGround(float part)
    {
        slowGroundCount++;
        slowGroundPart = part;
    }

    /// <summary>The hero stepped off a piece of slow ground.</summary>
    public void LeaveSlowGround()
    {
        slowGroundCount = Mathf.Max(0, slowGroundCount - 1);
    }

    /// <summary>Forgets all slow ground, after a jump that the slow ground doesn't hear about (being taken back to the cell).</summary>
    public void ForgetSlowGround()
    {
        slowGroundCount = 0;
    }

    /// <summary>True while the hero really moves across the floor. The step sounds read it.</summary>
    public bool IsWalking => enabled && Speed > MinSpeedToWalk;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        AddDefaultKeys();
    }

    // Unity runs this in the editor when the component is added or changed, so the keys show in the Inspector.
    private void OnValidate()
    {
        AddDefaultKeys();
    }

    private void AddDefaultKeys()
    {
        if (moveAction.bindings.Count == 0)
        {
            moveAction.AddCompositeBinding(FourKeysAsDirection)
                .With(Up, DefaultKeys.Forward)
                .With(Down, DefaultKeys.Back)
                .With(Left, DefaultKeys.Left)
                .With(Right, DefaultKeys.Right);
            moveAction.AddCompositeBinding(FourKeysAsDirection)
                .With(Up, DefaultKeys.ArrowUp)
                .With(Down, DefaultKeys.ArrowDown);
            moveAction.AddBinding(DefaultKeys.PadMove);
        }
    }

    // An InputAction reads nothing until it is enabled.
    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private bool HandsAreBusy()
    {
        foreach (Interactor hand in hands)
        {
            if (hand.IsWorking)
            {
                return true;
            }
        }
        return false;
    }

    private void Update()
    {
        Vector2 input = HandsAreBusy() ? Vector2.zero : Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);

        // The input is in the hero's own directions: Y is forward and X is to his right.
        Vector3 walkVelocity = (transform.forward * input.y + transform.right * input.x) * (walkSpeed * SpeedPart);

        if (controller.isGrounded)
        {
            fallSpeed = StickToFloorSpeed;
        }
        else
        {
            fallSpeed -= gravity * Time.deltaTime;
        }

        // Move wants the distance for this frame. It stops at walls by itself.
        controller.Move((walkVelocity + Vector3.up * fallSpeed) * Time.deltaTime);
    }
}
