using NUnit.Framework;

/// <summary>Tests of the rules of hunger.</summary>
public class HungerRulesTests
{
    [Test]
    public void HeIsHungryOnlyUnderAQuarter()
    {
        Assert.IsFalse(HungerRules.IsHungry(HungerRules.Full));
        Assert.IsFalse(HungerRules.IsHungry(25f));
        Assert.IsTrue(HungerRules.IsHungry(24.9f));
    }

    [Test]
    public void HungerDoublesTheFallOfTheHope()
    {
        Assert.AreEqual(1f, HungerRules.HopeDrainTimes(HungerRules.Full));
        Assert.AreEqual(2f, HungerRules.HopeDrainTimes(0f));
    }

    [Test]
    public void TheFoodGoesDownWithTimeAndStopsAtZero()
    {
        Assert.AreEqual(25f, HungerRules.After(30f, 5f, 60f), 0.001f);
        Assert.AreEqual(0f, HungerRules.After(1f, 5f, 600f));
    }
}
