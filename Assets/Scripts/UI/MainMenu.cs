using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The main menu: the first thing the player sees. "Begin" fades the menu out and raises GameStarted, which starts the opening film.
/// Before it, the login page asks who is playing, once. A player who finished a stage also gets "Continue", which opens the next one.
/// "How to play" opens a small page with the keys. The buttons work with the mouse, and with the arrow keys and Enter.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Raised when the player chose to begin. The opening film waits for it")]
    [SerializeField] private GameEvent gameStarted;

    [Tooltip("Fades the whole menu, and stops its buttons from being pressed while it fades")]
    [SerializeField] private CanvasGroup menu;

    [Header("The first page")]
    [SerializeField] private GameObject firstPage;
    [SerializeField] private Button beginButton;
    [SerializeField] private Button howToPlayButton;

    [Tooltip("Opens the first level the player did not finish yet. Hidden when there is nothing to continue")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Text continueWords;

    [Tooltip("Shows who is playing, and goes back to the login page")]
    [SerializeField] private Button changePlayerButton;
    [SerializeField] private Text changePlayerWords;

    [Tooltip("The levels after the tutorial, in the order they are played")]
    [SerializeField] private LevelSettings[] levels;

    [Header("The page that asks who is playing")]
    [SerializeField] private LoginPage loginPage;

    [Header("The page with the keys")]
    [SerializeField] private GameObject howToPlayPage;
    [SerializeField] private Button backButton;

    [Tooltip("Seconds the menu takes to fade out after Begin")]
    [SerializeField] private float fadeSeconds = 1.2f;

    private void OnEnable()
    {
        loginPage.Finished += ShowFirstPage;
        continueButton.onClick.AddListener(Continue);
        changePlayerButton.onClick.AddListener(ChangePlayer);
        beginButton.onClick.AddListener(Begin);
        howToPlayButton.onClick.AddListener(ShowHowToPlay);
        backButton.onClick.AddListener(ShowFirstPage);
    }

    private void OnDisable()
    {
        loginPage.Finished -= ShowFirstPage;
        continueButton.onClick.RemoveListener(Continue);
        changePlayerButton.onClick.RemoveListener(ChangePlayer);
        beginButton.onClick.RemoveListener(Begin);
        howToPlayButton.onClick.RemoveListener(ShowHowToPlay);
        backButton.onClick.RemoveListener(ShowFirstPage);
    }

    private void Start()
    {
        // After "play again" the mouse is still caught by the game from the last round, and a menu needs a free mouse.
        Cursor.lockState = CursorLockMode.None;
        if (PlayerSession.Current.HasStarted)
        {
            ShowFirstPage();
        }
        else
        {
            ShowLoginPage();
        }

        // "Restart" in the pause window asked to start right in the stage: the menu steps aside at once.
        if (RestartNote.IsLeft)
        {
            gameObject.SetActive(false);
            gameStarted.Raise();
        }
    }

    private void ShowLoginPage()
    {
        firstPage.SetActive(false);
        howToPlayPage.SetActive(false);
        loginPage.gameObject.SetActive(true);
    }

    private void ShowFirstPage()
    {
        PlayerSession session = PlayerSession.Current;
        loginPage.gameObject.SetActive(false);
        firstPage.SetActive(true);
        howToPlayPage.SetActive(false);
        changePlayerWords.text = session.IsSignedIn ? $"{session.Save.playerName}   (change player)" : "Sign in to save";

        LevelSettings next = NextLevel(session.Save.stagesDone);
        continueButton.gameObject.SetActive(next != null);
        if (next != null)
        {
            continueWords.text = "Continue:  " + next.menuLabel;
        }
        Select(next != null ? continueButton : beginButton);
    }

    /// <summary>The level that comes after the stages that were finished. Null for a new player, and after the last level.</summary>
    private LevelSettings NextLevel(int stagesDone)
    {
        // The tutorial is the first stage and has no level asset, so after one finished stage comes the level in place 0.
        int place = stagesDone - 1;
        return place >= 0 && place < levels.Length ? levels[place] : null;
    }

    private void Continue()
    {
        SceneManager.LoadScene(NextLevel(PlayerSession.Current.Save.stagesDone).sceneName);
    }

    private async void ChangePlayer()
    {
        changePlayerButton.interactable = false; // One press is enough while the last save is on its way.
        await PlayerSession.Current.Leave();
        if (this == null)
        {
            return; // The player already opened a level.
        }
        changePlayerButton.interactable = true;
        ShowLoginPage();
    }

    private void ShowHowToPlay()
    {
        firstPage.SetActive(false);
        howToPlayPage.SetActive(true);
        Select(backButton);
    }

    /// <summary>Marks a button as the chosen one, so Enter presses it and the arrow keys move from it.</summary>
    private static void Select(Button button)
    {
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void Begin()
    {
        StartCoroutine(FadeOutAndStart());
    }

    private IEnumerator FadeOutAndStart()
    {
        menu.interactable = false; // A second press during the fade does nothing.
        for (float passed = 0f; passed < fadeSeconds; passed += Time.deltaTime)
        {
            menu.alpha = 1f - passed / fadeSeconds;
            yield return null;
        }
        gameObject.SetActive(false);
        gameStarted.Raise();
    }
}
