using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>Tests of the rules that day 23 got after the first playtest, in its real scene: four catches, the memories and the hunger.</summary>
public class EasyLevelRulesTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;

    // Longer than the time in which two catches count as one.
    private const float SecondsBetweenCatches = 4f;

    // The food runs down under a quarter in this time, and with room to spare.
    private const float SecondsUntilHungry = 70f;

    // Longer than eating or drinking takes.
    private const float SecondsOfAMeal = 5f;

    private readonly FastClock clock = new FastClock();
    private int daysLost;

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
        FirstPersonMovement movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        float limit = Time.time + WakeUpLimitSeconds;
        yield return new WaitUntil(() => movement.enabled || Time.time > limit);
        daysLost = 0;
        GameFiles.Event(GameFiles.DayLost).Subscribe(CountLostDay);
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        GameFiles.Event(GameFiles.DayLost).Unsubscribe(CountLostDay);
        clock.Stop();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After Rules " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    [UnityTest]
    public IEnumerator TheFourthCatchLosesTheDayAndTheOnesBeforeItDoNot()
    {
        int limit = GameFiles.Level(GameFiles.Easy).catchesThatLoseTheDay;
        for (int i = 1; i <= limit; i++)
        {
            Assert.AreEqual(0, daysLost, "Before catch " + i);
            GameFiles.Event(GameFiles.PlayerCaught).Raise();
            yield return null;
            yield return null;
            if (i < limit)
            {
                yield return new WaitForSeconds(SecondsBetweenCatches);
            }
        }
        Assert.AreEqual(1, daysLost);
    }

    [UnityTest]
    public IEnumerator EveryMemoryRaisesTheHope()
    {
        Hope hope = Object.FindAnyObjectByType<Hope>();
        HopeMemory[] memories = Object.FindObjectsByType<HopeMemory>(FindObjectsSortMode.None);
        Assert.AreEqual(GameFiles.Level(GameFiles.Easy).memories.Length, memories.Length);
        foreach (HopeMemory memory in memories)
        {
            int before = hope.Current;
            Interactable thing = memory.GetComponent<Interactable>();
            thing.Hold(thing.HoldSeconds);
            Assert.Greater(hope.Current, before);
            Assert.IsFalse(thing.enabled, "A memory is found once.");
        }
        yield return null;
    }

    [UnityTest]
    public IEnumerator HeGetsHungryAndFoodEndsIt()
    {
        Hunger hunger = Object.FindAnyObjectByType<Hunger>();
        Assert.IsFalse(hunger.IsHungry);
        yield return new WaitForSeconds(SecondsUntilHungry);
        Assert.IsTrue(hunger.IsHungry);
        GameFiles.Event("FoodEaten").Raise();
        Assert.IsFalse(hunger.IsHungry);
    }

    [UnityTest]
    public IEnumerator EveryBreadAndWaterFillsHimOnTheSpotAndOnlyOnce()
    {
        Hunger hunger = Object.FindAnyObjectByType<Hunger>();
        Meal[] meals = Object.FindObjectsByType<Meal>(FindObjectsSortMode.None);
        Assert.AreEqual(2, meals.Length, "Bread and water.");
        foreach (Meal meal in meals)
        {
            float before = hunger.Part;
            Use(meal);
            yield return new WaitForSeconds(SecondsOfAMeal);
            Assert.Greater(hunger.Part, before);
            Assert.AreEqual(0, meal.MouthfulsLeft);
            Assert.IsFalse(meal.ShapeInHand.gameObject.activeSelf, "The hand is down again.");
        }

        // A catch puts back what he carried.
        meals[0].GetComponent<Pickup>().PutBack();
        yield return null;
        float afterTheCatch = hunger.Part;
        Use(meals[0]);
        yield return new WaitForSeconds(SecondsOfAMeal);
        Assert.LessOrEqual(hunger.Part, afterTheCatch, "Taking it again after a catch doesn't feed him twice.");
    }

    private static void Use(Meal meal)
    {
        Interactable thing = meal.GetComponent<Interactable>();
        Assert.IsTrue(thing.enabled);
        thing.Hold(1f);
    }

    private void CountLostDay()
    {
        daysLost++;
    }
}
