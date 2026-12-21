using UnityEngine;

/// <summary>
/// Remembers why the hero was caught the last time. Whoever catches him (a guard, a camera, the cell check, the ears at the
/// tunnel) writes the reason here just before raising PlayerCaught, and the round shows it, so the player learns from every catch.
/// </summary>
public class LastCatch : MonoBehaviour
{
    /// <summary>The reason in the hero's words, for example "a guard saw me".</summary>
    public string Reason { get; private set; } = "";

    public void Remember(string reason)
    {
        Reason = reason;
    }
}
