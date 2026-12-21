using NUnit.Framework;

/// <summary>Tests of the music's rules: one quiet bed, one leading voice at a time, and silence under the blows.</summary>
public class MusicMixTests
{
    private const float Tolerance = 0.0001f;

    // The volumes of the map simulation, after the volume of all its music.
    private const float TunnelAlone = 0.42f * 0.8f;
    private const float HuntedAlone = 0.6f * 0.8f;
    private const float ChaseAlone = 0.7f * 0.8f;
    private const float PrayerAlone = 0.3f * 0.8f;
    private const float VerseAlone = 0.85f * 0.8f;
    private const float LeftInPrayer = 0.15f;
    private const float LeftWhileReading = 0.4f;

    // This much fear makes the layer of a close guard full.
    private const float FullFear = 0.7f;

    private static readonly HeardMoment Calm = new HeardMoment();

    [Test]
    public void WhenNothingHappensOnlyTheTunnelIsHeard()
    {
        Assert.AreEqual(TunnelAlone, MusicMix.Tunnel(Calm, 0f, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Hunted(Calm, 0f, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Chase(Calm, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Prayer(Calm), Tolerance);
        Assert.AreEqual(0f, MusicMix.Breathing(Calm, 0f, 0f), Tolerance);
    }

    [Test]
    public void ACloseGuardTakesHalfOfTheTunnel()
    {
        Assert.AreEqual(TunnelAlone / 2f, MusicMix.Tunnel(Calm, FullFear, 0f), Tolerance);
        Assert.AreEqual(HuntedAlone, MusicMix.Hunted(Calm, FullFear, 0f), Tolerance);
        Assert.AreEqual(HuntedAlone / 2f, MusicMix.Hunted(Calm, 0.45f, 0f), Tolerance);
    }

    [Test]
    public void InAChaseOnlyTheChaseIsHeard()
    {
        Assert.AreEqual(ChaseAlone, MusicMix.Chase(Calm, 1f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Tunnel(Calm, 1f, 1f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Hunted(Calm, 1f, 1f), Tolerance);
        Assert.AreEqual(0f, MusicMix.CameraHum(Calm, 1f), Tolerance);
    }

    [Test]
    public void TheChaseFallsSlowlyAfterItIsOver()
    {
        Assert.AreEqual(1f, MusicMix.NextChase(true, 0f, 0.1f), Tolerance);
        Assert.AreEqual(0.5f, MusicMix.NextChase(false, 1f, 1.25f), Tolerance);
        Assert.AreEqual(0f, MusicMix.NextChase(false, 0.1f, 10f), Tolerance);
    }

    [Test]
    public void APrayerPutsEverythingElseBack()
    {
        var praying = new HeardMoment { IsPraying = true };

        Assert.AreEqual(PrayerAlone, MusicMix.Prayer(praying), Tolerance);
        Assert.AreEqual(TunnelAlone * LeftInPrayer, MusicMix.Tunnel(praying, 0f, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Hunted(praying, FullFear, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.CameraHum(praying, 0f), Tolerance);
    }

    [Test]
    public void AVerseIsLouderThanAPrayerAndIsHeardAfterTheEndToo()
    {
        Assert.AreEqual(VerseAlone, MusicMix.Prayer(new HeardMoment { HasVerse = true }), Tolerance);
        Assert.AreEqual(VerseAlone, MusicMix.Prayer(new HeardMoment { HasVerse = true, DayIsOver = true }), Tolerance);
        Assert.AreEqual(0f, MusicMix.Chase(new HeardMoment { HasVerse = true }, 1f), Tolerance);
    }

    [Test]
    public void UnderTheBlowsAndAfterTheEndThereIsNoMusic()
    {
        foreach (HeardMoment silent in new[] { new HeardMoment { IsBeaten = true, IsInDespair = true }, new HeardMoment { DayIsOver = true, IsInDespair = true } })
        {
            Assert.AreEqual(0f, MusicMix.Tunnel(silent, 0f, 0f), Tolerance);
            Assert.AreEqual(0f, MusicMix.Hunted(silent, 1f, 0f), Tolerance);
            Assert.AreEqual(0f, MusicMix.Chase(silent, 1f), Tolerance);
            Assert.AreEqual(0f, MusicMix.Prayer(silent), Tolerance);
            Assert.AreEqual(0f, MusicMix.Breathing(silent, 0f, 0f), Tolerance);
            Assert.AreEqual(0f, MusicMix.CameraHum(silent, 0f), Tolerance);
        }
    }

    [Test]
    public void WhileHeReadsTheMusicIsFarAway()
    {
        var reading = new HeardMoment { IsReading = true };

        Assert.AreEqual(TunnelAlone * LeftWhileReading, MusicMix.Tunnel(reading, 0f, 0f), Tolerance);
        Assert.AreEqual(ChaseAlone * LeftWhileReading, MusicMix.Chase(reading, 1f), Tolerance);
    }

    [Test]
    public void HisBreathIsHeardOnlyInDespairAndAlone()
    {
        var despair = new HeardMoment { IsInDespair = true };

        Assert.AreEqual(0.25f, MusicMix.Breathing(despair, 0f, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Breathing(despair, FullFear, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.Breathing(despair, 0f, 1f), Tolerance);
    }

    [Test]
    public void TheCameraIsQuietWithoutPower()
    {
        Assert.AreEqual(0.22f, MusicMix.CameraHum(Calm, 0f), Tolerance);
        Assert.AreEqual(0f, MusicMix.CameraHum(new HeardMoment { PowerIsOut = true }, 0f), Tolerance);
    }

    [Test]
    public void AFadePassesMostOfTheWayInItsTimeAndNeverMoreThanAll()
    {
        // After one fade time e to the power of -2.5 of the way is left.
        Assert.AreEqual(1f - 0.0821f, MusicMix.Follow(0f, 1f, 2f, 2f), 0.001f);
        Assert.AreEqual(1f, MusicMix.Follow(0f, 1f, 2f, 1000f), Tolerance);
        Assert.AreEqual(0.4f, MusicMix.Follow(0.4f, 1f, 2f, 0f), Tolerance);
    }
}
