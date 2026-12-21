/// <summary>
/// Which names Unity's accounts accept: 3 to 20 characters, English letters, digits and the signs . - _ @
/// The game checks the name before it asks the cloud, so the player gets a clear answer at once.
/// </summary>
public static class PlayerNameRules
{
    public const int ShortestName = 3;
    public const int LongestName = 20;

    private const string AllowedSigns = ".-_@";

    /// <summary>What is wrong with the name, in words for the player. Empty when the name is good.</summary>
    public static string Problem(string name)
    {
        if (name.Length < ShortestName || name.Length > LongestName)
        {
            return $"A name has {ShortestName} to {LongestName} characters.";
        }
        foreach (char letter in name)
        {
            if (!IsAllowed(letter))
            {
                return "Only English letters, digits and . - _ @, with no spaces.";
            }
        }
        return "";
    }

    private static bool IsAllowed(char letter)
    {
        bool isEnglish = (letter >= 'a' && letter <= 'z') || (letter >= 'A' && letter <= 'Z');
        bool isDigit = letter >= '0' && letter <= '9';
        return isEnglish || isDigit || AllowedSigns.IndexOf(letter) >= 0;
    }
}
