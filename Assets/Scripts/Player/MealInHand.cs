using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// The hero eats and drinks: his hand brings the food to his mouth, and every mouthful fills him a little.
/// He can walk meanwhile, because the guards don't wait. Being caught ends the meal, and the mouthfuls he didn't take stay in the food.
/// This script knows only the time and the mouthfuls. The hand itself is shown by HeroHands.
/// </summary>
public class MealInHand : MonoBehaviour
{
    [SerializeField] private Hunger hunger;
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Seconds of one meal, from raising the hand until it is down again")]
    [SerializeField] private float mealSeconds = 3.2f;

    /// <summary>What he eats now, or null.</summary>
    public Meal Current { get; private set; }

    /// <summary>How much of this meal is done, from 0 to 1.</summary>
    public float Part { get; private set; }

    /// <summary>How many mouthfuls this meal has.</summary>
    public int Mouthfuls { get; private set; }

    public bool IsEating => Current != null;

    /// <summary>Raised when a meal starts. The sound listens to it.</summary>
    public event Action<Meal> Started;

    private void OnEnable()
    {
        playerCaught.Subscribe(StopEating);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(StopEating);
    }

    /// <summary>Starts a meal, if his mouth is not full.</summary>
    public void Eat(Meal meal)
    {
        if (!IsEating)
        {
            Current = meal;
            Mouthfuls = meal.MouthfulsLeft;
            Part = 0f;
            Started?.Invoke(meal);
            StartCoroutine(EatCurrent());
        }
    }

    private void StopEating()
    {
        StopAllCoroutines();
        Current = null;
    }

    private IEnumerator EatCurrent()
    {
        int taken = 0;
        while (Part < 1f)
        {
            yield return null;
            Part = Mathf.Min(1f, Part + Time.deltaTime / mealSeconds);
            // A slow frame can hold more than one mouthful.
            while (taken < MealMotion.Mouthfuls(Part, Mouthfuls))
            {
                taken++;
                hunger.Feed(Current.TakeMouthful());
            }
        }
        Current = null;
    }
}
