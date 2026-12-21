using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A verse inside the world. While it is here the time stands and the screen is empty: dust of light comes out of the dark and becomes letters,
/// the letters stay for as long as it takes to read them, and then they go into the closest wall and stay there. Only he sees them.
/// </summary>
public class VerseSight : MonoBehaviour
{
    [SerializeField] private VerseBook book;
    [SerializeField] private VerseWall wall;

    [Tooltip("The hero's eyes")]
    [SerializeField] private Camera eyes;

    [SerializeField] private Font font;
    [SerializeField] private Material lettersMaterial;
    [SerializeField] private Material dustMaterial;

    [Tooltip("A dark sheet behind the letters, so the world steps back")]
    [SerializeField] private MeshRenderer veil;

    [Tooltip("The light of the letters on the walls around him")]
    [SerializeField] private Light glow;

    [Tooltip("Everything that is written on the screen. It goes away while a verse is here")]
    [SerializeField] private CanvasGroup screen;

    [SerializeField] private PauseMenu pause;

    [Tooltip("Raised when a verse goes into the stone. The sound listens to it")]
    [SerializeField] private GameEvent verseCarved;

    [Tooltip("Goes on when he doesn't want to wait. The action key by default")]
    [SerializeField] private InputAction hurryAction = new InputAction(type: InputActionType.Button);

    // ---- the place in front of his eyes, in meters
    private const float FloatsAt = 2.2f;
    private const float VeilBehind = 1.1f;
    private const float Widest = 2.5f;
    private const float WidestForScreen = 2.4f;
    private const float WidthOfOneLine = 0.95f;
    // When a wall is closer than that, the verse is closer too, and smaller, and still in front of the wall by this much.
    private const float InFrontOfWall = 0.08f;
    private const float SeesBehind = 0.2f;
    private const float Closest = 0.12f;
    // From the middle of the verse to its edge.
    private const float Half = 0.5f;
    private static readonly int[] Sides = { -1, 0, 1 };

    // ---- the times, in seconds
    private const float WriteSeconds = 1.7f;
    private const float WriteSecondsPerLine = 0.45f;
    private const float ReadSeconds = 1.5f;
    private const float ReadSecondsPerWord = 0.24f;
    private const float LeaveSeconds = 1.3f;
    private const float LeaveSecondsWithoutWall = 1.1f;
    private const float ScreenFadeSeconds = 0.4f;
    // A slow frame, or a browser tab that was hidden, doesn't skip the verse.
    private const float LongestStep = 0.1f;
    // The world steps back in this time, and comes back in this time, which ends a little after the verse is gone.
    private const float StepsBackSeconds = 0.5f;
    private const float ComesBackSeconds = 0.8f;
    private const float ComesBackAfter = 0.3f;
    // Before this part of the writing a key press doesn't hurry it: the hand is still on the key of the prayer.
    private const float CanHurryAfter = 0.8f;

    // On the way to the wall: when the letters in the air begin to go out, and when the ones in the stone appear.
    private const float GoesOutFrom = 0.75f;
    private const float CarvedAt = 0.7f;
    private const float DustGoesOutFrom = 0.6f;
    // A verse that has no wall rises a little and goes out.
    private const float Rises = 0.25f;

    // ---- the light
    private const float FloatHeight = 0.018f;
    private const float FloatSpeed = 0.9f;
    private const float GlowIntensity = 1.5f;
    private const float GlowGoesWithIt = 0.6f;
    private static readonly Color LetterColor = new Color(0.5f, 0.16f, 0.015f);
    private static readonly Color HotColor = new Color(2.2f, 1.7f, 0.9f);
    // The light stands between the letters and his eyes, this part of the way.
    private const float GlowNearEyes = 0.25f;
    private static readonly int VeilColorProperty = Shader.PropertyToID("_Tint");
    private static readonly Color VeilColor = new Color(0f, 0f, 0f, 0.72f);

    private Verse verse;
    private VerseLetters letters;
    private VerseDust dust;
    private VerseWall.Place place;
    private Vector3 airPlace;
    private Quaternion airRotation;
    private float airHeight;
    private float seconds;
    private float writeEnd;
    private float readEnd;
    private float leaveSeconds;
    private bool isCarved;
    private MaterialPropertyBlock veilLook;

    public bool IsShowing => letters != null;

    /// <summary>How deep he is in the verse: 0 is in the tunnel, and 1 is only with the words. His hands go down by it.</summary>
    public float Deep => IsShowing
        ? Mathf.Clamp01(Mathf.Min(seconds / StepsBackSeconds, (readEnd + leaveSeconds + ComesBackAfter - seconds) / ComesBackSeconds))
        : 0f;

    private void Awake()
    {
        veilLook = new MaterialPropertyBlock();
        veil.enabled = false;
        glow.enabled = false;
        if (hurryAction.bindings.Count == 0)
        {
            hurryAction.AddBinding(DefaultKeys.Action);
            hurryAction.AddBinding(DefaultKeys.PadAction);
        }
    }

    private void OnEnable()
    {
        hurryAction.Enable();
    }

    private void OnDisable()
    {
        hurryAction.Disable();
        GameTime.Go(this);
    }

    /// <summary>A prayer brings one of the verses of the book, at random.</summary>
    public void ShowNext()
    {
        Show(book.verses[VerseDeck.Shared.Next(book.verses.Count)], true);
    }

    /// <summary>The verse he says by himself when the hope is gone. It is not written anywhere: it stays with him.</summary>
    public void ShowLastPrayer()
    {
        Show(book.lastPrayer, false);
    }

