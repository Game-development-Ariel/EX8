using UnityEngine;

/// <summary>
/// A thing the hero takes with the action key: food, water, a cable, the bulb of the broken lamp.
/// When it is taken its shape is hidden and the hero carries it. If he is caught before he hides it under his mattress,
/// the guards put it back, and it can be taken again.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class Pickup : MonoBehaviour
{
    [SerializeField] private ItemKind kind;

    [Tooltip("The shape of the thing. It is hidden while the hero has it")]
    [SerializeField] private GameObject shape;

    [Tooltip("The hero's Carrier, which holds what he took")]
    [SerializeField] private Carrier carrier;

    private Interactable interactable;

    public ItemKind Kind => kind;

    /// <summary>True while the thing lies in its place, and the hero can take it.</summary>
    public bool IsInItsPlace => interactable.enabled;

    /// <summary>True for food that he finished. What is not food is never eaten.</summary>
    public bool IsEaten => TryGetComponent(out Meal meal) && meal.MouthfulsLeft <= 0;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Take;
    }

    private void OnDisable()
    {
        interactable.Used -= Take;
    }

    private void Take()
    {
        shape.SetActive(false);
        carrier.Take(this);
    }

    /// <summary>The hero was caught with it: it is back in its place, and can be taken again.</summary>
    public void PutBack()
    {
        shape.SetActive(true);
        interactable.enabled = true;
    }
}
