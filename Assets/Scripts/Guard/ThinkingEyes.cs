using UnityEngine;

/// <summary>
/// The eyes of a guard who thinks. He sees where his head is turned, and his flashlight is turned with it. How far he sees
/// changes: a worried guard sees farther, a guard who sits sees less, and a guard who sleeps sees nothing.
/// A lamp in the hero's hand is seen from farther away. He also feels someone who is very close to him, but not behind his back.
/// </summary>
[RequireComponent(typeof(GuardMotor))]
public class ThinkingEyes : GuardVision
{
    [Header("A guard who thinks")]
    [Tooltip("The height of his eyes and of the hero's, in meters. The look goes along the floor at this height")]
    [SerializeField] private float eyeHeight = 1.5f;

    [Tooltip("Half of the angle he sees in, in degrees")]
    [SerializeField] private float halfOfView = 28f;

    [Tooltip("The angle to each side, in degrees, in which he feels someone very close")]
    [SerializeField] private float halfOfFeeling = 100f;

    [Tooltip("The lamp in the hero's hand. Empty in a level without one")]
    [SerializeField] private Lamp heroLamp;

    private GuardMotor motor;
    private GuardPlan plan;
    // How far he sees now, in meters. 0 while he sleeps.
    private float range;

    /// <summary>True while the hero is in a hiding place.</summary>
    public bool HeroIsInHidingPlace => HidingPlaces.Hides(Target.position);

    // A hiding place helps, unless the guard stands close and his light points right into it.
    protected override bool IsHidden => HeroIsInHidingPlace && FlatWay(Target.position).magnitude >= plan.seesIntoHidingWithin;

    private void Awake()
    {
        motor = GetComponent<GuardMotor>();
    }

    /// <summary>His eyes get the way this guard sees now: his plan, how worried he is, and if he rests.</summary>
    public void LookLike(GuardBrain guard)
    {
        plan = guard.Plan;
        float mood = guard.IsResting ? plan.sightWhenSeated : plan.sightWhenCalm + plan.sightFromWorry * guard.Worry;
        range = guard.IsAsleep ? 0f : plan.sightMeters * guard.Character.sight * mood;
    }

    public override bool SeesPlace(Vector3 place)
    {
        return isActiveAndEnabled && Sees(place, range);
    }

    protected override bool FindsHero(out float farPart)
    {
        bool isLit = heroLamp != null && heroLamp.IsLit;
        // He is sure fast when the hero is close, and slowly from anywhere farther.
        farPart = plan != null && FlatWay(Target.position).magnitude < plan.surelySeesWithin ? 0f : 1f;
        return range > 0f && Sees(Target.position, isLit ? range * plan.lampIsSeenFrom : range);
    }

    private bool Sees(Vector3 place, float sightRange)
    {
        Vector3 way = FlatWay(place);
        float distance = way.magnitude;
        float side = Vector3.Angle(motor.LooksAlong, way);
        bool isInView = (distance < sightRange && side < halfOfView) || (range > 0f && distance < FeelsWithin && side < halfOfFeeling);
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        return isInView && !Physics.Linecast(eyes, eyes + way, Walls);
    }

    private Vector3 FlatWay(Vector3 place)
    {
        Vector3 way = place - transform.position;
        way.y = 0f;
        return way;
    }
}
