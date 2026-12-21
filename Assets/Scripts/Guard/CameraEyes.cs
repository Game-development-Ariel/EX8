using UnityEngine;

/// <summary>
/// The eyes of a security camera. It sees along the floor: whoever is close enough and in the direction it is turned to, with no wall between them.
/// A lamp in the hero's hand is seen from farther away. After it called the guards it rests for a while. Its red beam gets
/// brighter the more sure it is, and it blinks after it called.
/// </summary>
public class CameraEyes : GuardVision
{
    [Header("A camera")]
    [Tooltip("How far it sees, in meters along the floor")]
    [SerializeField] private float sightMeters = 7f;

    [Tooltip("Half of the angle it sees in, in degrees")]
    [SerializeField] private float halfOfView = 18.3f;

    [Tooltip("The lamp in the hero's hand is seen from this many times farther")]
    [SerializeField] private float lampIsSeenFrom = 1.4f;

    [SerializeField] private Lamp heroLamp;

    [Tooltip("Seconds in which it sees nothing after it called the guards")]
    [SerializeField] private float secondsOfRest = 12f;

    [Header("The beam")]
    [SerializeField] private Renderer beam;

    [Tooltip("How much of the beam is seen when it sees nobody, and how much is added when it is sure. From 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float calmBeam = 0.07f;
    [Range(0f, 1f)]
    [SerializeField] private float sureBeam = 0.2f;

    [Tooltip("The beam blinks for this many seconds after it called, and this fast, in radians a second")]
    [SerializeField] private float blinkSeconds = 7f;
    [SerializeField] private float blinkSpeed = 12f;

    private const string ColorProperty = "_BaseColor";

    private MaterialPropertyBlock look;
    private Color color;
    private float callTime = float.NegativeInfinity;

    private bool IsResting => Time.time < callTime + secondsOfRest;

    // In a hiding place the dark covers him.
    protected override bool IsHidden => HidingPlaces.Hides(Target.position);

    private void Awake()
    {
        look = new MaterialPropertyBlock();
        color = beam.sharedMaterial.GetColor(ColorProperty);
    }

    /// <summary>It called the guards. It forgets what it saw, and rests.</summary>
    public void Rest()
    {
        callTime = Time.time;
        Exposure = 0f;
    }

    protected override bool FindsHero(out float farPart)
    {
        farPart = 1f;
        if (IsResting)
        {
            return false;
        }
        Vector3 way = Target.position - transform.position;
        way.y = 0f;
        float range = heroLamp != null && heroLamp.IsLit ? sightMeters * lampIsSeenFrom : sightMeters;
        // Under the ceiling the look passes over the furniture, so it goes down from the camera itself.
        return way.magnitude < range && Vector3.Angle(transform.forward, way) < halfOfView
            && !Physics.Linecast(transform.position, Target.position, Walls);
    }

    private void LateUpdate()
    {
        bool blinks = Time.time < callTime + blinkSeconds;
        float brightness = blinks ? Mathf.InverseLerp(-1f, 1f, Mathf.Sin(Time.time * blinkSpeed)) : Exposure;
        color.a = calmBeam + sureBeam * brightness;
        look.SetColor(ColorProperty, color);
        beam.SetPropertyBlock(look);
    }
}
