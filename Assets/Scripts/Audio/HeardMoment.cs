/// <summary>What happens to the hero right now, as far as the sound cares. HeroEars fills it, and the pure rules of the sound read it.</summary>
public struct HeardMoment
{
    /// <summary>How much danger there is, from 0 to 1.</summary>
    public float Danger;

    /// <summary>Somebody runs after him, or runs to search his cell.</summary>
    public bool IsChased;

    public bool IsPraying;

    /// <summary>A verse is in the air.</summary>
    public bool HasVerse;

    /// <summary>He was caught, and the blows are heard.</summary>
    public bool IsBeaten;

    /// <summary>He reads the journal, so the world is far away.</summary>
    public bool IsReading;

    /// <summary>His hope is almost gone.</summary>
    public bool IsInDespair;

    public bool PowerIsOut;

    /// <summary>The day was won, and nothing is played after it.</summary>
    public bool DayIsOver;

    /// <summary>The words are the leading voice: a prayer or a verse. Everything else steps back.</summary>
    public bool HasWords => IsPraying || HasVerse;

    /// <summary>True when all the music is gone: under the blows, and after the end.</summary>
    public bool IsSilent => IsBeaten || (DayIsOver && !HasVerse);
}
