using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Tests of the test menu's actions: with them alone a level can be finished, and the hero can be put next to everything in it.
/// Two tests use the menu to check the levels themselves: where the marker leads while he digs, and the word on the white sandbag.
/// </summary>
public class TestMenuTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;
    private const int MostTasks = 10;

    // After an action the tasks and the stash need a few frames to notice it.
    private const int FramesToNotice = 3;

    // Next to a thing means no farther than this, in meters, along the floor.
    private const float NextTo = 2f;

    // The battery before it is filled, as a part of a full one.
    private const float HalfBattery = 0.5f;

    private readonly FastClock clock = new FastClock();

    [UnityTearDown]
    public IEnumerator LeaveTheLevel()
    {
        clock.Stop();
        // The next test starts with no level running.
        Scene level = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After the Test Menu " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(level);
    }

    [UnityTest]
    public IEnumerator EveryTaskCanBeFinishedFromTheMenu([Values(GameFiles.Easy, GameFiles.Medium, GameFiles.Hard)] string level)
    {
        yield return Open(level);
        var actions = new TestActions();
        for (int i = 0; i < MostTasks && actions.NextTask != null; i++)
        {
            actions.FinishNextTask();
            for (int frame = 0; frame < FramesToNotice; frame++)
            {
                yield return null;
            }
        }

        Assert.IsNull(actions.NextTask, "The menu should be able to finish every task of the level.");
    }

    [UnityTest]
    public IEnumerator TheHeroCanBePutNextToEveryThing([Values(GameFiles.Easy, GameFiles.Medium, GameFiles.Hard)] string level)
    {
        yield return Open(level);
        TestActions.LetGuardsCatch(false);
        var actions = new TestActions();
        Transform hero = Object.FindAnyObjectByType<FirstPersonMovement>().transform;
        List<Interactable> places = actions.Places();

        Assert.IsNotEmpty(places);
        foreach (Interactable place in places)
        {
            actions.PutHeroAt(place.transform.position);
            Vector3 away = hero.position - place.transform.position;
            away.y = 0f;
            Assert.LessOrEqual(away.magnitude, NextTo, "The hero should stand next to: " + place.name);
        }
    }

    [UnityTest]
    public IEnumerator TheBatteryCanBeFilled()
    {
        yield return Open(GameFiles.Hard);
        Lamp lamp = Object.FindAnyObjectByType<Lamp>();
        float full = lamp.SecondsLeft;
        TestActions.SetBattery(lamp, full * HalfBattery);
        Assert.Less(lamp.SecondsLeft, full);

        new TestActions().FillBattery();

        Assert.AreEqual(full, lamp.SecondsLeft);
    }

    [UnityTest]
    public IEnumerator TheMarkerLeadsToTheMeterThatIsDugNow()
    {
        yield return Open(GameFiles.Hard);
        var actions = new TestActions();
        DigSite digSite = Object.FindAnyObjectByType<DigSite>();
        DigTask task = Object.FindAnyObjectByType<DigTask>();
        while (digSite.CurrentBlock != null)
        {
            Assert.AreEqual(digSite.CurrentBlock.transform, task.Place, "After " + digSite.MetersDug + " meters.");
            int dugBefore = digSite.MetersDug;
            actions.DigOneMeter();
            yield return null;
            Assert.Greater(digSite.MetersDug, dugBefore, "The menu should dig a meter.");
        }
    }

    [UnityTest]
    public IEnumerator TheWordIsOnTheWhiteSandbagAfterHeWroteIt()
    {
        yield return Open(GameFiles.Hard);
        GameObject sandbags = GameObject.Find("White Sandbag to Write On");
        Assert.IsFalse(HasWord(sandbags), "Before he writes there is no word.");

        new TestActions().Use(sandbags.GetComponent<Interactable>());
        yield return null;

        Assert.IsTrue(HasWord(sandbags));
        Assert.AreEqual(1, Sacks(sandbags).Length, "The sack with the word takes the place of the blank one.");
    }

    /// <summary>The white sacks that are seen now.</summary>
    private static Renderer[] Sacks(GameObject sandbags)
    {
        return System.Array.FindAll(sandbags.GetComponentsInChildren<Renderer>(), part => part.sharedMaterial.name.StartsWith("WhiteSack"));
    }

    /// <summary>The word is a part of the picture on the front of the sack.</summary>
    private static bool HasWord(GameObject sandbags)
    {
        return System.Array.Exists(Sacks(sandbags), part => part.sharedMaterial.name == "WhiteSackWithWord");
    }

    private IEnumerator Open(string level)
    {
        clock.Start();
        SceneManager.LoadScene(GameFiles.Level(level).sceneName);
        for (int i = 0; i < FramesToLoad; i++)
        {
            yield return null;
        }
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        Assert.IsTrue(movement.enabled, "The hero should wake up.");
    }
}
