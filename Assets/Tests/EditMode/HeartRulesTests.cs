using NUnit.Framework;

/// <summary>Tests of the hero's heart: how the fear follows the danger, and how it changes the beats.</summary>
public class HeartRulesTests
{
    private const float Tolerance = 0.0001f;

    [Test]
    public void FearRisesFastAndCalmsDownSlowly()
    {
        Assert.AreEqual(0.3f, HeartRules.NextFear(0f, 1f, 0.1f), Tolerance);
        Assert.AreEqual(0.96f, HeartRules.NextFear(1f, 0f, 0.1f), Tolerance);
        Assert.AreEqual(0.5f, HeartRules.NextFear(0.4f, 0.5f, 10f), Tolerance);
    }

    [Test]
    public void TheHeartGoesFrom56To148BeatsInAMinute()
    {
        Assert.AreEqual(60f / 56f, HeartRules.SecondsToNextBeat(0f), Tolerance);
        Assert.AreEqual(60f / 148f, HeartRules.SecondsToNextBeat(1f), Tolerance);
    }

    [Test]
    public void EveryBeatIsLouderAndHigherWithFear()
    {
        Assert.AreEqual(0.45f, HeartRules.Volume(1f), Tolerance);
        Assert.AreEqual(0f, HeartRules.Volume(0f), Tolerance);
        Assert.AreEqual(1.25f, HeartRules.Pitch(1f), Tolerance);
    }

    [Test]
    public void TheHeartIsSilentWhenHeIsCalmInAChaseInAVerseAndUnderTheBlows()
    {
        Assert.IsTrue(HeartRules.IsHeard(new HeardMoment(), 0.5f, 0f));
        Assert.IsTrue(HeartRules.IsHeard(new HeardMoment(), 0.5f, 0.5f));
        Assert.IsFalse(HeartRules.IsHeard(new HeardMoment(), 0.15f, 0f));
        Assert.IsFalse(HeartRules.IsHeard(new HeardMoment(), 0.5f, 0.6f));
        Assert.IsFalse(HeartRules.IsHeard(new HeardMoment { HasVerse = true }, 0.5f, 0f));
        Assert.IsFalse(HeartRules.IsHeard(new HeardMoment { IsBeaten = true }, 0.5f, 0f));
    }
}
