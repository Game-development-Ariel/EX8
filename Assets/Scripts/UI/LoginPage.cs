using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The page of the main menu that asks who is playing. The player types a name and chooses: a new player (sign up),
/// a player who was here before (sign in), or playing without saving. While the cloud is asked, the buttons wait.
/// </summary>
public class LoginPage : MonoBehaviour
{
    [SerializeField] private InputField nameField;
    [SerializeField] private Button signUpButton;
    [SerializeField] private Button signInButton;
    [SerializeField] private Button guestButton;

    [Tooltip("The line that tells the player what happens, or what went wrong")]
    [SerializeField] private Text message;

    /// <summary>Raised when it is known who plays, and the menu can go on.</summary>
    public event Action Finished;

    private void OnEnable()
    {
        signUpButton.onClick.AddListener(SignUp);
        signInButton.onClick.AddListener(SignIn);
        guestButton.onClick.AddListener(PlayAsGuest);
        message.text = "";
        SetWaiting(false);
        nameField.ActivateInputField();
    }

    private void OnDisable()
    {
        signUpButton.onClick.RemoveListener(SignUp);
        signInButton.onClick.RemoveListener(SignIn);
        guestButton.onClick.RemoveListener(PlayAsGuest);
    }

    private void SignUp()
    {
        Enter(PlayerSession.Current.SignUp);
    }

    private void SignIn()
    {
        Enter(PlayerSession.Current.SignIn);
    }

    private void PlayAsGuest()
    {
        PlayerSession.Current.PlayAsGuest();
        Finished?.Invoke();
    }

    private async void Enter(Func<string, Task<EntryResult>> way)
    {
        string playerName = nameField.text.Trim();
        string problem = PlayerNameRules.Problem(playerName);
        if (problem != "")
        {
            message.text = problem;
            return;
        }

        message.text = "One moment...";
        SetWaiting(true);
        EntryResult result = await way(playerName);
        if (this == null)
        {
            return; // The menu was closed while the cloud was answering.
        }
        SetWaiting(false);
        message.text = Words(result);
        if (result == EntryResult.Entered)
        {
            Finished?.Invoke();
        }
    }

    private void SetWaiting(bool waiting)
    {
        nameField.interactable = !waiting;
        signUpButton.interactable = !waiting;
        signInButton.interactable = !waiting;
        guestButton.interactable = !waiting;
    }

    private static string Words(EntryResult result)
    {
        switch (result)
        {
            case EntryResult.NameTaken:
                return "This name is taken. If it is yours, choose \"I played before\".";
            case EntryResult.NameUnknown:
                return "No player has this name. Check it, or choose \"New player\".";
            case EntryResult.NoConnection:
                return "The cloud does not answer. Try again, or play without saving.";
            default:
                return "";
        }
    }
}
