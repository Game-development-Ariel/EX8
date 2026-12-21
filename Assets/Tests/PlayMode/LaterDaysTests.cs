using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// Tests of day 140 and of the last night in their real scenes: both can be played to their end by following the tasks,
/// and the guards repair the electricity, check the cell, and take back what is missing.
/// </summary>
public class LaterDaysTests : DayTests
{
    // The way of a guard to the electric room, and his work there.
    private const float RepairLimitSeconds = 90f;

    // The first check of the night, and the way of the guard to the cell.
    private const float FirstCheckLimitSeconds = 120f;

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator ALaterDayCanBePlayedToItsEnd([Values(GameFiles.Medium, GameFiles.Hard)] string level)
    {
        yield return WakeUpIn(level);
        BlindEveryone();
        Object.FindAnyObjectByType<CellRounds>().enabled = false;

        yield return PlayToTheEnd();
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AGuardRepairsTheElectricity()
    {
        yield return WakeUpIn(GameFiles.Medium);
        MainPower power = Object.FindAnyObjectByType<MainPower>();
        Pull(Object.FindAnyObjectByType<PowerLever>());
        yield return null;
        yield return null;
        Assert.IsTrue(power.IsOut);

        float limit = Time.time + RepairLimitSeconds;
        yield return new WaitUntil(() => !power.IsOut || Time.time > limit);
        Assert.IsFalse(power.IsOut, "A guard lifts the lever.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator TheCableCanBeTakenOnlyInTheDark()
    {
        yield return WakeUpIn(GameFiles.Medium);
        Interactable cable = Object.FindAnyObjectByType<LiveCable>().GetComponent<Interactable>();
        yield return null;
        Assert.IsTrue(cable.IsLocked);

        Pull(Object.FindAnyObjectByType<PowerLever>());
        yield return null;
        yield return null;
        Assert.IsFalse(cable.IsLocked);
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AtNightTheCellIsCheckedAndASleepingHostageIsLeftAlone()
    {
        yield return WakeUpIn(GameFiles.Hard);
        float limit = Time.time + FirstCheckLimitSeconds;
        yield return new WaitUntil(() => Team.IsCheckingTheCell || Time.time > limit);
        Assert.IsTrue(Team.IsCheckingTheCell, "A guard goes to look into the cell.");
        yield return new WaitUntil(() => !Team.IsCheckingTheCell || Time.time > limit);

        Assert.IsFalse(Team.IsCheckingTheCell, "And goes back to his night.");
        Assert.AreEqual(0, Catches, "He was in his cell, and the shaft was covered.");
    }

    [UnityTest]
    [Timeout(TestLimitMilliseconds)]
    public IEnumerator AnOpenShaftInACheckIsACatch()
    {
        yield return WakeUpIn(GameFiles.Hard);
        yield return Walker.MoveTheBlanket();
        Assert.IsEmpty(Walker.Problem);
        Assert.IsTrue(Walker.Way.IsOpen);

        yield return WaitForCatch(FirstCheckLimitSeconds);
        Assert.AreEqual(1, Catches);
        Assert.IsFalse(Walker.Way.IsOpen, "The guard put stones in the way.");
    }

    private static void Pull(PowerLever lever)
    {
        Interactable pull = lever.GetComponent<Interactable>();
        pull.Hold(pull.HoldSeconds);
    }
}
