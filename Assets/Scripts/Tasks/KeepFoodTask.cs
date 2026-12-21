using UnityEngine;

/// <summary>
/// The task of putting the food in the box of his cell. He may also eat all of it on the way: then nothing is left to keep,
/// the task is over, and the hope of bringing something home is lost. Food that a guard took back makes the task undone again.
/// </summary>
public class KeepFoodTask : LevelTask
{
    [Tooltip("The food of the day")]
    [SerializeField] private Pickup[] food = new Pickup[0];

    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;

    [Tooltip("The box, which he uses to put the food in")]
    [SerializeField] private Interactable box;

    [Tooltip("His thought when he ate what was on him, and something is already in the box")]
    [SerializeField] private string thoughtWhenPartIsLeft = "What is left is kept in the box.";

    [Tooltip("His thought when he ate everything on the way")]
    [SerializeField] private string thoughtWhenAllIsEaten = "I ate and drank it all on the way. Nothing is left to keep.";

    // True when he took all the food and put it in the box, and did not only eat it.
    private bool wasPutIn;

    public override bool IsDone => WasAllTaken() && !HasFoodOnHim();

    public override int HopeWhenDone => wasPutIn ? base.HopeWhenDone : 0;

    public override string ThoughtWhenDone
    {
        get
        {
            if (wasPutIn)
            {
                return base.ThoughtWhenDone;
            }
            return stash.HasFood ? thoughtWhenPartIsLeft : thoughtWhenAllIsEaten;
        }
    }

    private void OnEnable()
    {
        box.Used += Remember;
    }

    private void OnDisable()
    {
        box.Used -= Remember;
    }

    private void Remember()
    {
        wasPutIn = WasAllTaken();
    }

    private void Update()
    {
        // A guard put food back in its place, so everything begins again.
        wasPutIn = wasPutIn && WasAllTaken();
    }

    private bool WasAllTaken()
    {
        foreach (Pickup thing in food)
        {
            if (thing.IsInItsPlace)
            {
                return false;
            }
        }
        return true;
    }

    private bool HasFoodOnHim()
    {
        foreach (Pickup thing in food)
        {
            if (carrier.Has(thing))
            {
                return true;
            }
        }
        return false;
    }
}
