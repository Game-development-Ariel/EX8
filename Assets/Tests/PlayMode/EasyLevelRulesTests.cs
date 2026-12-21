using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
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

    // Longer than the hand needs to go down with one thing and come up with another.
    private const float SecondsToChangeHands = 0.7f;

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
        hunger.Feed(HungerRules.Full);
        Assert.IsFalse(hunger.IsHungry);
    }

    [UnityTest]
    public IEnumerator HeKeepsTheFoodInTheBoxAndEatsOnlyWithTheKey()
    {
        Hunger hunger = Object.FindAnyObjectByType<Hunger>();
        Eating eating = Object.FindAnyObjectByType<Eating>();
        Stash stash = Object.FindAnyObjectByType<Stash>();
        Meal[] meals = Object.FindObjectsByType<Meal>(FindObjectsSortMode.None);
        Assert.AreEqual(2, meals.Length, "Bread and water.");
        Assert.IsNull(eating.Next, "He has nothing yet.");
        yield return FeelTheWind();

        float before = hunger.Part;
        foreach (Meal meal in meals)
        {
            meal.GetComponent<Interactable>().Hold(1f);
        }
        yield return null;
        Assert.IsEmpty(stash.Things, "The box doesn't fill by itself.");
        new TestActions().PutHeroAt(stash.transform.position);
        stash.GetComponent<Interactable>().Hold(1f);
        yield return new WaitForSeconds(SecondsOfAMeal);
        Assert.AreEqual(meals.Length, stash.Things.Count);
        Assert.LessOrEqual(hunger.Part, before, "Taking and hiding doesn't feed him.");

        HeroHands hands = Object.FindAnyObjectByType<HeroHands>();
        using (var input = new FakeInput())
        {
            for (int i = 0; i < meals.Length; i++)
            {
                Meal next = eating.Next;
                before = hunger.Part;
                yield return Press(input, Key.R);
                yield return new WaitForSeconds(SecondsToChangeHands);
                Assert.AreEqual(ShapeOf(next), hands.Shown, "The food is in his hand.");
                yield return new WaitForSeconds(SecondsOfAMeal);
                Assert.Greater(hunger.Part, before);
                Assert.AreEqual(0, next.MouthfulsLeft);
                yield return new WaitForSeconds(SecondsToChangeHands);
                Assert.AreNotEqual(ShapeOf(next), hands.Shown, "The hand is empty again.");
            }
        }
        Assert.IsNull(eating.Next, "He ate it all.");
        Assert.IsEmpty(stash.Things, "What he finished is gone.");
        Assert.IsTrue(Object.FindAnyObjectByType<KeepFoodTask>().IsDone, "The task still counts it.");
    }

    [UnityTest]
    public IEnumerator HeEatsFromHisHandsOnTheWayAndACatchDoesNotFillTheFoodAgain()
    {
        Eating eating = Object.FindAnyObjectByType<Eating>();
        Carrier carrier = eating.GetComponent<Carrier>();
        Meal meal = Object.FindAnyObjectByType<Meal>();
        // Nobody catches him in the middle of the test.
        foreach (GuardVision eyes in Object.FindObjectsByType<GuardVision>(FindObjectsSortMode.None))
        {
            eyes.enabled = false;
        }
        yield return FeelTheWind();
        // Far from the mattress, so the food stays in his hands. A body that is on would pull him back.
        CharacterController body = eating.GetComponent<CharacterController>();
        body.enabled = false;
        eating.transform.position = meal.transform.position;
        body.enabled = true;
        meal.GetComponent<Interactable>().Hold(1f);
        yield return null;
        Assert.AreEqual(1, carrier.Count);
        Assert.AreEqual(meal, eating.Next);

        using (var input = new FakeInput())
        {
            yield return Press(input, Key.R);
            yield return new WaitForSeconds(SecondsOfAMeal);
        }
        Assert.AreEqual(0, carrier.Count, "What he finished is gone.");
        GameFiles.Event(GameFiles.PlayerCaught).Raise();
        yield return null;
        Assert.IsFalse(meal.GetComponent<Pickup>().IsInItsPlace);
        Assert.IsFalse(meal.GetComponent<Interactable>().enabled);
        Assert.AreEqual(0, meal.MouthfulsLeft, "A catch doesn't bring back what he ate.");
    }

    /// <summary>Until he knows about the hollow in the wall, nothing in the tunnel is offered to him.</summary>
    private static IEnumerator FeelTheWind()
    {
        new TestActions().FinishNextTask();
        yield return null;
        yield return null;
    }

    private static HeldThing ShapeOf(Meal meal)
    {
        return meal.GetComponent<Pickup>().Kind == ItemKind.Food ? HeldThing.Bread : HeldThing.Water;
    }

    private static IEnumerator Press(FakeInput input, Key key)
    {
        input.Hold(key);
        yield return null;
        yield return null;
        input.Hold();
        yield return null;
        yield return null;
    }

    private void CountLostDay()
    {
        daysLost++;
    }
}
