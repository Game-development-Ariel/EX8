using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Tests of the new day 23 in its real scene: the whole day can be played, the hidden way is crawled and covered,
/// and the guards who think live their day, catch whoever is outside, and look for whoever they lost.
/// </summary>
public class NewDayTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;
    private const int TestLimitMilliseconds = 240000;

    // A guard who stands this long with somewhere to go is stuck, in seconds.
    private const float StuckSeconds = 6f;
    private const float RoutineSeconds = 300f;
    private const int FewestPlacesVisited = 4;

    private const float CatchLimitSeconds = 25f;
    private const float CameraLimitSeconds = 60f;
    // Longer than the two holds of the blanket take.
    private const float BlanketSeconds = 2f;
    private const float NextToTheBlanket = 1f;
    private const float StandingEyes = 1.3f;
    private const float CrawlingEyes = 0.95f;
    private const float InFrontOfGuard = 2.5f;
    // Longer than a guard needs to be sure of what he sees.
    private const float LongLookSeconds = 3f;
    private static readonly Vector2Int MiddleOfTheHall = new Vector2Int(17, 14);

    private readonly FastClock clock = new FastClock();
    private LevelLayout layout;
    private FakeInput input;
    private DayWalker walker;
    private GuardTeam team;
    private int catches;
    private int wins;

    [UnitySetUp]
    public IEnumerator WakeUp()
    {
        RestartNote.Clear();
        PlayerSession.Current.PlayAsGuest();
        clock.Start();
        layout = GameFiles.Level(GameFiles.Easy).layout;
        SceneManager.LoadScene(GameFiles.Level(GameFiles.Easy).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        input = new FakeInput();
        walker = new DayWalker(input, layout);
        team = Object.FindAnyObjectByType<GuardTeam>();
        catches = 0;
        wins = 0;
        GameFiles.Event(GameFiles.PlayerCaught).Subscribe(CountCatch);
        GameFiles.Event(GameFiles.LevelWon).Subscribe(CountWin);
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        GameFiles.Event(GameFiles.PlayerCaught).Unsubscribe(CountCatch);
        GameFiles.Event(GameFiles.LevelWon).Unsubscribe(CountWin);
        input.Dispose();
        clock.Stop();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After New Day " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheWholeDayCanBePlayedByFollowingTheMarker()
    {
        BlindEveryone();
        yield return walker.PlayTheDay();

        Assert.IsEmpty(walker.Problem);
        Assert.IsTrue(walker.Tasks.AllDone);
        Assert.IsTrue(walker.Cell.HeroIsBehindTheWall, "The last task is behind the wall.");
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => wins > 0 || Time.time > limit);
        Assert.AreEqual(1, wins, "The day ends at its last task.");
        Assert.AreEqual(0, catches);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator HeCrawlsInTheShaftAndCoversItFromBothSides()
    {
        BlindEveryone();
        Interactable stones = GameObject.Find("Stones to Move").GetComponent<Interactable>();
        Assert.IsFalse(stones.enabled, "Bare hands don't move the stones.");
        Transform eyes = walker.Hero.GetComponentInChildren<Camera>().transform;
        yield return DoTheTasksUntil(stones);
        yield return walker.Use(stones);
        Assert.IsEmpty(walker.Problem);
        Assert.IsTrue(walker.Way.IsOpen);
        Assert.IsTrue(walker.Way.LeavesSign);

        yield return walker.WalkTo(walker.Way.SignPlace, NextToTheBlanket);
        yield return walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(walker.Way.IsCovered, "Q hangs the blanket from the cell.");
        Assert.IsFalse(walker.Way.LeavesSign);
        yield return walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(walker.Way.IsOpen, "And Q pushes it aside.");

        Vector2Int stonesTile = layout.FindAll(LevelLayout.Stones)[0];
        yield return walker.WalkTo(layout.TileCenter(stonesTile), 0.3f);
        yield return new WaitForSeconds(1f);
        Assert.IsEmpty(walker.Problem);
        Assert.IsTrue(walker.Cell.HeroIsBehindTheWall);
        Assert.Less(eyes.position.y, CrawlingEyes, "He crawls.");
        yield return walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(walker.Way.IsCovered, "Q closes it behind him, from inside.");

        // The last tile is far from the shaft. Next to it he is still bent.
        List<Vector2Int> otherSide = layout.FindAll(LevelLayout.CollapsedFloor);
        yield return walker.WalkTo(layout.TileCenter(otherSide[otherSide.Count - 1]), 0.3f);
        yield return new WaitForSeconds(1f);
        Assert.IsEmpty(walker.Problem);
        Assert.Greater(eyes.position.y, StandingEyes, "He stands up on the other side.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheGuardsLiveTheirDayAndNobodyGetsStuck()
    {
        var visited = new Dictionary<GuardBrain, HashSet<GuardActivity>>();
        var lastPlace = new Dictionary<GuardBrain, Vector3>();
        var secondsStill = new Dictionary<GuardBrain, float>();
        foreach (GuardBrain guard in team.Guards)
        {
            visited[guard] = new HashSet<GuardActivity>();
            lastPlace[guard] = guard.transform.position;
            secondsStill[guard] = 0f;
        }
        float end = Time.time + RoutineSeconds;
        while (Time.time < end)
        {
            yield return null;
            foreach (GuardBrain guard in team.Guards)
            {
                Vector3 place = guard.transform.position;
                Assert.IsTrue(team.Map.CanWalk(layout.TileAt(place)), $"{guard.name} is inside {layout.TileAt(place)}.");
                bool isStill = guard.Motor.HasWay && Vector3.Distance(place, lastPlace[guard]) < Mathf.Epsilon;
                secondsStill[guard] = isStill ? secondsStill[guard] + Time.deltaTime : 0f;
                Assert.Less(secondsStill[guard], StuckSeconds, $"{guard.name} is stuck at {place}.");
                lastPlace[guard] = place;
                if (guard.Activity != null)
                {
                    visited[guard].Add(guard.Activity);
                }
            }
        }
        foreach (GuardBrain guard in team.Guards)
        {
            Assert.GreaterOrEqual(visited[guard].Count, FewestPlacesVisited, guard.name);
        }
        Assert.AreEqual(0, catches, "He sat in his cell all along.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AGuardWhoSeesHimOutsideCatchesHim()
    {
        GuardBrain guard = team.Guards[1];
        StandInTheLightOf(guard);
        yield return WaitForCatch(CatchLimitSeconds);

        Assert.AreEqual(1, catches);
        StringAssert.Contains(guard.Character.name, Object.FindAnyObjectByType<LastCatch>().Reason);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator RunningHomeAfterACameraSawHimDoesNotHelp()
    {
        team.CameraSawHero();
        yield return WaitForCatch(CameraLimitSeconds);

        Assert.AreEqual(1, catches, "They saw him outside, so they search the cell and take him.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AHoleWithoutABlanketIsFoundAndClosed()
    {
        BlindEveryone();
        Interactable stones = GameObject.Find("Stones to Move").GetComponent<Interactable>();
        yield return DoTheTasksUntil(stones);
        yield return walker.Use(stones);
        Assert.IsTrue(walker.Way.LeavesSign);

        team.Guards[1].enabled = true;
        team.LookIntoTheCell(team.Guards[1]);
        yield return WaitForCatch(CameraLimitSeconds);
        Assert.AreEqual(1, catches);
        Assert.IsFalse(walker.Way.IsOpen, "The guard put the stones back.");
        Assert.IsFalse(walker.Way.LeavesSign);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AfterACatchHeIsBackOnHisMattressAndTheGuardsGoOnWithTheirDay()
    {
        StandInTheLightOf(team.Guards[1]);
        yield return WaitForCatch(CatchLimitSeconds);
        yield return new WaitForSeconds(WakeUpLimitSeconds);

        Assert.IsTrue(walker.Cell.HeroIsInside);
        Assert.AreEqual(1, catches);
        foreach (GuardBrain guard in team.Guards)
        {
            Assert.IsFalse(guard.IsChasing, guard.name);
        }
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator NothingIsOfferedBeforeTheWindAndACatchTakesTheSpadeBack()
    {
        BlindEveryone();
        LevelTask spade = Task<TakeTask>(ItemKind.Spade);
        Interactable thing = spade.Place.GetComponent<Interactable>();
        Assert.IsFalse(thing.enabled, "He doesn't know yet what it is for.");
        Assert.IsFalse(spade.IsOpen);

        yield return DoTheTasksUntil(thing);
        // In the cell what he brought is already safe, so he takes it where it is.
        PutHero(layout.TileCenter(MiddleOfTheHall));
        thing.Hold(1f);
        yield return null;
        Assert.IsTrue(spade.IsDone);
        Assert.IsNotEmpty(spade.Note, "The journal says that it is on him.");

        GameFiles.Event(GameFiles.PlayerCaught).Raise();
        yield return null;
        yield return null;
        Assert.IsFalse(spade.IsDone, "They took it from him.");
        Assert.IsTrue(spade.IsOpen);
        Assert.IsTrue(thing.enabled, "He can take it again.");
        yield return null;
        StringAssert.Contains("The guard took what I brought", GameObject.Find("Thought").GetComponentInChildren<UnityEngine.UI.Text>().text, "The message says what was lost.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator WhatIsLeftInTheBoxWaitsForTheNextDay()
    {
        BlindEveryone();
        Interactable stones = GameObject.Find("Stones to Move").GetComponent<Interactable>();
        yield return DoTheTasksUntil(stones);
        GameFiles.Event(GameFiles.LevelWon).Raise();
        yield return null;

        var kept = PlayerSession.Current.Save.FoodFor(GameFiles.Level(GameFiles.Medium).sceneName);
        Assert.AreEqual(2, kept.Count, "Bread and water.");
        StringAssert.Contains("bread and water", GameObject.Find("End of the Day/Words").GetComponent<UnityEngine.UI.Text>().text);
    }

    // ---------------------------------------------------------------- helpers

    /// <summary>The guards and the cameras are turned off, for a test that is not about them.</summary>
    private void BlindEveryone()
    {
        foreach (GuardVision eyes in Object.FindObjectsByType<GuardVision>(FindObjectsSortMode.None))
        {
            eyes.enabled = false;
        }
        foreach (GuardBrain guard in team.Guards)
        {
            guard.enabled = false;
            // His body stays where it is, and shouldn't stand in the way.
            guard.GetComponent<Collider>().enabled = false;
        }
        Object.FindAnyObjectByType<WallWatch>().enabled = false;
    }

    /// <summary>Does the tasks from where he stands, until this thing can be used.</summary>
    private IEnumerator DoTheTasksUntil(Interactable thing)
    {
        var actions = new TestActions();
        for (int i = 0; i < walker.Tasks.Tasks.Length && !thing.enabled; i++)
        {
            actions.FinishNextTask();
            yield return null;
            yield return null;
        }
        Assert.IsTrue(thing.enabled, $"{thing.name} is not open. The next task is {walker.Tasks.NextTask.Title}.");
    }

    private LevelTask Task<T>(ItemKind kind) where T : LevelTask
    {
        return System.Array.Find(walker.Tasks.Tasks, task => task is T && task.Place.TryGetComponent(out Pickup pickup) && pickup.Kind == kind);
    }

    /// <summary>The guard turns to the middle of the hall, and the hero stands in front of him.</summary>
    private void StandInTheLightOf(GuardBrain guard)
    {
        Vector3 place = guard.transform.position;
        Vector3 toMiddle = layout.TileCenter(MiddleOfTheHall) - place;
        toMiddle.y = 0f;
        guard.transform.rotation = Quaternion.LookRotation(toMiddle);
        guard.StopFor(LongLookSeconds, toMiddle);
        PutHero(place + toMiddle.normalized * InFrontOfGuard);
    }

    private void PutHero(Vector3 place)
    {
        // A body that is on would pull him back.
        CharacterController body = walker.Hero.GetComponent<CharacterController>();
        body.enabled = false;
        walker.Hero.position = new Vector3(place.x, walker.Hero.position.y, place.z);
        body.enabled = true;
    }

    private IEnumerator WaitForCatch(float seconds)
    {
        float limit = Time.time + seconds;
        yield return new WaitUntil(() => catches > 0 || Time.time > limit);
    }

    private void CountCatch()
    {
        catches++;
    }

    private void CountWin()
    {
        wins++;
    }
}
