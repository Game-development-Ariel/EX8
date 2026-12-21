using UnityEngine;

/// <summary>
/// A lamp of a room, with everything that glows with it: the glass and the beam in the air. When the power falls it goes almost dark,
/// and when the power is back it lights up again. A weak lamp also dips for a moment every few seconds, and all the weak ones dip together,
/// because they are on the same wire.
/// </summary>
public class RoomLamp : MonoBehaviour
{
    // The part of the light that is left without power, and how fast it changes: the part of the way that is left which it goes every second.
    private const float LeftWithoutPower = 0.07f;
    private const float ChangeSpeed = 14f;

    // Two slow waves together, in radians a second. When both are high, the light dips to this part of it.
    private const float SlowWave = 0.9f;
    private const float FastWave = 2.3f;
    private const float DipsAbove = 1.75f;
    private const float LeftInDip = 0.45f;

    private static readonly int ColorProperty = Shader.PropertyToID("_BaseColor");

    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;
    [SerializeField] private Light bulb;

    [Tooltip("What glows with it: the glass, and the beam in the air")]
    [SerializeField] private Renderer[] glowing = new Renderer[0];

    [Tooltip("True for a weak lamp, whose light dips for a moment every few seconds")]
    [SerializeField] private bool isWeak;

    private MaterialPropertyBlock look;
    private float fullLight;
    private bool hasPower = true;
    private float power = 1f;
    private float shown = 1f;

    private void Awake()
    {
        look = new MaterialPropertyBlock();
        fullLight = bulb.intensity;
    }

    private void OnEnable()
    {
        powerOut.Subscribe(Fall);
        powerBack.Subscribe(ComeBack);
    }

    private void OnDisable()
    {
        powerOut.Unsubscribe(Fall);
        powerBack.Unsubscribe(ComeBack);
    }

    private void Fall()
    {
        hasPower = false;
    }

    private void ComeBack()
    {
        hasPower = true;
    }

    private void Update()
    {
        power = Mathf.Lerp(power, hasPower ? 1f : LeftWithoutPower, ChangeSpeed * Time.deltaTime);
        bool dips = isWeak && Mathf.Sin(Time.time * SlowWave) + Mathf.Sin(Time.time * FastWave) > DipsAbove;
        float light = dips ? power * LeftInDip : power;
        if (Mathf.Approximately(light, shown))
        {
            return;
        }
        shown = light;
        bulb.intensity = fullLight * light;
        foreach (Renderer part in glowing)
        {
            // An additive beam is weaker when its color is darker, like everything else that glows.
            Color color = part.sharedMaterial.GetColor(ColorProperty) * light;
            color.a = part.sharedMaterial.GetColor(ColorProperty).a;
            look.SetColor(ColorProperty, color);
            part.SetPropertyBlock(look);
        }
    }
}
