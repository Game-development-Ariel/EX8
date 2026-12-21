using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tells the player what a catch was: who caught him and how he knew, and what was lost with it. It listens to everyone who can lose
/// something, and writes one message after all of them.
/// </summary>
public class CatchReport : MonoBehaviour
{
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private LastCatch lastCatch;
    [SerializeField] private ThoughtLine thoughts;
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;

    [Tooltip("The cell of a level with a hidden way. Empty in the others, where he is brought back to his mattress every time")]
    [SerializeField] private HomeCell cell;

    [Tooltip("The hidden way of the level, or empty")]
    [SerializeField] private HiddenWay way;

    [Header("The words")]
    [SerializeField] private string backInTheCell = "Back in the cell.";
    [SerializeField] private string lostTheWay = "They found the shaft and closed it with stones.";
    [SerializeField] private string lostThings = "The guard took what I brought from this outing.";
    [SerializeField] private string lostFood = "He took the food I brought, and put it back.";
    [SerializeField] private string lostStones = "He put the stones back.";
    [SerializeField] private string lostNothing = "This time I carried nothing.";

    [Tooltip("Written between two sentences")]
    [SerializeField] private string gap = " ";

    [Tooltip("Seconds the message stays on the screen")]
    [SerializeField] private float seconds = 9f;

    private bool wasCaught;
    private bool wasInTheCell;
    private bool hasLostWay;
    private bool hasLostThings;
    private bool hasLostFood;
    private bool hasLostStones;

    private void OnEnable()
    {
        playerCaught.Subscribe(OnCaught);
        carrier.Taken += OnTaken;
        stash.Taken += OnTaken;
        if (way != null)
        {
            way.ClosedByGuard += OnClosed;
        }
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(OnCaught);
        carrier.Taken -= OnTaken;
        stash.Taken -= OnTaken;
        if (way != null)
        {
            way.ClosedByGuard -= OnClosed;
        }
    }

    private void OnTaken(Pickup thing)
    {
        if (thing.TryGetComponent(out Meal _))
        {
            hasLostFood = true;
        }
        else
        {
            hasLostThings = true;
        }
    }

    private void OnClosed(bool wasOpen)
    {
        hasLostWay |= wasOpen;
        hasLostStones |= !wasOpen;
    }

    private void OnCaught()
    {
        wasCaught = true;
        wasInTheCell = cell != null && cell.HeroIsInside;
    }

    // After everyone who listens to the catch, so all the losses are known.
    private void LateUpdate()
    {
        if (wasCaught)
        {
            thoughts.Show(string.Join(gap, Sentences()), seconds);
            wasCaught = hasLostWay = hasLostThings = hasLostFood = hasLostStones = false;
        }
    }

    private List<string> Sentences()
    {
        var sentences = new List<string>();
        AddIf(sentences, lastCatch.Reason.Length > 0, lastCatch.Reason);
        AddIf(sentences, !wasInTheCell, backInTheCell);
        int before = sentences.Count;
        AddIf(sentences, hasLostWay, lostTheWay);
        AddIf(sentences, hasLostThings, lostThings);
        AddIf(sentences, hasLostFood, lostFood);
        AddIf(sentences, hasLostStones, lostStones);
        AddIf(sentences, sentences.Count == before, lostNothing);
        return sentences;
    }

    private static void AddIf(List<string> sentences, bool isTrue, string sentence)
    {
        if (isTrue)
        {
            sentences.Add(sentence);
        }
    }
}
