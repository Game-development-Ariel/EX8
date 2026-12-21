using UnityEngine;

/// <summary>
/// One note that survives reloading the scene: why the day was lost. DayEnd leaves it, and the first words of the new try are this note
/// and not the opening of the day. It is read once. Kept in PlayerPrefs, like RestartNote.
/// </summary>
public static class DayNote
{
    // The name the note is saved under.
    private const string Key = "WhyTheDayWasLost";

    public static void Leave(string words)
    {
        PlayerPrefs.SetString(Key, words);
    }

    /// <summary>Returns the note and takes it away. Empty when there is none.</summary>
    public static string Take()
    {
        string words = PlayerPrefs.GetString(Key, "");
        PlayerPrefs.DeleteKey(Key);
        return words;
    }
}
