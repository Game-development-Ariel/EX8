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
        Assert.IsTrue(stones.IsLocked, "Bare hands don't move the stones.");
        Transform eyes = Walker.Hero.GetComponentInChildren<Camera>().transform;
        TakeTheSpade();
        yield return null;
        yield return null;
        Assert.IsFalse(stones.IsLocked);

        // The wind comes first: it is what tells him that there is something behind the stones.
        yield return Walker.Use(GameObject.Find("Wind").GetComponent<Interactable>());
        yield return Walker.Use(stones);
        Assert.IsEmpty(Walker.Problem);
        Assert.IsTrue(Walker.Way.IsOpen);
        Assert.IsTrue(Walker.Way.LeavesSign);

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
        TakeTheSpade();
        yield return null;
        yield return null;
        yield return Walker.Use(GameObject.Find("Wind").GetComponent<Interactable>());
        yield return Walker.Use(GameObject.Find("Stones to Move").GetComponent<Interactable>());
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

    // ---------------------------------------------------------------- helpers

    private static void TakeTheSpade()
    {
        foreach (Pickup pickup in Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None))
        {
            if (pickup.Kind == ItemKind.Spade)
            {
                Interactable thing = pickup.GetComponent<Interactable>();
                thing.Hold(Mathf.Max(thing.HoldSeconds, 1f));
            }
        }
    }

    /// <summary>The guard turns to the middle of the hall, and the hero stands in front of him.</summary>
    private void StandInTheLightOf(GuardBrain guard)
    {
        Vector3 place = guard.transform.position;
        Vector3 toMiddle = Layout.TileCenter(MiddleOfTheHall) - place;
        toMiddle.y = 0f;
        guard.transform.rotation = Quaternion.LookRotation(toMiddle);
        guard.StopFor(LongLookSeconds, toMiddle);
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
