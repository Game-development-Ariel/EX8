using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The window that opens with Escape: the game stops, and the player can change the quick settings,
/// restart the stage, or leave to the main menu. Escape again (or Resume) closes it.
/// In a browser the first Escape only frees the mouse and never reaches the game, so the window also opens
/// whenever the mouse stops being caught.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameSettings settings;

    [Tooltip("The window itself. It is hidden while the game runs")]
    [SerializeField] private GameObject window;

    [Tooltip("The main menu. While it is showing there is nothing to pause. Empty in a level, which has no menu of its own")]
    [SerializeField] private GameObject mainMenu;

    [Tooltip("The hero's journal. While it is open, Escape closes it and doesn't open the window. Empty in the tutorial")]
    [SerializeField] private JournalView journal;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Quick settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider mouseSpeedSlider;
    [SerializeField] private Slider brightnessSlider;

    [Tooltip("Opens and closes the window. Escape and P by default")]
    [SerializeField] private InputAction pauseAction = new InputAction(type: InputActionType.Button);

    private bool mouseWasCaught;

    /// <summary>True while the window is open.</summary>
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (pauseAction.bindings.Count == 0)
        {
            pauseAction.AddBinding(DefaultKeys.Escape);
            pauseAction.AddBinding(DefaultKeys.Pause);
            pauseAction.AddBinding(DefaultKeys.PadPause);
        }
        window.SetActive(false);
    }

    private void OnEnable()
    {
        pauseAction.Enable();
        resumeButton.onClick.AddListener(Close);
        restartButton.onClick.AddListener(RestartStage);
        mainMenuButton.onClick.AddListener(LeaveToMainMenu);
        volumeSlider.onValueChanged.AddListener(settings.SetVolume);
        mouseSpeedSlider.onValueChanged.AddListener(settings.SetMouseSpeed);
        brightnessSlider.onValueChanged.AddListener(settings.SetBrightness);
    }

    private void OnDisable()
    {
        pauseAction.Disable();
        resumeButton.onClick.RemoveListener(Close);
        restartButton.onClick.RemoveListener(RestartStage);
        mainMenuButton.onClick.RemoveListener(LeaveToMainMenu);
        volumeSlider.onValueChanged.RemoveListener(settings.SetVolume);
        mouseSpeedSlider.onValueChanged.RemoveListener(settings.SetMouseSpeed);
        brightnessSlider.onValueChanged.RemoveListener(settings.SetBrightness);
    }

    private void Start()
    {
        // The sliders start at what the player chose last time.
        volumeSlider.SetValueWithoutNotify(settings.Volume);
        mouseSpeedSlider.SetValueWithoutNotify(settings.MouseSpeed);
        brightnessSlider.SetValueWithoutNotify(settings.Brightness);
    }

    private void Update()
    {
        bool mouseIsCaught = Cursor.lockState == CursorLockMode.Locked;
        bool mouseJustFreed = mouseWasCaught && !mouseIsCaught;
        mouseWasCaught = mouseIsCaught;

        if (mainMenu != null && mainMenu.activeInHierarchy)
        {
            return;
        }
        if (journal != null && journal.IsOpen)
        {
            if (pauseAction.WasPressedThisFrame() || mouseJustFreed)
            {
                journal.Close();
            }
            return;
        }
        if (IsOpen && pauseAction.WasPressedThisFrame())
        {
            Close();
        }
        else if (!IsOpen && (pauseAction.WasPressedThisFrame() || mouseJustFreed))
        {
            Open();
        }
    }

    private void Open()
    {
        IsOpen = true;
        window.SetActive(true);
        GameTime.Stop(this);
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    private void Close()
    {
        IsOpen = false;
        window.SetActive(false);
        StartTimeAgain();
        // The click or key that closed the window is a user action, so the browser lets the game catch the mouse again.
        Cursor.lockState = CursorLockMode.Locked;
        // A browser may refuse to catch the mouse right now (then the next click catches it). The window must not take
        // that as "the mouse was just freed" and open again, so the mouse counts as free until it is really seen caught.
        mouseWasCaught = false;
    }

    private void RestartStage()
    {
        RestartNote.Leave();
        Load(SceneManager.GetActiveScene().buildIndex);
    }

    private void LeaveToMainMenu()
    {
        RestartNote.Clear();
        Load(SceneNumbers.MainMenu);
    }

    private void Load(int sceneIndex)
    {
        StartTimeAgain();
        SceneManager.LoadScene(sceneIndex);
    }

    private void StartTimeAgain()
    {
        GameTime.Go(this);
        AudioListener.pause = false;
    }
}
