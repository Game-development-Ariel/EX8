using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The eating key. The hero eats and drinks when he chooses: from what he carries, or at home from what he hid there.
/// This is his choice: to eat now, or to keep the food for a hungrier hour. The movement of the hand is in MealInHand.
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
        // While the game is paused the key does nothing.
        if (Time.timeScale <= 0f || !eatAction.WasPressedThisFrame())
        {
            return;
        }
        Meal meal = Next;
        if (meal != null)
        {
            hand.Eat(meal);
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
