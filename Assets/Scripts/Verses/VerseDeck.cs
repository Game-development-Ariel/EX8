using System.Collections.Generic;

/// <summary>
/// The order of the verses, like a deck of cards: it is shuffled, and every verse comes once before any of them comes again.
/// </summary>
public class VerseDeck
{
    private static VerseDeck shared;

    private readonly System.Random random;
    private readonly List<int> left = new List<int>();

    public VerseDeck(System.Random random)
    {
        this.random = random;
    }

    /// <summary>The deck of this game. It goes on from day to day, so a new day doesn't repeat the verses of the one before.</summary>
    public static VerseDeck Shared => shared ??= new VerseDeck(new System.Random());

    /// <summary>The number of the next verse, from 0 to count - 1.</summary>
    public int Next(int count)
    {
        if (left.Count == 0)
        {
            for (int i = 0; i < count; i++)
            {
                left.Add(i);
            }
        }
        int place = random.Next(left.Count);
        int verse = left[place];
        left.RemoveAt(place);
        return verse;
    }
}
