using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The eating key. The hero eats and drinks when he chooses: from what he carries, or at home from what he hid there.
/// This is his choice: to eat now, or to keep the food for a hungrier hour. What he finished is gone. The movement of the hand is in MealInHand.
/// </summary>
public class Eating : MonoBehaviour
{
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;
    [Tooltip("Where he can eat from what he hid: the mattress, or the box")]
    [SerializeField] private HeroPlace stashPlace;
    [SerializeField] private MealInHand hand;

    [Tooltip("The eating key. R by default")]
    [SerializeField] private InputAction eatAction = new InputAction(type: InputActionType.Button);

    // What he eats now, until it is put away.
    private Meal current;

    /// <summary>What he eats right now, or null.</summary>
    public Meal Current => hand.IsEating ? current : null;

    /// <summary>True when the next thing to eat is from the box and not from what he carries.</summary>
    public bool EatsFromStash => FirstWithFood(carrier.Things) == null;

    /// <summary>What the key eats now, or null: he has nothing here, he ate it all, or his mouth is full.</summary>
    public Meal Next
    {
        get
        {
            if (hand.IsEating)
            {
                return null;
            }
            Meal carried = FirstWithFood(carrier.Things);
            return carried != null || !stashPlace.HeroIsThere ? carried : FirstWithFood(stash.Things);
        }
    }

    private void Awake()
    {
        if (eatAction.bindings.Count == 0)
        {
            eatAction.AddBinding(DefaultKeys.Eat);
            eatAction.AddBinding(DefaultKeys.PadEat);
        }
    }

    private void OnEnable()
    {
        eatAction.Enable();
    }

    private void OnDisable()
    {
        eatAction.Disable();
    }

    private void Update()
    {
        if (current != null && !hand.IsEating)
        {
            PutAway(current);
            current = null;
        }
        // While the game is paused the key does nothing.
        if (Time.timeScale <= 0f || !eatAction.WasPressedThisFrame())
        {
            return;
        }
        Meal meal = Next;
        if (meal != null)
        {
            current = meal;
            hand.Eat(meal);
        }
    }

    private void PutAway(Meal meal)
    {
        // A catch can stop him in the middle, and then the rest of it stays.
        if (meal.MouthfulsLeft <= 0)
        {
            Pickup thing = meal.GetComponent<Pickup>();
            carrier.Remove(thing);
            stash.Remove(thing);
        }
    }

    private static Meal FirstWithFood(IReadOnlyList<Pickup> things)
    {
        foreach (Pickup thing in things)
        {
            if (thing.TryGetComponent(out Meal meal) && meal.MouthfulsLeft > 0)
            {
                return meal;
            }
        }
        return null;
    }
}
