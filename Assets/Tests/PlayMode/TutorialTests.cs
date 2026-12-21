using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>A bot plays the real tutorial through a fake keyboard and mouse, step by step, until the water is back at the mattress.</summary>
public class TutorialTests
{
    // No test should need this long, in milliseconds of real time. A test that does is stuck.
    private const int TestLimitMilliseconds = 240000;

    // The most game seconds the bot gets.
    private const float LimitSeconds = 300f;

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
        yield return run.PlayTutorial(LimitSeconds);

        Assert.IsTrue(run.Result.Won, "The tutorial bot should bring the water back to the mattress. " + run.Result);
    }
}
