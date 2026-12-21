using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>Tests of the hero's hands and of the things that move, in the real scene of day 23: the box, the stones, the blanket and the spade.</summary>
public class HandsAndThingsTests
{
    private const int FramesToLoad = 2;
    private const float WakeUpLimitSeconds = 30f;

    // Longer than the lid, the blanket and the hands need to finish their movement.
    private const float SecondsToSettle = 2f;

    // Longer than three strokes of the spade.
    private const float SecondsOfWork = 3f;

    private const float WideOpen = 100f;
    private const float HalfOfTheWork = 6f;
    private const float MoreThanAllTheWork = 30f;

    private readonly FastClock clock = new FastClock();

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
    }

    [UnityTearDown]
    public IEnumerator LeaveTheScene()
    {
        clock.Stop();
        _ = PlayerSession.Current.Leave();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(SceneManager.CreateScene("After Hands " + Time.frameCount));
        yield return SceneManager.UnloadSceneAsync(scene);
    }

    [UnityTest]
    public IEnumerator TheLidOpensOnlyWhenHeIsNear()
    {
        Transform lid = Object.FindAnyObjectByType<FoodBoxView>().transform.Find("Lid");
        PutHeroAt(Object.FindAnyObjectByType<Stash>().transform.position);
        yield return new WaitForSeconds(SecondsToSettle);
        Assert.Greater(Quaternion.Angle(Quaternion.identity, lid.localRotation), WideOpen);
        PutHeroAt(Find(ItemKind.Spade).transform.position);
        yield return new WaitForSeconds(SecondsToSettle);
        Assert.Less(Quaternion.Angle(Quaternion.identity, lid.localRotation), 1f);
    }

    [UnityTest]
    public IEnumerator TheStonesGoOneByOneAndAGuardPutsThemBack()
    {
        HiddenWay way = Object.FindAnyObjectByType<HiddenWay>();
        LooseStones stones = way.GetComponentInChildren<LooseStones>();
        int all = Seen(stones);
        StonesToMove(way).Hold(HalfOfTheWork);
        yield return null;
        Assert.AreEqual(all / 2, Seen(stones), "Half of the work is done.");
        StonesToMove(way).Hold(MoreThanAllTheWork);
        yield return null;
        yield return null;
        Assert.AreEqual(0, Seen(stones));
        way.CloseByGuard();
        yield return null;
        yield return null;
        Assert.AreEqual(all, Seen(stones));
    }

    [UnityTest]
    public IEnumerator TheBlanketSlidesOverTheOpenWay()
    {
        HiddenWay way = Object.FindAnyObjectByType<HiddenWay>();
        Transform cloth = way.GetComponentInChildren<SlidingBlanket>().transform.Find("Blanket");
        StonesToMove(way).Hold(MoreThanAllTheWork);
        yield return new WaitForSeconds(SecondsToSettle);
        float aside = cloth.localScale.x;
        way.transform.Find("Blanket to Move").GetComponent<Interactable>().Hold(MoreThanAllTheWork);
        yield return new WaitForSeconds(SecondsToSettle);
        Assert.IsTrue(way.IsCovered);
        Assert.Less(aside, 0.3f);
        Assert.AreEqual(1f, cloth.localScale.x, 0.01f);
    }

    [UnityTest]
    public IEnumerator EveryStrokeOfTheSpadeIsAnnounced()
    {
        foreach (GuardVision eyes in Object.FindObjectsByType<GuardVision>(FindObjectsSortMode.None))
        {
            eyes.enabled = false;
        }
        HiddenWay way = Object.FindAnyObjectByType<HiddenWay>();
        HeroHands hands = Object.FindAnyObjectByType<HeroHands>();
        int strokes = 0;
        hands.StrokeLanded += thing => strokes++;
        // The stones are for the key only after he felt the wind, put the food in the box and brought the spade.
        Interactable stones = way.StonesToMove;
        var actions = new TestActions();
        for (int i = 0; i < Object.FindAnyObjectByType<LevelTasks>().Tasks.Length && !stones.enabled; i++)
        {
            actions.FinishNextTask();
            yield return null;
            yield return null;
        }
        Assert.IsTrue(stones.enabled);
        PutHeroAt(way.transform.position + way.transform.forward);
        yield return null;
        yield return null;
        Assert.AreEqual(0, strokes);
        using (var input = new FakeInput())
        {
            input.Hold(Key.E);
            yield return new WaitForSeconds(SecondsOfWork);
            Assert.AreEqual(HeldThing.Spade, hands.Shown);
            input.Hold();
        }
        Assert.GreaterOrEqual(strokes, 2);
    }

    /// <summary>The stones, unlocked for this frame. Without the spade WallTool locks them again.</summary>
    private static Interactable StonesToMove(HiddenWay way)
    {
        Interactable stones = way.transform.Find("Stones to Move").GetComponent<Interactable>();
        stones.Unlock();
        return stones;
    }

    private static int Seen(LooseStones stones)
    {
        int count = 0;
        foreach (Transform stone in stones.transform)
        {
            count += stone.gameObject.activeSelf ? 1 : 0;
        }
        return count;
    }

    private static Pickup Find(ItemKind kind)
    {
        return System.Array.Find(Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None), thing => thing.Kind == kind);
    }

    private static void PutHeroAt(Vector3 place)
    {
        CharacterController body = Object.FindAnyObjectByType<CharacterController>();
        body.enabled = false;
        body.transform.position = new Vector3(place.x, body.transform.position.y, place.z);
        body.enabled = true;
    }
}
