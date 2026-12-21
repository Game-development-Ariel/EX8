using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Nothing in the game refers to this assembly, so without this line the build would leave it out.
[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]

/// <summary>
/// The test menu, for us and not for the players: jump to any level, finish the next task, stand next to anything, and make
/// the moments of the story happen now. T opens and closes it, the arrows choose and Enter does.
/// It is only in the editor and in the test build (Tools > Tunnel > Build Test WebGL). In the real build this code does not exist.
/// It makes itself when the game starts, so no scene and no script of the game knows about it.
/// </summary>
public class TestMenu : MonoBehaviour
{
    // ---- the numbers it changes the game by
    private const int HopeStep = 25;
    private const float NormalSpeed = 1f;
    private const float FastSpeed = 3f;
    private const float SkipSpeed = 10f;

    // The asset name of the event that is raised a little before the guard leaves to check the cell.
    private const string CellCheckEvent = "CellCheckComing";

    // ---- moving in the list while an arrow is held, in seconds
    private const float SecondsBeforeRepeat = 0.35f;
    private const float SecondsBetweenRepeats = 0.07f;

    // ---- how it looks
    private const string FontName = "LegacyRuntime.ttf";
    private const int FontSize = 22;
    private const int TopLayer = 1000; // Above every other canvas of the game.
    private const float PanelWidth = 720f;
    private const float PanelMargin = 24f;
    private static readonly Vector2 ScreenSize = new Vector2(1920f, 1080f);
    private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.88f);
    private static readonly Color CornerColor = new Color(1f, 0.85f, 0.4f, 0.8f);
    private const string ChosenColor = "#FFD966";
    private const string CornerWords = "TEST BUILD   ( T )";
    private const string Title = "TEST MENU     arrows: choose     Enter: do     T: close\n";

    private readonly List<(string Words, Action Do)> lines = new List<(string, Action)>();
    private TestActions actions;
    private Text list;
    private GameObject panel;
    private Text corner;
    private EventSystem pausedEvents;
    private GameEvent cellCheckComing;
    private int chosen;
    private float nextRepeat;
    private float speed = NormalSpeed;
    private bool guardsCanCatch = true;
    private bool heroWokeUp;
    private string note = "";

    public bool IsOpen => panel.activeSelf;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void MakeItself()
    {
        DontDestroyOnLoad(new GameObject("Test Menu", typeof(TestMenu)));
    }

    private void Awake()
    {
        BuildScreen();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StopSkipping();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllCoroutines();
        StopSkipping();
        heroWokeUp = false;
        actions = new TestActions();
    }

    // LateUpdate, so the Enter that chose a line here was already missed by the scripts of the paused game.
    private void LateUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || actions == null)
        {
            return;
        }
        heroWokeUp |= actions.HeroCanMove;
        if (!IsOpen)
        {
            KeepTheChanges();
            // While the pause window is open the game is already stopped, and this menu stays out of it.
            if (keyboard.tKey.wasPressedThisFrame && Time.timeScale > 0f && !IsTyping())
            {
                Open();
            }
            return;
        }
        if (keyboard.tKey.wasPressedThisFrame)
        {
            Close();
            return;
        }
        int step = Step(keyboard.downArrowKey) - Step(keyboard.upArrowKey);
        if (step != 0)
        {
            chosen = (chosen + step + lines.Count) % lines.Count;
            Show();
        }
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            Action choice = lines[chosen].Do;
            Close();
            choice();
        }
    }

    /// <summary>True while a name is typed in the login page: there a T is only a letter.</summary>
    private static bool IsTyping()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        return selected != null && selected.TryGetComponent(out InputField field) && field.isFocused;
    }

    /// <summary>1 in a frame in which the list should move: the key was just pressed, or it is held for a while.</summary>
    private int Step(KeyControl key)
    {
        if (key.wasPressedThisFrame)
        {
            nextRepeat = Time.unscaledTime + SecondsBeforeRepeat;
            return 1;
        }
        if (key.isPressed && Time.unscaledTime >= nextRepeat)
        {
            nextRepeat = Time.unscaledTime + SecondsBetweenRepeats;
            return 1;
        }
        return 0;
    }

    /// <summary>The game sets its clock back to normal after a pause, and the power turns cameras on again. This keeps what was chosen here.</summary>
    private void KeepTheChanges()
    {
        if (Time.timeScale > 0f && !Mathf.Approximately(Time.timeScale, speed) && speed != NormalSpeed)
        {
            Time.timeScale = speed;
        }
        // Until the hero woke up the guards still wait for the event that he did, so they are left alone.
        if (!guardsCanCatch && heroWokeUp)
        {
            TestActions.LetGuardsCatch(false);
        }
        corner.text = CornerWords + (guardsCanCatch ? "" : "   nobody catches") + (speed == NormalSpeed ? "" : "   speed x" + speed) + note;
    }

    // ---------------------------------------------------------------- the window

    private void Open()
    {
        note = "";
        FillList();
        chosen = Mathf.Min(chosen, lines.Count - 1);
        Show();
        panel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
        // The arrows and Enter belong to this menu now, and not to the buttons of the game's menu behind it.
        pausedEvents = EventSystem.current;
        if (pausedEvents != null)
        {
            pausedEvents.enabled = false;
        }
    }

    private void Close()
    {
        panel.SetActive(false);
        Time.timeScale = speed;
        AudioListener.pause = false;
        if (pausedEvents != null)
        {
            pausedEvents.enabled = true;
        }
    }

    private void Show()
    {
        var words = new StringBuilder(Title);
        for (int i = 0; i < lines.Count; i++)
        {
            words.Append(i == chosen ? "\n<color=" + ChosenColor + ">>  " + lines[i].Words + "</color>" : "\n    " + lines[i].Words);
        }
        list.text = words.ToString();
    }

    private void Add(string words, Action action)
    {
        lines.Add((words, action));
    }

    // ---------------------------------------------------------------- the lines

    /// <summary>The lines fit the scene and the moment: a level with no bombings has no line for them.</summary>
    private void FillList()
    {
        lines.Clear();
        if (actions.HeroCanMove)
        {
            AddTaskLines();
            AddMomentLines();
            AddHeroLines();
        }
        Add(guardsCanCatch ? "Nobody can catch me: off" : "Nobody can catch me: ON", SwitchCatching);
        Add("Game speed: " + (speed == NormalSpeed ? "normal" : "x" + speed), SwitchSpeed);
        if (actions.HeroCanMove)
        {
            AddPlaceLines();
        }
        AddSceneLines();
    }

    private void AddTaskLines()
    {
        if (actions.NextTask != null)
        {
            Add("Finish the next task: " + actions.NextTask.Title, actions.FinishNextTask);
        }
        if (actions.CanDig)
        {
            Add("Dig one meter", actions.DigOneMeter);
        }
    }

    private void AddMomentLines()
    {
        if (actions.HasBombing)
        {
            Add("Now: a bombing", () => StartCoroutine(actions.Bomb()));
        }
        if (actions.HasCellCheck)
        {
            Add("Now: the cell check (waits on the mattress, fast)", SkipToCellCheck);
        }
        Pickup bulb = actions.Bulb;
        if (bulb != null)
        {
            Add("Now: the breaking point (takes the bulb)", () => actions.Use(bulb.GetComponent<Interactable>()));
        }
    }

    private void AddHeroLines()
    {
        Add("Hope +" + HopeStep + "   (now " + actions.HopeNow + ")", () => actions.ChangeHope(HopeStep));
        Add("Hope -" + HopeStep, () => actions.ChangeHope(-HopeStep));
        if (actions.HasBattery)
        {
            Add("Fill the battery of the lamp", actions.FillBattery);
        }
    }

    private void AddPlaceLines()
    {
        if (actions.HasMattress)
        {
            Add("Go to: the mattress", actions.GoToMattress);
        }
        if (actions.HasGuard)
        {
            Add("Go to: where the first guard starts", actions.GoToGuardsRoom);
        }
        foreach (Interactable place in actions.Places())
        {
            // The words of a locked thing say what is missing, so its name is clearer here.
            Add("Go to: " + (place.IsLocked ? place.name : place.Prompt), () => actions.PutHeroAt(place.transform.position));
        }
    }

    private void AddSceneLines()
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            int scene = i;
            string name = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            Add("Open: " + name, () => OpenScene(scene));
        }
    }

    // ---------------------------------------------------------------- what the lines do

    private void SwitchCatching()
    {
        guardsCanCatch = !guardsCanCatch;
        if (guardsCanCatch && heroWokeUp)
        {
            TestActions.LetGuardsCatch(true);
        }
    }

    private void SwitchSpeed()
    {
        SetSpeed(speed == NormalSpeed ? FastSpeed : NormalSpeed);
    }

    private void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        Time.timeScale = newSpeed;
    }

    /// <summary>The hero waits on his mattress while the clock runs fast, until the guard is about to leave for the cell.</summary>
    private void SkipToCellCheck()
    {
        cellCheckComing = TestActions.FindEvent(CellCheckEvent);
        if (cellCheckComing == null)
        {
            return;
        }
        // The rule itself has to work, or there is nothing to see.
        guardsCanCatch = true;
        TestActions.LetGuardsCatch(true);
        actions.GoToMattress();
        cellCheckComing.Subscribe(StopSkipping);
        note = "   waiting for the cell check";
        SetSpeed(SkipSpeed);
    }

    private void StopSkipping()
    {
        if (cellCheckComing != null)
        {
            cellCheckComing.Unsubscribe(StopSkipping);
            cellCheckComing = null;
            note = "";
            SetSpeed(NormalSpeed);
        }
    }

    private static void OpenScene(int scene)
    {
        // The note makes the first scene start right in the tutorial, with no menu and no film. A level has neither, and clears it.
        RestartNote.Leave();
        SceneManager.LoadScene(scene);
    }

    // ---------------------------------------------------------------- building the screen

    private void BuildScreen()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = TopLayer;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ScreenSize;

        corner = AddText(transform, TextAnchor.LowerLeft);
        corner.color = CornerColor;

        panel = new GameObject("Panel", typeof(Image));
        panel.transform.SetParent(transform, false);
        panel.GetComponent<Image>().color = PanelColor;
        RectTransform place = panel.GetComponent<RectTransform>();
        // On the left side, from the top of the screen to its bottom.
        place.anchorMin = Vector2.zero;
        place.anchorMax = Vector2.up;
        place.pivot = Vector2.zero;
        place.sizeDelta = new Vector2(PanelWidth, 0f);
        list = AddText(panel.transform, TextAnchor.UpperLeft);
        panel.SetActive(false);
    }

    private static Text AddText(Transform parent, TextAnchor side)
    {
        var holder = new GameObject("Words", typeof(Text));
        holder.transform.SetParent(parent, false);
        RectTransform place = holder.GetComponent<RectTransform>();
        place.anchorMin = Vector2.zero;
        place.anchorMax = Vector2.one;
        place.offsetMin = Vector2.one * PanelMargin;
        place.offsetMax = Vector2.one * -PanelMargin;
        Text text = holder.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>(FontName);
        text.fontSize = FontSize;
        text.alignment = side;
        text.raycastTarget = false;
        // A long list still shows all its lines: the words get smaller instead of being cut.
        text.resizeTextForBestFit = true;
        text.resizeTextMaxSize = FontSize;
        return text;
    }
}
