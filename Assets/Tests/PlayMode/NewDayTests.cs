using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

/// <summary>
/// Tests of the new day 23 in its real scene: the whole day can be played, the hidden way is crawled and covered,
/// and the guards who think live their day, catch whoever is outside, and look for whoever they lost.
/// </summary>
public class NewDayTests : DayTests
{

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

    [UnitySetUp]
    public IEnumerator WakeUp()
    {
        yield return WakeUpIn(GameFiles.Easy);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheWholeDayCanBePlayedByFollowingTheMarker()
    {
        BlindEveryone();
        yield return PlayToTheEnd();

        Assert.IsTrue(Walker.Cell.HeroIsBehindTheWall, "The last task is behind the wall.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator HeCrawlsInTheShaftAndCoversItFromBothSides()
    {
        BlindEveryone();
        Interactable stones = GameObject.Find("Stones to Move").GetComponent<Interactable>();
        Assert.IsFalse(stones.enabled, "Bare hands don't move the stones.");
        Transform eyes = Walker.Hero.GetComponentInChildren<Camera>().transform;
        yield return DoTheTasksUntil(stones);
        yield return Walker.Use(stones);
        Assert.IsEmpty(Walker.Problem);
        Assert.IsTrue(Walker.Way.IsOpen);
        Assert.IsTrue(Walker.Way.LeavesSign);

        yield return Walker.WalkTo(Walker.Way.SignPlace, NextToTheBlanket);
        yield return Walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(Walker.Way.IsCovered, "Q hangs the blanket from the cell.");
        Assert.IsFalse(Walker.Way.LeavesSign);
        yield return Walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(Walker.Way.IsOpen, "And Q pushes it aside.");

        Vector2Int stonesTile = Layout.FindAll(LevelLayout.Stones)[0];
        yield return Walker.WalkTo(Layout.TileCenter(stonesTile), 0.3f);
        yield return new WaitForSeconds(1f);
        Assert.IsEmpty(Walker.Problem);
        Assert.IsTrue(Walker.Cell.HeroIsBehindTheWall);
        Assert.Less(eyes.position.y, CrawlingEyes, "He crawls.");
        yield return Walker.Hold(Key.Q, BlanketSeconds);
        Assert.IsTrue(Walker.Way.IsCovered, "Q closes it behind him, from inside.");

        // The last tile is far from the shaft. Next to it he is still bent.
        List<Vector2Int> otherSide = Layout.FindAll(LevelLayout.CollapsedFloor);
        yield return Walker.WalkTo(Layout.TileCenter(otherSide[otherSide.Count - 1]), 0.3f);
        yield return new WaitForSeconds(1f);
        Assert.IsEmpty(Walker.Problem);
        Assert.Greater(eyes.position.y, StandingEyes, "He stands up on the other side.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheGuardsLiveTheirDayAndNobodyGetsStuck()
    {
        var visited = new Dictionary<GuardBrain, HashSet<GuardActivity>>();
        var lastPlace = new Dictionary<GuardBrain, Vector3>();
        var secondsStill = new Dictionary<GuardBrain, float>();
        foreach (GuardBrain guard in Team.Guards)
        {
            visited[guard] = new HashSet<GuardActivity>();
            lastPlace[guard] = guard.transform.position;
            secondsStill[guard] = 0f;
        }
        float end = Time.time + RoutineSeconds;
        while (Time.time < end)
        {
            yield return null;
            foreach (GuardBrain guard in Team.Guards)
            {
                Vector3 place = guard.transform.position;
                Assert.IsTrue(Team.Map.CanWalk(Layout.TileAt(place)), $"{guard.name} is inside {Layout.TileAt(place)}.");
                bool wantsToWalk = guard.Motor.HasWay && !guard.IsStanding && !guard.Talk.IsOn;
                bool isStill = wantsToWalk && Vector3.Distance(place, lastPlace[guard]) < Mathf.Epsilon;
                secondsStill[guard] = isStill ? secondsStill[guard] + Time.deltaTime : 0f;
                Assert.Less(secondsStill[guard], StuckSeconds, $"{guard.name} is stuck at {place}.");
                lastPlace[guard] = place;
                if (guard.Activity != null)
                {
                    visited[guard].Add(guard.Activity);
                }
            }
        }
        foreach (GuardBrain guard in Team.Guards)
        {
            Assert.GreaterOrEqual(visited[guard].Count, FewestPlacesVisited, guard.name);
        }
        Assert.AreEqual(0, Catches, "He sat in his cell all along.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AGuardWhoSeesHimOutsideCatchesHim()
    {
        GuardBrain guard = Team.Guards[1];
        StandInTheLightOf(guard);
        yield return WaitForCatch(CatchLimitSeconds);

        Assert.AreEqual(1, Catches);
        StringAssert.Contains(guard.Character.name, Object.FindAnyObjectByType<LastCatch>().Reason);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator RunningHomeAfterACameraSawHimDoesNotHelp()
    {
        Team.CameraSawHero();
        yield return WaitForCatch(CameraLimitSeconds);

        Assert.AreEqual(1, Catches, "They saw him outside, so they search the cell and take him.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AHoleWithoutABlanketIsFoundAndClosed()
    {
        BlindEveryone();
        Interactable stones = GameObject.Find("Stones to Move").GetComponent<Interactable>();
        yield return DoTheTasksUntil(stones);
        yield return Walker.Use(stones);
        Assert.IsTrue(Walker.Way.LeavesSign);

        Team.Guards[1].enabled = true;
        Team.LookIntoTheCell(Team.Guards[1]);
        yield return WaitForCatch(CameraLimitSeconds);
        Assert.AreEqual(1, Catches);
        Assert.IsFalse(Walker.Way.IsOpen, "The guard put the stones back.");
        Assert.IsFalse(Walker.Way.LeavesSign);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AfterACatchHeIsBackOnHisMattressAndTheGuardsGoOnWithTheirDay()
    {
        StandInTheLightOf(Team.Guards[1]);
        yield return WaitForCatch(CatchLimitSeconds);
        yield return new WaitForSeconds(WakeUpLimitSeconds);

        Assert.IsTrue(Walker.Cell.HeroIsInside);
        Assert.AreEqual(1, Catches);
        foreach (GuardBrain guard in Team.Guards)
        {
            Assert.IsFalse(guard.IsChasing, guard.name);
        }
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AGuardSeesWhatIsInFrontOfHimAndNotWhatIsBehindAWall()
    {
        GuardBrain guard = Team.Guards[1];
        StandInTheLightOf(guard);
        Vector3 inFront = Walker.Hero.position;
        // The hero is back in his cell, so nothing takes the guard from where he stands.
        PutHero(Layout.TileCenter(Layout.FindAll(LevelLayout.HeroStart)[0]));
        yield return null;
        yield return null;
        Assert.IsTrue(guard.Eyes.SeesPlace(inFront), "In front of him.");

        // The start of the second guard is next to the west wall of the hall.
        guard.transform.rotation = Quaternion.LookRotation(Vector3.left);
        guard.StandAndTurn(LongLookSeconds, GuardSight.FacingOf(Vector3.left));
        Assert.IsFalse(guard.Eyes.SeesPlace(guard.transform.position + Vector3.left * InFrontOfGuard), "Behind the wall.");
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
        PutHero(Layout.TileCenter(MiddleOfTheHall));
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

    /// <summary>Does the tasks from where he stands, until this thing can be used.</summary>
    private IEnumerator DoTheTasksUntil(Interactable thing)
    {
        var actions = new TestActions();
        for (int i = 0; i < Walker.Tasks.Tasks.Length && !thing.enabled; i++)
        {
            actions.FinishNextTask();
            yield return null;
            yield return null;
        }
        Assert.IsTrue(thing.enabled, $"{thing.name} is not open. The next task is {Walker.Tasks.NextTask.Title}.");
    }

    private LevelTask Task<T>(ItemKind kind) where T : LevelTask
    {
        return System.Array.Find(Walker.Tasks.Tasks, task => task is T && task.Place.TryGetComponent(out Pickup pickup) && pickup.Kind == kind);
    }

    /// <summary>The guard is back where his day began, turned to the middle of the hall, and the hero stands in front of him.</summary>
    private void StandInTheLightOf(GuardBrain guard)
    {
        // The guards already lived a while before the hero woke up, so he can be anywhere by now, also asleep.
        Vector3 place = Team.Map.PlaceOf(guard.Character.startTile);
        guard.BackToRoutine();
        guard.transform.position = place;
        Vector3 toMiddle = Layout.TileCenter(MiddleOfTheHall) - place;
        toMiddle.y = 0f;
        guard.transform.rotation = Quaternion.LookRotation(toMiddle);
        guard.StandAndTurn(LongLookSeconds, GuardSight.FacingOf(toMiddle));
        PutHero(place + toMiddle.normalized * InFrontOfGuard);
    }

    private void PutHero(Vector3 place)
    {
        // A body that is on would pull him back.
        CharacterController body = Walker.Hero.GetComponent<CharacterController>();
        body.enabled = false;
        Walker.Hero.position = new Vector3(place.x, Walker.Hero.position.y, place.z);
        body.enabled = true;
    }
}
