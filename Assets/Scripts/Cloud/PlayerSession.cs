using System.Threading.Tasks;

/// <summary>
/// Who is playing now, and his save. It lives longer than a scene, so the menu signs the player in
/// and every stage after it writes to the same save. A guest plays the same game, and nothing of his is saved.
/// </summary>
public class PlayerSession
{
    private readonly IPlayerAccount account;
    private bool saveIsNeeded;
    private Task saving = Task.CompletedTask;

    public PlayerSession(IPlayerAccount account)
    {
        this.account = account;
    }

    /// <summary>The session of the game. One for all the scenes.</summary>
    public static PlayerSession Current { get; } = new PlayerSession(new UnityAccount());

    public bool IsSignedIn { get; private set; }

    /// <summary>True after the player signed in or chose to play as a guest, so the menu doesn't ask again.</summary>
    public bool HasStarted { get; private set; }

    public PlayerSave Save { get; private set; } = new PlayerSave();

    /// <summary>Makes a new player, with an empty save in the cloud.</summary>
    public async Task<EntryResult> SignUp(string playerName)
    {
        EntryResult result = await account.SignUp(playerName);
        if (result == EntryResult.Entered)
        {
            Enter(new PlayerSave { playerName = playerName });
            await SaveProgress();
        }
        return result;
    }

    /// <summary>
    /// Enters as a player who played before, and reads his save.
    /// If the save can't be read he does not enter: an empty save would be written over the real one.
    /// </summary>
    public async Task<EntryResult> SignIn(string playerName)
    {
        EntryResult result = await account.SignIn(playerName);
        if (result != EntryResult.Entered)
        {
            return result;
        }
        (bool worked, PlayerSave save) = await account.Load();
        if (!worked)
        {
            account.SignOut();
            return EntryResult.NoConnection;
        }
        Enter(save ?? new PlayerSave { playerName = playerName });
        return EntryResult.Entered;
    }

    public void PlayAsGuest()
    {
        Save = new PlayerSave();
        IsSignedIn = false;
        HasStarted = true;
    }

    /// <summary>Leaves the player, after the save that is on its way has arrived.</summary>
    public async Task Leave()
    {
        await saving;
        if (IsSignedIn)
        {
            account.SignOut();
        }
        Save = new PlayerSave();
        IsSignedIn = false;
        HasStarted = false;
    }

    /// <summary>
    /// Sends the save to the cloud. Only one save is on its way at a time: a change that comes meanwhile is sent right after it,
    /// so an old save never arrives after a new one. If it fails, the next save sends everything.
    /// </summary>
    public Task SaveProgress()
    {
        if (!IsSignedIn)
        {
            return Task.CompletedTask;
        }
        saveIsNeeded = true;
        if (saving.IsCompleted)
        {
            saving = SendUntilUpToDate();
        }
        return saving;
    }

    private async Task SendUntilUpToDate()
    {
        bool worked = true;
        while (saveIsNeeded && worked)
        {
            saveIsNeeded = false;
            worked = await account.Save(Save);
        }
    }

    private void Enter(PlayerSave save)
    {
        Save = save;
        IsSignedIn = true;
        HasStarted = true;
    }
}
