using UnityEngine;

/// <summary>
/// The change from one held thing to another, with no Unity objects, so it can be tested: the hand goes down with the old thing,
/// and comes up with the new one. Only a lever is taken and left at once, because the hand is on its handle.
/// </summary>
public class HeldSwap
{
    // How much of the way the hand goes in one second.
    private const float DownPerSecond = 5f;
    private const float UpPerSecond = 4f;

    /// <summary>What is in his hand now. At first nothing.</summary>
    public HeldThing Shown { get; private set; }

    /// <summary>How high the hand is: 0 is under the edge of the view, 1 is in its place.</summary>
    public float Raised { get; private set; }

    /// <summary>Goes on toward what he should hold.</summary>
    public void Step(HeldThing wanted, float seconds)
    {
        if (wanted == Shown)
        {
            Raised = Mathf.Min(1f, Raised + seconds * UpPerSecond);
            return;
        }
        Raised -= seconds * DownPerSecond;
        if (Raised <= 0f || wanted == HeldThing.Lever || Shown == HeldThing.Lever)
        {
            Raised = 0f;
            Shown = wanted;
        }
    }
}
