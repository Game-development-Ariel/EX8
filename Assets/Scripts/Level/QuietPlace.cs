using UnityEngine;

/// <summary>
/// A place to pray: the mattress and the hiding places, marked with the sign the captives before him scratched on the wall.
/// Holding the action key here is a prayer, and letting go of it begins the prayer again. While he can't pray the place is locked,
/// and its words say why. When his hope is full there is nothing to do here.
/// The rules of the prayer itself are in Prayer, on the hero.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class QuietPlace : MonoBehaviour
{
    [SerializeField] private Prayer prayer;

    [Tooltip("The words while it is too early for another prayer")]
    [SerializeField] private string wordsWhenTooSoon = "I can pray again in a little while";

    [Tooltip("The words while a guard is close")]
    [SerializeField] private string wordsWhenNotQuiet = "A guard is too close. It is not quiet here";

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        interactable.Memory = WorkMemory.LostWhenReleased;
    }

    private void OnEnable()
    {
        interactable.Used += prayer.Pray;
    }

    private void OnDisable()
    {
        interactable.Used -= prayer.Pray;
    }

    private void Update()
    {
        interactable.enabled = prayer.HasToWait || !prayer.IsNotNeeded;
        if (prayer.HasToWait)
        {
            interactable.Lock(wordsWhenTooSoon);
        }
        else if (prayer.IsQuiet())
        {
            interactable.Unlock();
        }
        else
        {
            if (interactable.IsBeingHeld)
            {
                interactable.Forget();
                prayer.CutShort();
            }
            interactable.Lock(wordsWhenNotQuiet);
        }
    }
}
