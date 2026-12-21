using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using Unity.Services.Core;
using UnityEngine;

/// <summary>
/// The players and their saves in Unity Cloud: the Authentication service keeps the names, and Cloud Save keeps the data.
/// This is the only script that knows Unity Cloud. Every error of the cloud is turned here into a simple answer.
/// Based on the course's example: https://github.com/gamedev-at-ariel/test-cloud-save (scene 3).
/// </summary>
public class UnityAccount : IPlayerAccount
{
    // The name the save is kept under in Cloud Save, in the data of every player.
    private const string SaveKey = "progress";

    // The player types only a name, and this one password goes with every name, as the assignment allows.
    // It is not a secret: whoever knows a player's name can enter as him. So nothing private may be saved.
    private const string SharedPassword = "Tunnel-Light-738";

    public async Task<EntryResult> SignUp(string playerName)
    {
        try
        {
            await GetReady();
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(playerName, SharedPassword);
            return EntryResult.Entered;
        }
        catch (RequestFailedException error) when (error.ErrorCode == AuthenticationErrorCodes.AccountAlreadyLinked)
        {
            return EntryResult.NameTaken;
        }
        catch (Exception error) when (IsFromTheCloud(error))
        {
            Report("sign up", error);
            return EntryResult.NoConnection;
        }
    }

    public async Task<EntryResult> SignIn(string playerName)
    {
        try
        {
            await GetReady();
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(playerName, SharedPassword);
            return EntryResult.Entered;
        }
        catch (RequestFailedException error) when (!IsConnectionProblem(error.ErrorCode))
        {
            // The password is always right, so when the cloud says no, the name does not exist.
            Report("sign in", error);
            return EntryResult.NameUnknown;
        }
        catch (Exception error) when (IsFromTheCloud(error))
        {
            Report("sign in", error);
            return EntryResult.NoConnection;
        }
    }

    public void SignOut()
    {
        if (UnityServices.State == ServicesInitializationState.Initialized)
        {
            // True also forgets the player on this computer, so the next one starts clean.
            AuthenticationService.Instance.SignOut(true);
        }
    }

    public async Task<bool> Save(PlayerSave save)
    {
        try
        {
            await CloudSaveService.Instance.Data.Player.SaveAsync(new Dictionary<string, object> { { SaveKey, save } });
            return true;
        }
        catch (Exception error) when (IsFromTheCloud(error))
        {
            Report("save", error);
            return false;
        }
    }

    public async Task<(bool Worked, PlayerSave Save)> Load()
    {
        try
        {
            Dictionary<string, Item> data = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> { SaveKey });
            PlayerSave save = data.TryGetValue(SaveKey, out Item item)
                ? JsonUtility.FromJson<PlayerSave>(item.Value.GetAsString())
                : null;
            return (true, save);
        }
        catch (Exception error) when (IsFromTheCloud(error))
        {
            Report("load", error);
            return (false, null);
        }
    }

    /// <summary>Starts Unity's services on the first use, and leaves the player of before, if there is one.</summary>
    private async Task GetReady()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }
        SignOut();
    }

    // The two families of errors that the cloud packages throw. Any other error is a bug of ours, and should be seen.
    private static bool IsFromTheCloud(Exception error)
    {
        return error is RequestFailedException || error is ServicesInitializationException;
    }

    private static bool IsConnectionProblem(int errorCode)
    {
        return errorCode == CommonErrorCodes.TransportError
            || errorCode == CommonErrorCodes.Timeout
            || errorCode == CommonErrorCodes.ServiceUnavailable
            || errorCode == CommonErrorCodes.TooManyRequests;
    }

    private static void Report(string action, Exception error)
    {
        Debug.LogWarning($"Unity Cloud, {action}: {error.Message}");
    }
}
