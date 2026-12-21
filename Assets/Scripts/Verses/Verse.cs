using System;
using System.Collections.Generic;

/// <summary>One verse in Hebrew, without vowel points, and where it is written.</summary>
[Serializable]
public class Verse
{
    // With fewer words than this a verse is one line, and with fewer than the second number it is two. A longer one is three.
    private const int WordsForTwoLines = 4;
    private const int WordsForThreeLines = 8;
    private const int MostLines = 3;
    private const char Space = ' ';
    // Half a word that sticks out is still nicer than a short line.
    private const float MostOfWord = 0.5f;

    public string text = "";
    public string source = "";

    public bool IsEmpty => string.IsNullOrEmpty(text);

    public int WordCount => text.Split(Space).Length;

    /// <summary>The words in one to three lines of about the same length.</summary>
    public List<string> Lines()
    {
        string[] words = text.Split(Space);
        int linesLeft = words.Length < WordsForTwoLines ? 1 : words.Length < WordsForThreeLines ? MostLines - 1 : MostLines;
        int lettersLeft = text.Length;
        var lines = new List<string>();
        int next = 0;
        while (linesLeft > 0)
        {
            string line = words[next++];
            // Every line that is still to come needs a word. The last line takes all that is left.
            while (next <= words.Length - linesLeft && (linesLeft == 1 || HasRoomFor(words[next], line, lettersLeft / linesLeft)))
            {
                line += Space + words[next++];
            }
            lines.Add(line);
            lettersLeft -= line.Length + 1;
            linesLeft--;
        }
        return lines;
    }

    /// <summary>A word joins the line when most of it fits in a fair share of the letters.</summary>
    private static bool HasRoomFor(string word, string line, int share)
    {
        return line.Length + word.Length * MostOfWord < share;
    }
}
