using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The light the hero builds from two cables and a bulb. Until now light meant being seen. This one is his.
/// He turns it on and off himself, with the lamp key. In his tunnel he needs it to see the earth, but a guard who is close
/// sees it through the cloth, so it is a choice: light to work, dark to hide.
/// It has a battery (from day 140 on): it burns down only while the lamp is lit, and when it is empty he digs in the dark.
/// When he is caught the lamp goes out.
/// </summary>
public class Lamp : MonoBehaviour
{
    [Tooltip("The light of the lamp, a child of the hero's head. It is on only while the lamp is lit")]
    [SerializeField] private Light lampLight;

    [Tooltip("The bulb in his hand. It is seen only while the lamp is lit. Empty in a level where HeroHands shows it")]
    [SerializeField] private GameObject bulbInHand;

    [Tooltip("True when the hero has the lamp from the start of the level (the last night)")]
    [SerializeField] private bool isBuilt;

    [Tooltip("Seconds the lamp can be lit in this level. 0 means it never runs out. 60 on day 140 and 80 on the last night")]
    [SerializeField] private float batterySeconds;

    [Tooltip("Raised when the parts are home. The lamp is built then. Can be empty when he has it from the start")]
    [SerializeField] private GameEvent buildWhenRaised;

    [Tooltip("Raised when he is caught. The lamp goes out")]
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised every time he turns the lamp on or off. The click sound listens to it")]
    [SerializeField] private GameEvent lampSwitched;

    [Tooltip("The lamp key. F by default")]
    [SerializeField] private InputAction switchAction = new InputAction(type: InputActionType.Button);

    private float secondsLeft;
    private bool isOn;

    public bool IsBuilt => isBuilt;

    /// <summary>True when the lamp has a battery that runs out.</summary>
    public bool HasBattery => batterySeconds > 0f;

    /// <summary>The part of the battery that is left, from 0 to 1.</summary>
    public float BatteryPart => HasBattery ? secondsLeft / batterySeconds : 1f;

    /// <summary>The seconds of light that are left in the battery.</summary>
    public float SecondsLeft => secondsLeft;

    /// <summary>True when the battery ran out.</summary>
    public bool IsEmpty => HasBattery && secondsLeft <= 0f;

    /// <summary>True while he holds the lamp up, also when its battery is empty.</summary>
    public bool IsInHand => isBuilt && isOn;

    /// <summary>True while the lamp really gives light: it is built, it is turned on, and the battery is not empty.</summary>
    public bool IsLit => IsInHand && !IsEmpty;

    private void Awake()
    {
        secondsLeft = batterySeconds;
        if (switchAction.bindings.Count == 0)
        {
            switchAction.AddBinding(DefaultKeys.Lamp);
            switchAction.AddBinding(DefaultKeys.PadLamp);
        }
        Show();
    }

    private void OnEnable()
    {
        switchAction.Enable();
        playerCaught.Subscribe(GoOut);
        if (buildWhenRaised != null)
        {
            buildWhenRaised.Subscribe(Build);
        }
    }

    private void OnDisable()
    {
        switchAction.Disable();
        playerCaught.Unsubscribe(GoOut);
        if (buildWhenRaised != null)
        {
            buildWhenRaised.Unsubscribe(Build);
        }
    }

    private void Build()
    {
        isBuilt = true;
    }

    private void GoOut()
    {
        isOn = false;
    }

    private void Update()
    {
        // While the game is paused the key does nothing.
        if (isBuilt && Time.timeScale > 0f && switchAction.WasPressedThisFrame())
        {
            isOn = !isOn;
            lampSwitched.Raise();
        }
        if (IsLit && HasBattery)
        {
            secondsLeft = Mathf.Max(0f, secondsLeft - Time.deltaTime);
        }
        Show();
    }

    private void Show()
    {
        lampLight.enabled = IsLit;
        if (bulbInHand != null)
        {
            bulbInHand.SetActive(IsLit);
        }
    }
}
