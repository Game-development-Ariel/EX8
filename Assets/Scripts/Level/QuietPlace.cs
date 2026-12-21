using UnityEngine;

/// <summary>
/// A place to pray: the mattress and the hiding places, marked with the sign the captives before him scratched on the wall.
/// Holding the action key here is a prayer. While a guard is close the place is locked, and its words say why.
/// The rules of the prayer itself are in Prayer, on the hero.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class QuietPlace : MonoBehaviour
{
    [SerializeField] private Prayer prayer;

    private Interactable interactable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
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
        if (prayer.IsQuiet())
        {
            interactable.Unlock();
        }
        else
        {
            interactable.Lock();
        }
    }
}
