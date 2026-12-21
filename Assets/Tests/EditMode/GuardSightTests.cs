using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the guard's eyes: what is inside the cone of the flashlight, and how the exposure fills and empties.</summary>
public class GuardSightTests
{
    private const float Tolerance = 0.0001f;
    private const float Range = 10f;
    private const float SpotAngle = 60f;
    private const float SecondsNear = 0.2f;
    private const float SecondsFar = 1f;
    private const float SecondsToForget = 2f;

    [Test]
    public void APlaceStraightAheadAndCloseIsSeen()
    {
        Assert.IsTrue(GuardSight.InCone(Vector3.forward, Vector3.forward * 5f, Range, SpotAngle));
    }

    [Test]
    public void APlaceBeyondTheRangeIsNotSeen()
    {
        Assert.IsFalse(GuardSight.InCone(Vector3.forward, Vector3.forward * 11f, Range, SpotAngle));
    }

    [Test]
    public void APlaceToTheSideOfTheConeIsNotSeen()
    {
        // 45 degrees to the side, while the cone allows 30 to each side.
        Vector3 toPlace = new Vector3(1f, 0f, 1f) * 3f;

        Assert.IsFalse(GuardSight.InCone(Vector3.forward, toPlace, Range, SpotAngle));
    }

    [Test]
    public void APlaceBehindTheGuardIsNotSeen()
    {
        Assert.IsFalse(GuardSight.InCone(Vector3.forward, Vector3.back * 2f, Range, SpotAngle));
    }

    [Test]
    public void TheHeadCanBeAboveTheConeWhileTheChestIsInIt()
    {
        // A light low and close: the head is above the cone, and the chest, lower down, is inside it.
        // This is why the guard looks for every part of the body and not only for the head.
        const float lowLightAngle = 30f;
        Vector3 down = Quaternion.Euler(lowLightAngle, 0f, 0f) * Vector3.forward;
        Vector3 toHead = new Vector3(0f, 0.3f, 1f);
        Vector3 toChest = new Vector3(0f, -0.4f, 1f);

        Assert.IsFalse(GuardSight.InCone(down, toHead, Range, SpotAngle));
        Assert.IsTrue(GuardSight.InCone(down, toChest, Range, SpotAngle));
    }

    [Test]
    public void SeenRightInFrontFillsInTheNearTime()
    {
        float exposure = GuardSight.NextExposure(0f, true, 0f, SecondsNear, SecondsFar, SecondsToForget, SecondsNear / 2f);

        Assert.AreEqual(0.5f, exposure, Tolerance);
    }

    [Test]
    public void SeenFarAwayFillsSlower()
    {
        float near = GuardSight.NextExposure(0f, true, 0f, SecondsNear, SecondsFar, SecondsToForget, 0.1f);
        float far = GuardSight.NextExposure(0f, true, 1f, SecondsNear, SecondsFar, SecondsToForget, 0.1f);

        Assert.That(far, Is.LessThan(near));
    }

    [Test]
    public void NotSeenEmptiesInTheForgetTime()
    {
        float exposure = GuardSight.NextExposure(1f, false, 0f, SecondsNear, SecondsFar, SecondsToForget, SecondsToForget / 4f);

        Assert.AreEqual(0.75f, exposure, Tolerance);
    }

    [Test]
    public void TheExposureStaysBetweenZeroAndOne()
    {
        Assert.AreEqual(1f, GuardSight.NextExposure(0.9f, true, 0f, SecondsNear, SecondsFar, SecondsToForget, 5f), Tolerance);
        Assert.AreEqual(0f, GuardSight.NextExposure(0.1f, false, 0f, SecondsNear, SecondsFar, SecondsToForget, 5f), Tolerance);
    }

    [Test]
    public void AGuardFeelsSomeoneCloseInFrontOfHimOrBesideHimButNotBehindHim()
    {
        const float Distance = 1.6f;

        Assert.IsTrue(GuardSight.Feels(Vector3.forward, Vector3.forward, Distance));
        Assert.IsTrue(GuardSight.Feels(Vector3.forward, Vector3.right, Distance));
        Assert.IsFalse(GuardSight.Feels(Vector3.forward, Vector3.back, Distance));
        Assert.IsFalse(GuardSight.Feels(Vector3.forward, Vector3.forward * 2f, Distance));
    }

    [Test]
    public void AFacingIsCountedFromTheNorthToTheEast()
    {
        const float East = 90f;

        Assert.AreEqual(0f, GuardSight.FacingOf(Vector3.forward), Tolerance);
        Assert.AreEqual(East, GuardSight.FacingOf(Vector3.right * 3f), Tolerance);
        Assert.AreEqual(-East, GuardSight.FacingOf(Vector3.left), Tolerance);
    }
}
