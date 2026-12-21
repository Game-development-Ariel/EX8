/// <summary>
/// The keys and gamepad buttons the game uses when nothing else was chosen in the Inspector, written the way
/// the Input System names them. Every script that reads a key takes its default from here, so one key has one name.
/// </summary>
public static class DefaultKeys
{
    // Walking: W A S D, and the arrow keys.
    public const string Forward = "<Keyboard>/w";
    public const string Back = "<Keyboard>/s";
    public const string Left = "<Keyboard>/a";
    public const string Right = "<Keyboard>/d";
    public const string ArrowUp = "<Keyboard>/upArrow";
    public const string ArrowDown = "<Keyboard>/downArrow";
    public const string ArrowLeft = "<Keyboard>/leftArrow";
    public const string ArrowRight = "<Keyboard>/rightArrow";
    public const string PadMove = "<Gamepad>/leftStick";

    // Looking around.
    public const string MouseMove = "<Mouse>/delta";
    public const string PadLook = "<Gamepad>/rightStick";

    // The action key: take, open, dig, pray.
    public const string Action = "<Keyboard>/e";
    public const string PadAction = "<Gamepad>/buttonWest";

    // Listening for the guards.
    public const string Listen = "<Keyboard>/leftShift";
    public const string PadListen = "<Gamepad>/leftShoulder";

    // Eating and drinking what he has.
    public const string Eat = "<Keyboard>/r";
    public const string PadEat = "<Gamepad>/buttonEast";

    // The hero's own lamp, on and off.
    public const string Lamp = "<Keyboard>/f";
    public const string PadLamp = "<Gamepad>/buttonNorth";

    // Going on: skipping a film, and moving to the next scene.
    public const string Enter = "<Keyboard>/enter";
    public const string Space = "<Keyboard>/space";
    public const string PadStart = "<Gamepad>/start";

    // The pause window.
    public const string Escape = "<Keyboard>/escape";
    public const string Pause = "<Keyboard>/p";
    public const string PadPause = "<Gamepad>/select";

    // Catching the mouse for the game.
    public const string MouseClick = "<Mouse>/leftButton";

    /// <summary>All the keyboard keys that walk, for a script that only needs to know that the player tried to walk.</summary>
    public static readonly string[] Walking = { Forward, Left, Back, Right, ArrowUp, ArrowDown, ArrowLeft, ArrowRight };
}
