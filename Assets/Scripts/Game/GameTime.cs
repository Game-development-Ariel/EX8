using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stops the time of the game. A few things can stop it together (the pause window, the journal, a verse in the air),
/// and it moves again only when all of them let it go. Nothing else in the game touches Time.timeScale.
/// </summary>
public static class GameTime
{
    private static readonly HashSet<object> stoppers = new HashSet<object>();

    // The speed before the first one stopped the time. The tests run the game faster than 1.
    private static float speed = 1f;

    public static bool IsStopped => stoppers.Count > 0;

    public static void Stop(object who)
    {
        if (!IsStopped)
        {
            speed = Time.timeScale;
        }
        stoppers.Add(who);
        // With a time scale of 0 nothing that uses Time.deltaTime moves: the guards, the film, the hero.
        Time.timeScale = 0f;
    }

    /// <summary>This one doesn't need the time to stand any more.</summary>
    public static void Go(object who)
    {
        if (stoppers.Remove(who) && !IsStopped)
        {
            Time.timeScale = speed;
        }
    }
}
