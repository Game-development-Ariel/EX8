using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the movements of the hero's hands: the change of what he holds, the stroke of the spade, the crawl and the reach.</summary>
public class HandMotionTests
{
    private const float Frame = 0.05f;

    [Test]
    public void TheHandGoesDownWithTheOldThingAndUpWithTheNewOne()
    {
        var swap = new HeldSwap();
        swap.Step(HeldThing.Empty, 1f);
        Assert.AreEqual(1f, swap.Raised);
        swap.Step(HeldThing.Bread, Frame);
        Assert.AreEqual(HeldThing.Empty, swap.Shown, "Not yet: the empty hand is still on its way down.");
        Assert.AreEqual(0.75f, swap.Raised, 0.001f);
        swap.Step(HeldThing.Bread, 0.2f);
        Assert.AreEqual(HeldThing.Bread, swap.Shown);
        Assert.AreEqual(0f, swap.Raised);
        swap.Step(HeldThing.Bread, 0.25f);
        Assert.AreEqual(1f, swap.Raised, 0.001f);
    }

    [Test]
    public void TheHandIsOnTheLeverAtOnce()
    {
        var swap = new HeldSwap();
        swap.Step(HeldThing.Empty, 1f);
        swap.Step(HeldThing.Lever, Frame);
        Assert.AreEqual(HeldThing.Lever, swap.Shown);
        swap.Step(HeldThing.Empty, Frame);
        Assert.AreEqual(HeldThing.Empty, swap.Shown);
    }

    [Test]
    public void AStrokePullsBackAndThenHits()
    {
        Assert.AreEqual(0f, SpadeStroke.Strike(0f), 0.001f);
        Assert.AreEqual(-0.5f, SpadeStroke.Strike(0.35f), 0.001f);
        Assert.AreEqual(1f, SpadeStroke.Strike(0.5f), 0.001f);
        Assert.AreEqual(0f, SpadeStroke.Strike(1f), 0.001f);
        Assert.AreEqual(0f, SpadeStroke.Twist(0.4f), "He turns the spade only on the way out.");
    }

    [Test]
    public void AStrokeLandsOneTime()
    {
        int landed = 0;
        float before = 0f;
        for (float time = 0f; time < 0.86f; time += Frame)
        {
            float part = SpadeStroke.PartAt(time);
            landed += SpadeStroke.Landed(before, part) ? 1 : 0;
            before = part;
        }
        Assert.AreEqual(1, landed);
    }

    [Test]
    public void AFullHandSwingsLessThanAnEmptyOne()
    {
        float empty = Swinging(HeldThing.Empty);
        Assert.AreEqual(empty / 4f, Swinging(HeldThing.Cable), 0.0001f);
    }

    [Test]
    public void HeReachesForwardForWhatHeWorksOn()
    {
        Vector3 rest = HandMotion.Right(HeldThing.Empty, 1f, 0f, false, 0f).Place;
        Vector3 reaching = HandMotion.Right(HeldThing.Empty, 1f, 0f, false, 1f).Place;
        Assert.Greater(reaching.z, rest.z);
        Assert.Greater(reaching.y, rest.y);
    }

    [Test]
    public void TheLeftHandGoesOutOfTheViewBetweenStandingAndCrawling()
    {
        float middle = HandMotion.Left(0.5f, 0f, false).y;
        Assert.Less(middle, HandMotion.Left(0f, 0f, false).y);
        Assert.Less(middle, HandMotion.Left(1f, 0f, true).y);
    }

    private static float Swinging(HeldThing held)
    {
        return HandMotion.Right(held, 1f, 1f, false, 0f).Place.z - HandMotion.Right(held, 1f, 0f, false, 0f).Place.z;
    }
}
