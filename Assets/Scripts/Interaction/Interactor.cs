using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The hero's hands. Every frame it finds the thing he can use (an Interactable) that is within reach and that he
/// looks at most directly, and while the action key is held it tells that thing so. The HUD reads Current to show the key and the words.
/// </summary>
public class Interactor : MonoBehaviour
{
    // Closer than this, in meters, the direction to a thing changes too fast to mean anything.
    private const float NearEnoughToIgnoreAngle = 0.6f;

    [Tooltip("The hero's head (the camera). A thing must be in front of it to be used")]
    [SerializeField] private Transform head;

    [Tooltip("How far to the side of where he looks a thing may be, in degrees. Up and down don't count: food lies on the floor")]
    [SerializeField] private float sideAngle = 65f;

    [Tooltip("Every thing in the scene that can be used. The scene builder fills the list. A thing that is turned off is skipped")]
    [SerializeField] private Interactable[] things = new Interactable[0];

    [Tooltip("The key of these hands, the way the Input System names it")]
    [SerializeField] private string key = DefaultKeys.Action;

    [Tooltip("The same on a gamepad")]
    [SerializeField] private string padButton = DefaultKeys.PadAction;

    [Tooltip("The action key. The two names above, when nothing else was chosen here")]
    [SerializeField] private InputAction useAction = new InputAction(type: InputActionType.Button);

    // A thing that needs one press is used only on a new press, so one long press doesn't use two things in a row.
    private bool waitsForNewPress;

    /// <summary>The thing the hero can use right now, or null.</summary>
    public Interactable Current { get; private set; }

    /// <summary>True while he holds the key on work that takes time, like moving stones or praying. He stands still then.</summary>
    public bool IsWorking => Current != null && Current.IsBeingHeld && Current.HoldSeconds > 0f;

    private void Awake()
    {
        if (useAction.bindings.Count == 0)
        {
            useAction.AddBinding(key);
            useAction.AddBinding(padButton);
        }
    }

    private void OnEnable()
    {
        useAction.Enable();
    }

    private void OnDisable()
    {
        useAction.Disable();
        Drop();
    }

    private void Update()
    {
        // While the game is paused the hands do nothing.
        if (Time.timeScale == 0f)
        {
            return;
        }
        Interactable looked = LookedAt();
        if (looked != Current)
        {
            Drop();
            Current = looked;
        }
        if (!useAction.IsPressed())
        {
            waitsForNewPress = false;
        }
        if (Current == null)
        {
            return;
        }
        if (useAction.IsPressed() && !waitsForNewPress)
        {
            Interactable used = Current;
            used.Hold(Time.deltaTime);
            // The holding ended in this frame: the thing was used. The key must be let go before the next thing.
            if (!used.IsBeingHeld)
            {
                waitsForNewPress = true;
            }
        }
        else
        {
            Current.Release();
        }
    }

    private void Drop()
    {
        if (Current != null)
        {
            Current.Leave();
        }
        Current = null;
    }

    /// <summary>
    /// The usable thing within its own reach that the hero looks at most directly, or null. Two things can be in reach
    /// together (a wall of sandbags next to a quiet corner): the one he turns to is the one he means.
    /// </summary>
    private Interactable LookedAt()
    {
        Interactable best = null;
        float smallestAngle = float.MaxValue;
        Vector3 looking = head.forward;
        looking.y = 0f;
        foreach (Interactable thing in things)
        {
            // Only a thing that is turned on can be used: earth that is not next in line, or a thing already taken, is off.
            if (!thing.isActiveAndEnabled)
            {
                continue;
            }

            Vector3 toStand = thing.StandPlace - head.position;
            toStand.y = 0f;
            Vector3 toThing = thing.transform.position - head.position;
            toThing.y = 0f; // Only the distance along the floor counts.
            float distance = toThing.magnitude;
            if (toStand.magnitude > thing.Reach)
            {
                continue;
            }
            // A thing right under his feet has no direction. It is always in reach, and anything he really looks at wins over it.
            float angle = thing.NeedsLooking && distance > NearEnoughToIgnoreAngle ? Vector3.Angle(looking, toThing) : sideAngle;
            if (angle > sideAngle || angle >= smallestAngle)
            {
                continue;
            }
            best = thing;
            smallestAngle = angle;
        }
        return best;
    }
}
