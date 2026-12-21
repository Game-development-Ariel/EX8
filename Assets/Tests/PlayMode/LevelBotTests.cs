using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>
/// The regular play tests: bots play the real scenes through a fake keyboard and mouse, with the game's default numbers.
/// The bots learn the fixed routes of the guards, so they play the levels that have them. Day 23, whose guards think, is in NewDayTests.
/// They check that the game can be finished, that carelessness costs, and that the hope and the end of the day keep their rules.
/// </summary>
public class LevelBotTests
{
    // No test should need this long, in milliseconds of real time. A test that does is stuck.
    private const int TestLimitMilliseconds = 240000;

    // The most game seconds a bot gets for the tutorial.
    private const float TutorialLimitSeconds = 300f;

    // The most game seconds the smart bot gets for the medium and for the hard level.
    private const float LongLevelLimitSeconds = 600f;

    // The game seconds the simple bot gets. Its day ends long before, one way or the other.
    private const float SimpleLimitSeconds = 600f;

    // The run of the tests that play one run. The same seed for both bots means the same start.
    private const int Seed = 1;

    private LevelRun run;

    [TearDown]
    public void CleanUp()
    {
        // When a test fails in the middle of a run, the clock and the fake input still have to be given back.
        run?.CleanUp();
        run = null;
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator Tutorial_CanBeFinished()
    {
        run = new LevelRun();
        yield return run.PlayTutorial(TutorialLimitSeconds);

        Assert.IsTrue(run.Result.Won, "The tutorial bot should bring the water back to the mattress. " + run.Result);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator SmartBot_FinishesTheLongLevels_WithTheDefaultNumbers(
        [Values(GameFiles.Medium, GameFiles.Hard)] string level, [Values(0, 1, 2)] int seed)
    {
        run = new LevelRun();
        yield return run.Play(level, LevelRun.BotKind.Smart, null, seed, LongLevelLimitSeconds);

        UnityEngine.Debug.Log("Long level: " + run.Result);
        Assert.IsTrue(run.Result.Won, "A careful player should be able to finish the level. " + run.Result);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator SmartBot_IsCaughtLessOften_ThanTheSimpleBot()
    {
        yield return Play(GameFiles.Medium, LevelRun.BotKind.Simple, SimpleLimitSeconds);
        int simpleCatches = run.Result.Catches;
        yield return Play(GameFiles.Medium, LevelRun.BotKind.Smart, LongLevelLimitSeconds);
        int smartCatches = run.Result.Catches;

        Assert.Greater(simpleCatches, 0, "The simple bot walks into the light, so it should be caught.");
        Assert.Less(smartCatches, simpleCatches);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator Level_CanStillBeWon_AfterACatch()
    {
        yield return Play(GameFiles.Medium, LevelRun.BotKind.OneMistake, LongLevelLimitSeconds);

        Assert.GreaterOrEqual(run.Result.Catches, 1, "The bot should be caught once before it learns.");
        Assert.IsTrue(run.Result.Won, "A catch costs hope and sends the hero back, but the level should still be winnable. " + run.Result);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator Hope_StaysBetweenZeroAndTheCeiling([Values(LevelRun.BotKind.Simple, LevelRun.BotKind.Smart)] LevelRun.BotKind bot)
    {
        // The simple bot is caught again and again and loses hope, and the smart bot gains hope from every task: both ends are tried.
        yield return Play(GameFiles.Medium, bot, SimpleLimitSeconds);

        Assert.GreaterOrEqual(run.Result.LowestHope, 0);
        Assert.LessOrEqual(run.Result.HighestHope, GameFiles.Level(GameFiles.Medium).hopeCeiling);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator SimpleBot_LosesTheDay_AndNothingHappensAfterTheEnd()
    {
        // A careless bot can be lucky with a camera and win. On the last night it can't:
        // three guards, two cameras, and a cell check every minute that finds the mattress empty.
        yield return Play(GameFiles.Hard, LevelRun.BotKind.Simple, SimpleLimitSeconds);

        Assert.IsTrue(run.Result.DayLost, "A bot that ignores the guards should lose the day. " + run.Result);
        Assert.IsFalse(run.Result.Won, "A lost day can't be won.");
        Assert.AreEqual(0, run.Result.EventsAfterTheEnd, "No catch, win or second loss after the day was lost.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AfterAWin_TheHeroIsNotCaught_AndTheDayIsNotLost()
    {
        yield return Play(GameFiles.Medium, LevelRun.BotKind.Smart, LongLevelLimitSeconds);

        Assert.IsTrue(run.Result.Won);
        Assert.IsFalse(run.Result.DayLost);
        Assert.AreEqual(0, run.Result.EventsAfterTheEnd, "No catch, loss or second win after the day was won.");
    }

    private IEnumerator Play(string level, LevelRun.BotKind bot, float limitSeconds)
    {
        run?.CleanUp();
        run = new LevelRun();
        yield return run.Play(level, bot, null, Seed, limitSeconds);
    }
}