    /// <summary>Stops the time and shows a verse. stays: at the end it goes into a wall.</summary>
    public void Show(Verse newVerse, bool stays)
    {
        if (IsShowing)
        {
            Finish();
        }
        GameTime.Stop(this);
        verse = newVerse;
        letters = NewPart<VerseLetters>("Verse in the Air");
        letters.Build(verse, font, lettersMaterial, new VerseLetters.Layer(Vector2.zero, LetterColor));
        dust = NewPart<VerseDust>("Dust");
        dust.Build(letters, dustMaterial);
        dust.transform.SetParent(letters.transform, false);

        Transform view = eyes.transform;
        float width = Mathf.Min(Widest, WidestForScreen * eyes.aspect, WidthOfOneLine * letters.Aspect);
        float near = PartOfWay(view, new Vector2(width, width / letters.Aspect));
        airHeight = width / letters.Aspect * near;
        airPlace = view.position + view.forward * (FloatsAt * near);
        airRotation = view.rotation;
        veil.transform.SetPositionAndRotation(view.position + view.forward * (FloatsAt + VeilBehind), airRotation);

        place = stays ? wall.FindPlace(letters.Aspect) : null;
        isCarved = false;
        seconds = 0f;
        writeEnd = WriteSeconds + WriteSecondsPerLine * letters.LineCount;
        leaveSeconds = place != null ? LeaveSeconds : LeaveSecondsWithoutWall;
        readEnd = writeEnd + ReadSeconds + ReadSecondsPerWord * verse.WordCount;
        veil.enabled = true;
        glow.enabled = true;
        Draw();
    }

    /// <summary>The part of the way to the verse's place that is free of walls, for all of the verse.</summary>
    private float PartOfWay(Transform view, Vector2 size)
    {
        float part = 1f;
        foreach (int x in Sides)
        {
            foreach (int y in Sides)
            {
                Vector3 corner = view.rotation * new Vector3(x * size.x * Half, y * size.y * Half, FloatsAt);
                float far = corner.magnitude;
                part = Mathf.Min(part, (wall.FreeWay(view.position, corner / far, far + SeesBehind) - InFrontOfWall) / far);
            }
        }
        return Mathf.Max(Closest, part);
    }

    private T NewPart<T>(string partName) where T : Component
    {
        var part = new GameObject(partName);
        part.transform.SetParent(transform, false);
        return part.AddComponent<T>();
    }

    private void Update()
    {
        bool isPaused = pause != null && pause.IsOpen;
        // The pause window is on the same screen, so it brings the screen back.
        float wanted = IsShowing && !isPaused ? 0f : 1f;
        screen.alpha = isPaused ? 1f : Mathf.MoveTowards(screen.alpha, wanted, Time.unscaledDeltaTime / ScreenFadeSeconds);
        if (!IsShowing || isPaused)
        {
            return;
        }
        seconds += Mathf.Min(Time.unscaledDeltaTime, LongestStep);
        if (hurryAction.WasPressedThisFrame() && seconds > writeEnd * CanHurryAfter)
        {
            seconds = Mathf.Max(seconds, readEnd);
        }
        if (seconds >= readEnd + leaveSeconds)
        {
            Finish();
            return;
        }
        Draw();
    }

    private void Draw()
    {
        float written = Mathf.Clamp01(seconds / writeEnd);
        float leaving = Mathf.Clamp01((seconds - readEnd) / leaveSeconds);
        float gone = Mathf.SmoothStep(0f, 1f, leaving);
        Transform air = letters.transform;
        if (place != null)
        {
            air.SetPositionAndRotation(Vector3.Lerp(airPlace, place.Middle, gone), Quaternion.Slerp(airRotation, place.Rotation, gone));
            air.localScale = Vector3.one * Mathf.Lerp(airHeight, place.Height, gone);
        }
        else
        {
            air.SetPositionAndRotation(airPlace + Vector3.up * (leaving * Rises * airHeight), airRotation);
            air.localScale = Vector3.one * airHeight;
        }
        air.position += Vector3.up * (Mathf.Sin(seconds * FloatSpeed) * FloatHeight * airHeight * (1f - gone));

        float fade = place != null ? 1f - Mathf.SmoothStep(0f, 1f, (leaving - GoesOutFrom) / (1f - GoesOutFrom)) : 1f - gone;
        letters.Write(written, HotColor, fade, seconds);
        dust.Fly(written, seconds, place != null ? 1f - Mathf.SmoothStep(0f, 1f, (leaving - DustGoesOutFrom) / (1f - DustGoesOutFrom)) : 1f - gone);

        Color sheet = VeilColor;
        sheet.a *= Deep;
        veilLook.SetColor(VeilColorProperty, sheet);
        veil.SetPropertyBlock(veilLook);
        glow.transform.position = Vector3.Lerp(air.position, eyes.transform.position, GlowNearEyes);
        glow.intensity = GlowIntensity * Mathf.SmoothStep(0f, 1f, written) * (1f - GlowGoesWithIt * gone);

        if (place != null && !isCarved && leaving > CarvedAt)
        {
            Carve();
        }
    }

    private void Carve()
    {
        isCarved = true;
        wall.Carve(verse, place);
        verseCarved.Raise();
    }

    /// <summary>It is over, at its end or in the middle. The verse stays in the stone in any case.</summary>
    private void Finish()
    {
        if (place != null && !isCarved)
        {
            Carve();
        }
        Destroy(letters.gameObject);
        letters = null;
        veil.enabled = false;
        glow.enabled = false;
        GameTime.Go(this);
    }
}
