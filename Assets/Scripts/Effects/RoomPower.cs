using UnityEngine;

/// <summary>
/// The electricity of all the lamps of the rooms, with everything that glows with them: the glass and the beams in the air.
/// When the power falls they go almost dark, and when it is back they light up again. The weak lamps also dip for a moment every few
/// seconds, all together, because they are on the same wire. The walls and the things read it from two numbers that all the materials share.
/// </summary>
public class RoomPower : MonoBehaviour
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
    private static readonly int PowerProperty = Shader.PropertyToID("_RoomPower");
    private static readonly int WeakPowerProperty = Shader.PropertyToID("_WeakRoomPower");

    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;

    [Tooltip("What glows with the lamps: their glass, and the beams in the air")]
    [SerializeField] private Renderer[] glowing = new Renderer[0];

    [Tooltip("What glows with the weak lamps, whose light dips")]
    [SerializeField] private Renderer[] glowingWeakly = new Renderer[0];

    private MaterialPropertyBlock look;
    private bool hasPower = true;
    private float power = 1f;
    private float shown = 1f;
    private float shownWeak = 1f;

    private void Awake()
    {
        look = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        powerOut.Subscribe(Fall);
        powerBack.Subscribe(ComeBack);
        Shader.SetGlobalFloat(PowerProperty, shown);
        Shader.SetGlobalFloat(WeakPowerProperty, shownWeak);
    }

    private void OnDisable()
    {
        powerOut.Unsubscribe(Fall);
        powerBack.Unsubscribe(ComeBack);
        // The next scene can be one without such lamps.
        Shader.SetGlobalFloat(PowerProperty, 0f);
        Shader.SetGlobalFloat(WeakPowerProperty, 0f);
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
        bool dips = Mathf.Sin(Time.time * SlowWave) + Mathf.Sin(Time.time * FastWave) > DipsAbove;
        Show(glowing, PowerProperty, power, ref shown);
        Show(glowingWeakly, WeakPowerProperty, dips ? power * LeftInDip : power, ref shownWeak);
    }

    private void Show(Renderer[] parts, int property, float light, ref float shownBefore)
    {
        if (Mathf.Approximately(light, shownBefore))
        {
            return;
        }
        shownBefore = light;
        Shader.SetGlobalFloat(property, light);
        foreach (Renderer part in parts)
        {
            // An additive beam is weaker when its color is darker, like everything else that glows.
            Color full = part.sharedMaterial.GetColor(ColorProperty);
            Color color = full * light;
            color.a = full.a;
            look.SetColor(ColorProperty, color);
            part.SetPropertyBlock(look);
        }
    }
}
