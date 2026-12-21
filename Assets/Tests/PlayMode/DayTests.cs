using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// The start and the end of a test that lives a day of the new map in its real scene: it opens the scene, waits until the hero is awake,
/// gives the test a walker and the guards, and counts the catches and the wins.
/// </summary>
public abstract class DayTests
{
    protected const float WakeUpLimitSeconds = 30f;
    protected const int TestLimitMilliseconds = 240000;
    private const int FramesToLoad = 2;

    private readonly FastClock clock = new FastClock();
    private FakeInput input;

    protected LevelLayout Layout { get; private set; }
    protected DayWalker Walker { get; private set; }
    protected GuardTeam Team { get; private set; }
    protected int Catches { get; private set; }
    protected int Wins { get; private set; }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        GameFiles.Event(GameFiles.PlayerCaught).Unsubscribe(CountCatch);
        GameFiles.Event(GameFiles.LevelWon).Unsubscribe(CountWin);
        input.Dispose();
        clock.Stop();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After the Day " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    protected IEnumerator WakeUpIn(string level)
    {
        RestartNote.Clear();
        PlayerSession.Current.PlayAsGuest();
        clock.Start();
        Layout = GameFiles.Level(level).layout;
        SceneManager.LoadScene(GameFiles.Level(level).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        input = new FakeInput();
        Walker = new DayWalker(input, Layout);
        Team = Object.FindAnyObjectByType<GuardTeam>();
        Catches = 0;
        Wins = 0;
        GameFiles.Event(GameFiles.PlayerCaught).Subscribe(CountCatch);
        GameFiles.Event(GameFiles.LevelWon).Subscribe(CountWin);
    }

    /// <summary>He does every task of the day, and the day has to end with a win and without a catch.</summary>
    protected IEnumerator PlayToTheEnd()
    {
        yield return Walker.PlayTheDay();

        Assert.IsEmpty(Walker.Problem);
        Assert.IsTrue(Walker.Tasks.AllDone);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => Wins > 0 || Time.time > limit);
        Assert.AreEqual(1, Wins, "The day ends at its last task.");
        Assert.AreEqual(0, Catches);
    }

    /// <summary>The guards and the cameras are turned off, for a test that is not about them.</summary>
    protected void BlindEveryone()
    {
        foreach (GuardVision eyes in Object.FindObjectsByType<GuardVision>(FindObjectsSortMode.None))
        {
            eyes.enabled = false;
        }
        foreach (GuardBrain guard in Team.Guards)
        {
            guard.enabled = false;
            // His body stays where it is, and shouldn't stand in the way.
            guard.GetComponent<Collider>().enabled = false;
        }
        Object.FindAnyObjectByType<WallWatch>().enabled = false;
    }

    protected IEnumerator WaitForCatch(float seconds)
    {
        float limit = Time.time + seconds;
        yield return new WaitUntil(() => Catches > 0 || Time.time > limit);
    }

    private void CountCatch()
    {
        Catches++;
    }

    private void CountWin()
    {
        Wins++;
    }
}
