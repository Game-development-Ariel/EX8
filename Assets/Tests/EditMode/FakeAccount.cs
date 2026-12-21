using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// A small cloud in the computer's memory, for the tests. It keeps every save as text, like the real one,
/// so a change in the game after a save doesn't change what was saved. It can also lose its connection, or answer slowly.
/// </summary>
public class FakeAccount : IPlayerAccount
{
    private readonly Dictionary<string, string> saves = new Dictionary<string, string>();
    private string current;

    public bool IsConnected { get; set; } = true;
    public bool CanLoad { get; set; } = true;
    public int SavesSent { get; private set; }

    /// <summary>When it is set, a save arrives only when this task is finished.</summary>
    public Task Delay { get; set; } = Task.CompletedTask;

    public Task<EntryResult> SignUp(string playerName)
    {
        if (!IsConnected)
        {
            return Task.FromResult(EntryResult.NoConnection);
        }
        if (saves.ContainsKey(playerName))
        {
            return Task.FromResult(EntryResult.NameTaken);
        }
        saves[playerName] = null;
        current = playerName;
        return Task.FromResult(EntryResult.Entered);
    }

    public Task<EntryResult> SignIn(string playerName)
    {
        if (!IsConnected)
        {
            return Task.FromResult(EntryResult.NoConnection);
        }
        if (!saves.ContainsKey(playerName))
        {
            return Task.FromResult(EntryResult.NameUnknown);
        }
        current = playerName;
        return Task.FromResult(EntryResult.Entered);
    }

    public void SignOut()
    {
        current = null;
    }

    public async Task<bool> Save(PlayerSave save)
    {
        string text = JsonUtility.ToJson(save);
        SavesSent++;
        await Delay;
        if (!IsConnected || current == null)
        {
            return false;
        }
        saves[current] = text;
        return true;
    }

    public Task<(bool Worked, PlayerSave Save)> Load()
    {
        if (!IsConnected || !CanLoad)
        {
            return Task.FromResult((false, (PlayerSave)null));
        }
        string text = saves[current];
        return Task.FromResult((true, text == null ? null : JsonUtility.FromJson<PlayerSave>(text)));
    }
}
