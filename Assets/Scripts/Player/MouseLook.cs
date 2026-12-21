using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Turns the hero's eyes with the mouse, or to the sides with the left and right arrows. Moving the mouse sideways turns the whole body,
/// and moving it up and down tilts only the head (the camera), so "forward" for walking stays level.
/// Catching the mouse for the game is the job of MouseCatcher, on the same object.
/// </summary>
public class MouseLook : MonoBehaviour
{
    [Tooltip("The camera, a child of the hero. Only it tilts up and down")]
    [SerializeField] private Transform head;

    [Tooltip("Degrees of turning for every pixel the mouse moves")]
    [SerializeField] private float sensitivity = 0.1375f;

    [Tooltip("How far up and down the head can tilt, in degrees")]
    [SerializeField] private float maxTilt = 68.75f;

    [Tooltip("The look direction. The mouse and the right gamepad stick by default")]
    [SerializeField]
    private InputAction lookAction = new InputAction(type: InputActionType.Value, expectedControlType: nameof(Vector2));

    [Tooltip("Turning with the keyboard. The left and right arrows by default")]
    [SerializeField] private InputAction turnAction = new InputAction(type: InputActionType.Value, expectedControlType: "Axis");

    [Tooltip("How fast the arrows turn him, in degrees per second")]
    [SerializeField] private float turnSpeed = 103f;

    [Tooltip("The stick gives -1 to 1 and the mouse gives pixels, so the stick is multiplied by this to turn at a speed close to the mouse")]
    [SerializeField] private float gamepadStickScale = 15f;

    // The names the Input System gives to two keys that work together as one axis, and to each of the two.
    private const string TwoKeysAsAxis = "1DAxis";
    private const string Negative = "Negative";
    private const string Positive = "Positive";

    private float tilt;

    /// <summary>Multiplies the mouse speed. The player sets it in the quick settings.</summary>
    public float SpeedFactor { get; set; } = 1f;

    private void Awake()
    {
        if (lookAction.bindings.Count == 0)
        {
            lookAction.AddBinding(DefaultKeys.MouseMove);
            string scale = gamepadStickScale.ToString(CultureInfo.InvariantCulture);
            lookAction.AddBinding(DefaultKeys.PadLook).WithProcessor($"scaleVector2(x={scale},y={scale})");
        }
        if (turnAction.bindings.Count == 0)
        {
            turnAction.AddCompositeBinding(TwoKeysAsAxis).With(Negative, DefaultKeys.ArrowLeft).With(Positive, DefaultKeys.ArrowRight);
        }
    }

    private void OnEnable()
    {
        lookAction.Enable();
        turnAction.Enable();
    }

    private void OnDisable()
    {
        lookAction.Disable();
        turnAction.Disable();
    }

    private void Update()
    {
        // While the game is paused the mouse belongs to the pause window.
        if (Time.timeScale == 0f)
        {
            return;
        }

        Vector2 look = lookAction.ReadValue<Vector2>() * (sensitivity * SpeedFactor);
        transform.Rotate(0f, look.x + turnAction.ReadValue<float>() * turnSpeed * Time.deltaTime, 0f);

        // Moving the mouse up should tilt the head up, which is a negative angle around X.
        tilt = Mathf.Clamp(tilt - look.y, -maxTilt, maxTilt);
        head.localRotation = Quaternion.Euler(tilt, 0f, 0f);
    }
}
