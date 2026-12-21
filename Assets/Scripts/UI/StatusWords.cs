using UnityEngine;

/// <summary>Writes a line of the box of his body: the name of what it shows is bold and larger, and the rest is after it.</summary>
public static class StatusWords
{
    private const string Gap = "  ";

    // The size of the name, in pixels of the reference screen.
    private const int NameSize = 20;

    public static string Line(string name, string words)
    {
        return $"<b><size={NameSize}>{name}</size></b>{Gap}{words}";
    }

    /// <summary>A change with its color, to write before the words.</summary>
    public static string News(string change, Color color)
    {
        return $"<b><color=#{ColorUtility.ToHtmlStringRGB(color)}>{change}</color></b>{Gap}";
    }
}
