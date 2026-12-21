/// <summary>
/// The numbers of one run of a bot through a level. The recorder fills them, and the tests check them.
/// </summary>
public class RunResult
{
    public string Level = "";
    public string Bot = "";

    public bool Won;
    public bool DayLost;

    /// <summary>The game seconds from the moment the hero woke up until the level was won, the day was lost, or the run was stopped.</summary>
    public float Seconds;

    public int Catches;
    public int HopeAtStart;
    public int LowestHope;
    public int HighestHope;
    public int HopeAtEnd;

    /// <summary>How many times the hope fell to zero. The first time the last prayer saves the day, the second time the day is lost.</summary>
    public int TimesHopeRanOut;

    public int Prayers;
    public int TasksDone;
    public int MetersDug;
    public int PowerCuts;
    public int CellCheckWarnings;

    /// <summary>Seconds the lamp was lit.</summary>
    public float LampSeconds;

    /// <summary>The part of the lamp's battery that was left at the end, from 0 to 1.</summary>
    public float BatteryLeft;

    /// <summary>Seconds of digging without light, which is twice as slow.</summary>
    public float DarkDigSeconds;

    /// <summary>Seconds the bot pushed against something that did not move: a guard's back, a crate.</summary>
    public float BlockedSeconds;

    /// <summary>Catches, wins and lost days that the game raised after the day had already ended. Should always be 0.</summary>
    public int EventsAfterTheEnd;

    /// <summary>The run in one line, for the message of a test that failed.</summary>
    public override string ToString()
    {
        return $"{Level}, {Bot} bot: won {Won}, day lost {DayLost}, {Seconds:0} seconds, {Catches} catches, "
            + $"hope {HopeAtStart} at the start, {LowestHope} to {HighestHope}, {HopeAtEnd} at the end, {TasksDone} tasks, {Prayers} prayers";
    }

    /// <summary>True when the run ended by itself: the level was won or the day was lost.</summary>
    public bool IsOver => Won || DayLost;
}
