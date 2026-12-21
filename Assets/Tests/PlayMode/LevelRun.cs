using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One run of the tutorial's bot, from loading the scene to the end of the day.
/// It sets up the fast clock, the fake keyboard and mouse, the recorder and the bot, calls the bot every frame,
/// and stops when the level is won, the day is lost, or the time limit passes. The numbers of the run are in Result.
/// </summary>
public class LevelRun
{
    // Frames to wait after asking for a scene, until its objects are there.
    private const int FramesToLoad = 2;

    // The eyes need about six seconds to open. If the hero is not awake after this many, something is broken.
    private const float WakeUpLimitSeconds = 30f;

    // After the end of the day the run watches this long, in seconds. Shorter than the time after which the game loads the next scene.
    private const float SecondsAfterTheEnd = 5f;

    private const string EmptySceneName = "After the Run";

    private readonly FastClock clock = new FastClock();
    private FakeInput input;
    private RunRecorder recorder;
    private IBot bot;

    /// <summary>The numbers of the run. Filled while it plays, and final when Play has ended.</summary>
    public RunResult Result { get; } = new RunResult();

    /// <summary>
    /// Plays the tutorial with the tutorial bot. It leaves the note that "restart" in the pause menu leaves,
    /// so the game skips the menu and the opening film.
    /// </summary>
    public IEnumerator PlayTutorial(float limitSeconds)
    {
        RestartNote.Leave();
        Result.Level = GameFiles.TutorialScene;
        yield return Run(GameFiles.TutorialScene, GameFiles.TutorialLayout(), limitSeconds, world => new TutorialBot(world, input));
    }

    private IEnumerator Run(string sceneName, LevelLayout layout, float limitSeconds, System.Func<LevelWorld, IBot> makeBot)
    {
        clock.Start();
        input = new FakeInput();
        SceneManager.LoadScene(sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }

        var world = new LevelWorld(layout);
        bot = makeBot(world);
        Result.Bot = bot.Name;
        recorder = new RunRecorder(world, Result);

        float wakeUpLimit = Time.time + WakeUpLimitSeconds;
        while (!recorder.HeroWokeUp && Time.time < wakeUpLimit)
        {
            yield return null;
        }
        float playUntil = Time.time + limitSeconds;
        while (!Result.IsOver && Time.time < playUntil)
        {
            bot.Tick();
            recorder.Tick();
            yield return null;
        }
        Result.BlockedSeconds = bot.Body.SecondsBlocked;
        if (Result.IsOver)
        {
            // The day is over. The run watches a little longer: nothing may happen to the hero after the end.
            float watchUntil = Time.time + SecondsAfterTheEnd;
            while (Time.time < watchUntil)
            {
                yield return null;
            }
        }
        CleanUp();
        yield return LeaveTheScene();
    }

    /// <summary>Gives back the clock and the input, and stops listening. Safe to call twice, so a test can call it when it fails.</summary>
    public void CleanUp()
    {
        if (bot != null)
        {
            bot.Dispose();
            bot = null;
        }
        if (recorder != null)
        {
            recorder.Dispose();
            recorder = null;
        }
        if (input != null)
        {
            input.Dispose();
            input = null;
        }
        clock.Stop();
    }

    /// <summary>Swaps the level for an empty scene, so nothing of the level runs on into the next test.</summary>
    private static IEnumerator LeaveTheScene()
    {
        Scene level = SceneManager.GetActiveScene();
        Scene empty = SceneManager.CreateScene(EmptySceneName + " " + Time.frameCount);
        SceneManager.SetActiveScene(empty);
        yield return SceneManager.UnloadSceneAsync(level);
    }
}
