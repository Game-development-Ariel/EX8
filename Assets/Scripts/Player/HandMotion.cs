using UnityEngine;

/// <summary>
/// The places and the movements of the hero's hands, with no Unity objects, so they can be tested. The numbers are the simulation's.
/// Places are in meters, as seen from his head: x is right, y is up, z is forward. How far he walked is in meters too.
/// </summary>
public static class HandMotion
{
    // ---- the places
    private static readonly Vector3 RightPlace = new Vector3(0.2f, -0.2f, 0.46f);
    private static readonly Vector3 LeftPlace = new Vector3(-0.21f, -0.25f, 0.4f);
    private static readonly Vector3 DownPlace = new Vector3(0.2f, -0.62f, 0.4f);
    private static readonly Vector3 CrawlPlace = new Vector3(0.17f, -0.26f, 0.44f);
    private static readonly Vector3 SpadePlace = new Vector3(0.09f, -0.19f, 0.3f);
    // The spade comes up from this far under its place.
    private const float SpadeComesFrom = 0.4f;

    // ---- the swing with the steps
    private const float SwingPerMeter = 2.5f;
    private const float SwingForward = 0.028f;
    private const float SwingUp = 0.008f;
    private const float CrawlForward = 0.1f;
    private const float CrawlUp = 0.045f;
    // A hand that holds something swings only this part.
    private const float SwingWhenFull = 0.25f;

    // ---- the empty hand that reaches for what he works on
    private static readonly Vector3 Reaching = new Vector3(-0.07f, 0.06f, 0.12f);

    // ---- the left hand goes under the view between standing and crawling. At the middle of the way it is half of this lower
    private const float LeftDipsBetween = 0.5f;
    private const float Middle = 0.5f;

    // ---- the spade: how it is held, and how far a stroke moves it. The turns are in radians, like in the simulation
    private const float SpadeTilt = 0.42f;
    private const float SpadeSide = 0.3f;
    private const float StrikeForward = 0.1f;
    private const float StrikeUp = 0.03f;
    private const float StrikeTilt = 0.16f;

    // ---- the mouth
    private static readonly Vector3 BreadAtMouth = new Vector3(0.04f, -0.17f, 0.33f);
    private static readonly Vector3 WaterAtMouth = new Vector3(0.05f, -0.06f, 0.4f);
    private const float BreadTurn = 0.26f;
    private const float WaterTurn = 1.83f;

    /// <summary>The swing of the hands after a walk of this length: from -1 to 1.</summary>
    public static float Swing(float walked)
    {
        return Mathf.Sin(walked * SwingPerMeter);
    }

    /// <summary>How the swing moves a hand. When he crawls the hands go forward on the floor, one after the other.</summary>
    public static Vector3 Step(float swing, bool crawls)
    {
        return crawls
            ? new Vector3(0f, Mathf.Max(0f, swing) * CrawlUp, swing * CrawlForward)
            : new Vector3(0f, Mathf.Abs(swing) * SwingUp, swing * SwingForward);
    }

    /// <summary>The right hand and what it holds, without a meal and without the spade. reach is how much he reaches for his work, 0 to 1.</summary>
    public static HandPose Right(HeldThing held, float raised, float swing, bool crawls, float reach)
    {
        bool isBare = held == HeldThing.Empty || held == HeldThing.Flat;
        Vector3 place = Vector3.Lerp(DownPlace, held == HeldThing.Flat ? CrawlPlace : RightPlace, Mathf.SmoothStep(0f, 1f, raised));
        place += Step(isBare ? swing : swing * SwingWhenFull, crawls);
        if (held == HeldThing.Empty)
        {
            place += Reaching * reach;
        }
        return new HandPose(place, Quaternion.identity);
    }

    /// <summary>The hand that brings food to his mouth. The hand starts from its place, and part is how much of the meal is done, 0 to 1.</summary>
    public static HandPose AtMouth(HeldThing food, Vector3 from, float part, int mouthfuls)
    {
        bool isWater = food == HeldThing.Water;
        float close = MealMotion.Raised(part);
        // One soft push toward the mouth for every mouthful: up, and closer.
        float push = MealMotion.Push(part, mouthfuls);
        Vector3 place = Vector3.Lerp(from, isWater ? WaterAtMouth : BreadAtMouth, close) + new Vector3(0f, push, -push);
        return new HandPose(place, Turned(isWater ? WaterTurn : BreadTurn, 0f, 0f, close));
    }

    /// <summary>Both hands on the spade. strike and twist come from SpadeStroke, and are 0 when he only holds it.</summary>
    public static HandPose Spade(float raised, float strike, float twist)
    {
        Vector3 place = SpadePlace + Vector3.down * ((1f - Mathf.SmoothStep(0f, 1f, raised)) * SpadeComesFrom);
        place += new Vector3(0f, StrikeUp, StrikeForward) * strike;
        return new HandPose(place, Turned(SpadeTilt - strike * StrikeTilt, SpadeSide, twist, 1f));
    }

    /// <summary>The left hand. low is how much he already crawls: 0 stands, 1 is on his knees.</summary>
    public static Vector3 Left(float low, float swing, bool crawls)
    {
        Vector3 place = IsFlat(low) ? new Vector3(-CrawlPlace.x, CrawlPlace.y, CrawlPlace.z) : LeftPlace;
        place += Vector3.down * (Mathf.Min(low, 1f - low) * LeftDipsBetween);
        // One hand against the other.
        return place + Step(-swing, crawls);
    }

    /// <summary>True when the left hand is already the flat one, on the floor.</summary>
    public static bool IsFlat(float low)
    {
        return low >= Middle;
    }

    /// <summary>A turn that is written like in the simulation. There forward is -Z, so the turns around x and y go the other way here.</summary>
    private static Quaternion Turned(float x, float y, float z, float part)
    {
        return Quaternion.Euler(new Vector3(-x, -y, z) * (Mathf.Rad2Deg * part));
    }
}
