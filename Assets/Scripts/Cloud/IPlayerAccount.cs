using System.Threading.Tasks;

/// <summary>
/// The place where players and their saves are kept. In the game it is Unity Cloud (UnityAccount),
/// and in the tests it is a small fake one, so the tests need no internet.
/// </summary>
public interface IPlayerAccount
{
    /// <summary>Makes a new player with this name and enters as him.</summary>
    Task<EntryResult> SignUp(string playerName);

    /// <summary>Enters as a player that already exists.</summary>
    Task<EntryResult> SignIn(string playerName);

    void SignOut();

    /// <summary>Saves for the player who is signed in. False when it did not work.</summary>
    Task<bool> Save(PlayerSave save);

    /// <summary>
    /// Reads the save of the player who is signed in. Worked is false when the cloud did not answer.
    /// When it answered that nothing was saved yet, Worked is true and Save is null.
    /// </summary>
    Task<(bool Worked, PlayerSave Save)> Load();
}
