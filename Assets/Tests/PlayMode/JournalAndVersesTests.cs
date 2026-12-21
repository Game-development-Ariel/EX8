using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Tests of the journal and of the verses in the real scene of day 23: both stop the time, the journal holds all the tasks,
/// and a verse of a prayer goes into the stone and keeps the hope of whoever stands next to it.
/// </summary>
public class JournalAndVersesTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;
    private const int TestLimitMilliseconds = 120000;
    // The time of the game stands while a verse is shown, so these are seconds of the computer's clock.
    private const float VerseLimitSeconds = 30f;
    private const float PauseSeconds = 1f;
    // Long enough for the hope to fall by a few points.
    private const float SecondsOfHope = 60f;
    private const float FarFromTheVerse = 6f;
    private const int HopeLost = 30;

    private readonly FastClock clock = new FastClock();
    private FakeInput input;
    private FirstPersonMovement hero;
    private VerseSight verses;
    private VerseWall wall;
    private JournalView journal;

    [UnitySetUp]
    public IEnumerator WakeUp()
    {
        RestartNote.Clear();
        PlayerSession.Current.PlayAsGuest();
        clock.Start();
        SceneManager.LoadScene(GameFiles.Level(GameFiles.Easy).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        hero = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => hero.enabled || Time.time > limit);
        verses = Object.FindAnyObjectByType<VerseSight>();
        wall = Object.FindAnyObjectByType<VerseWall>();
        journal = Object.FindAnyObjectByType<JournalView>();
        input = new FakeInput();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        input.Dispose();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After Journal " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
        clock.Stop();
        Assert.IsFalse(GameTime.IsStopped, "A scene that ended doesn't hold the time.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheJournalStopsTheTimeAndHoldsEveryTask()
    {
        yield return Press(Key.J);
        Assert.IsTrue(journal.IsOpen);
        Assert.IsTrue(GameTime.IsStopped);
        LevelTasks tasks = Object.FindAnyObjectByType<LevelTasks>();
        Assert.AreEqual(tasks.Tasks.Length, Object.FindObjectsByType<JournalEntry>(FindObjectsSortMode.None).Length);

        yield return Press(Key.J);
        Assert.IsFalse(journal.IsOpen);
        Assert.IsFalse(GameTime.IsStopped);
        Assert.IsEmpty(Object.FindObjectsByType<JournalEntry>(FindObjectsSortMode.None), "The tasks are only in the journal.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator APrayerStopsTheTimeAndItsVerseStaysInTheStone()
    {
        Hope hope = hero.GetComponent<Hope>();
        hope.Lose(HopeLost);
        int before = hope.Current;
        hero.GetComponent<Prayer>().Pray();
        Assert.IsTrue(verses.IsShowing);
        Assert.IsTrue(GameTime.IsStopped);
        Assert.Greater(hope.Current, before);

        yield return Press(Key.J);
        Assert.IsFalse(journal.IsOpen, "The journal waits for the end of the verse.");

        yield return WaitForTheVerse();
        Assert.IsFalse(verses.IsShowing);
        Assert.IsFalse(GameTime.IsStopped);
        Assert.AreEqual(1, wall.Count);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator NextToAVerseInTheStoneTheHopeDoesNotFall()
    {
        Hope hope = hero.GetComponent<Hope>();
        verses.ShowNext();
        yield return WaitForTheVerse();
        Transform stone = GameObject.Find("Verse in the Stone").transform;
        PutHero(stone.position - stone.forward);
        yield return null;
        Assert.IsTrue(wall.HoldsHim);
        int before = hope.Current;
        yield return new WaitForSeconds(SecondsOfHope);
        Assert.AreEqual(before, hope.Current);

        PutHero(stone.position - stone.forward * FarFromTheVerse);
        yield return null;
        Assert.IsFalse(wall.HoldsHim);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator PauseInTheMiddleOfAVerseWaitsWithIt()
    {
        verses.ShowNext();
        PauseMenu pause = Object.FindAnyObjectByType<PauseMenu>();
        yield return Press(Key.Escape);
        Assert.IsTrue(pause.IsOpen);
        yield return new WaitForSecondsRealtime(PauseSeconds);
        yield return Press(Key.Escape);
        Assert.IsFalse(pause.IsOpen);
        Assert.IsTrue(verses.IsShowing);
        Assert.IsTrue(GameTime.IsStopped, "The verse still holds the time.");
        yield return WaitForTheVerse();
        Assert.IsFalse(GameTime.IsStopped);
    }

    // ---------------------------------------------------------------- helpers

    private IEnumerator Press(Key key)
    {
        input.Hold(key);
        yield return null;
        yield return null;
        input.Hold();
        yield return null;
        yield return null;
    }

    private IEnumerator WaitForTheVerse()
    {
        float limit = Time.realtimeSinceStartup + VerseLimitSeconds;
        yield return new WaitUntil(() => !verses.IsShowing || Time.realtimeSinceStartup > limit);
    }

    private void PutHero(Vector3 place)
    {
        // A body that is on would pull him back.
        CharacterController body = hero.GetComponent<CharacterController>();
        body.enabled = false;
        hero.transform.position = new Vector3(place.x, hero.transform.position.y, place.z);
        body.enabled = true;
    }
}
