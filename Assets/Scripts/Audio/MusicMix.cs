using UnityEngine;

/// <summary>
/// The rules of the music: how loud every layer is in a moment. One quiet bed (the tunnel), and one leading voice over it:
/// a guard who comes close, a chase, or a prayer. It has no Unity objects, so it can be tested.
/// fear is how much his heart feels (HeartRules), and chase is 1 while somebody runs after him and falls slowly to 0 after it.
/// </summary>
public static class MusicMix
{
    /// <summary>All the music is played at this part of its volume, so the steps and the work are heard over it.</summary>
    public const float MusicVolume = 0.8f;

    private const float SecondsToForgetChase = 2.5f;

    // The layer of a close guard starts at this much fear, and is full after this much more.
    private const float HuntStartsAt = 0.2f;
    private const float HuntGrowsFor = 0.5f;

    // How loud every layer is at its loudest.
    private const float TunnelLoudest = 0.42f;
    private const float HuntedLoudest = 0.6f;
    private const float ChaseLoudest = 0.7f;
    private const float PrayerWhilePraying = 0.3f;
    private const float PrayerWithVerse = 0.85f;
    private const float BreathingLoudest = 0.25f;
    private const float CameraHumLoudest = 0.22f;

    // The bed steps back for the others: by this part for a close guard, and to this part for a prayer.
    private const float TunnelLostToHunt = 0.5f;
    private const float TunnelLeftInPrayer = 0.15f;

    // What is left of the music while he reads.
    private const float LeftWhileReading = 0.4f;

    // In one fade time a layer passes most of the way: the way that is left gets smaller by e this many times.
    private const float FadeSharpness = 2.5f;

    /// <summary>The chase after some seconds: full while it goes on, and falling slowly after it.</summary>
    public static float NextChase(bool isChased, float chase, float seconds)
    {
        return isChased ? 1f : Mathf.Max(0f, chase - seconds / SecondsToForgetChase);
    }

    public static float Tunnel(HeardMoment moment, float fear, float chase)
    {
        float leftInPrayer = moment.HasWords ? TunnelLeftInPrayer : 1f;
        return TunnelLoudest * (1f - chase) * (1f - TunnelLostToHunt * Closeness(fear)) * leftInPrayer * World(moment);
    }

    public static float Hunted(HeardMoment moment, float fear, float chase)
    {
        return moment.HasWords ? 0f : HuntedLoudest * Closeness(fear) * (1f - chase) * World(moment);
    }

    public static float Chase(HeardMoment moment, float chase)
    {
        return moment.HasVerse ? 0f : ChaseLoudest * chase * World(moment);
    }

    public static float Prayer(HeardMoment moment)
    {
        if (moment.IsSilent || !moment.HasWords)
        {
            return 0f;
        }
        return MusicVolume * (moment.HasVerse ? PrayerWithVerse : PrayerWhilePraying);
    }

    /// <summary>His breath is heard only when the hope is almost gone and nobody is near. It is his body and not music.</summary>
    public static float Breathing(HeardMoment moment, float fear, float chase)
    {
        bool isHeard = moment.IsInDespair && !moment.HasWords && !moment.IsSilent;
        return isHeard ? BreathingLoudest * (1f - chase) * (1f - Closeness(fear)) : 0f;
    }

    /// <summary>The hum of a security camera right next to it.</summary>
    public static float CameraHum(HeardMoment moment, float chase)
    {
        bool isHeard = !moment.PowerIsOut && !moment.HasWords && !moment.IsSilent;
        return isHeard ? CameraHumLoudest * (1f - chase) : 0f;
    }

    /// <summary>Moves a volume toward the one that is wanted: fast at first, and slower as it comes close.</summary>
    public static float Follow(float volume, float wanted, float fadeSeconds, float seconds)
    {
        return Mathf.Lerp(volume, wanted, 1f - Mathf.Exp(-seconds * FadeSharpness / fadeSeconds));
    }

    // What the whole world is played at: nothing under the blows, less while he reads.
    private static float World(HeardMoment moment)
    {
        if (moment.IsSilent)
        {
            return 0f;
        }
        return MusicVolume * (moment.IsReading ? LeftWhileReading : 1f);
    }

    private static float Closeness(float fear)
    {
        return Mathf.Clamp01((fear - HuntStartsAt) / HuntGrowsFor);
    }
}
