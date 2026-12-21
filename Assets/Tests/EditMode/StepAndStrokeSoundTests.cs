using NUnit.Framework;

/// <summary>Tests of how a sound gets weaker with distance, and of the rhythm of the hero's hands.</summary>
public class StepAndStrokeSoundTests
{
    private const float Tolerance = 0.0001f;
    private const float Near = 2f;
    private const float Rate = 1.25f;
    private const float SecondsPerStroke = 0.86f;
    private const float HitPart = 0.5f;
    private const int StrokesPerBreath = 6;
    private const int StrokesPerFall = 3;

    [Test]
    public void ASoundIsFullUntilTheNearDistanceAndWeakerAfterIt()
    {
        Assert.AreEqual(1f, SoundFalloff.At(0f, Near, Rate), Tolerance);
        Assert.AreEqual(1f, SoundFalloff.At(Near, Near, Rate), Tolerance);
        Assert.AreEqual(2f / 12f, SoundFalloff.At(10f, Near, Rate), Tolerance);
    }

    [Test]
    public void AStrokeHitsOnceInTheMiddleOfItsTime()
    {
        Assert.IsTrue(StrokeRhythm.Hits(0.42f, 0.44f, SecondsPerStroke, HitPart));
        Assert.IsFalse(StrokeRhythm.Hits(0.44f, 0.46f, SecondsPerStroke, HitPart));
        Assert.IsFalse(StrokeRhythm.Hits(0.85f, 0.87f, SecondsPerStroke, HitPart));
        Assert.IsTrue(StrokeRhythm.Hits(SecondsPerStroke + 0.42f, SecondsPerStroke + 0.44f, SecondsPerStroke, HitPart));
    }

    [Test]
    public void EverySixthStrokeIsABreathAndEveryOtherThirdIsFallingEarth()
    {
        Assert.AreEqual(StrokeRhythm.After.Nothing, StrokeRhythm.WhatFollows(1, StrokesPerBreath, StrokesPerFall));
        Assert.AreEqual(StrokeRhythm.After.Fall, StrokeRhythm.WhatFollows(3, StrokesPerBreath, StrokesPerFall));
        Assert.AreEqual(StrokeRhythm.After.Breath, StrokeRhythm.WhatFollows(6, StrokesPerBreath, StrokesPerFall));
        Assert.AreEqual(StrokeRhythm.After.Fall, StrokeRhythm.WhatFollows(9, StrokesPerBreath, StrokesPerFall));
    }
}
