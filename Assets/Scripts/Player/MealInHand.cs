using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// The hero eats and drinks: his hand brings the food to his mouth, and every mouthful fills him a little.
/// He can walk meanwhile, because the guards don't wait. Being caught ends the meal, and the mouthfuls he didn't take stay in the food.
/// </summary>
public class MealInHand : MonoBehaviour
{
    [SerializeField] private Hunger hunger;
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Seconds of one meal, from raising the hand until it is down again")]
    [SerializeField] private float mealSeconds = 3.2f;

    [Tooltip("Where the food is when the hand is down, as seen from the head: under the edge of the view")]
    [SerializeField] private Vector3 placeWhenDown = new Vector3(0.2f, -0.55f, 0.45f);

    [Tooltip("How far the food moves at every mouthful, in meters")]
    [SerializeField] private float nod = 0.02f;

    [Tooltip("The size of the food after the last mouthful, as a part of its first size")]
    [Range(0f, 1f)]
    [SerializeField] private float smallestSize = 0.45f;

    private Meal current;

    public bool IsEating => current != null;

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
            current = meal;
            Started?.Invoke(meal);
            StartCoroutine(EatCurrent());
        }
    }

    private void StopEating()
    {
        StopAllCoroutines();
        if (current != null)
        {
            current.ShapeInHand.gameObject.SetActive(false);
            current = null;
        }
    }

    private IEnumerator EatCurrent()
    {
        Meal meal = current;
        int count = meal.MouthfulsLeft;
        int taken = 0;
        meal.ShapeInHand.gameObject.SetActive(true);
        for (float seconds = 0f; seconds < mealSeconds; seconds += Time.deltaTime)
        {
            float part = seconds / mealSeconds;
            // A slow frame can hold more than one mouthful.
            while (taken < MealMotion.Mouthfuls(part, count))
            {
                taken++;
                hunger.Feed(meal.TakeMouthful());
            }
            Pose(meal, part, count);
            yield return null;
        }
        while (taken < count)
        {
            taken++;
            hunger.Feed(meal.TakeMouthful());
        }
        meal.ShapeInHand.gameObject.SetActive(false);
        current = null;
    }

    private void Pose(Meal meal, float part, int count)
    {
        float raised = MealMotion.Raised(part);
        // One soft push toward the mouth for every mouthful.
        float push = raised * nod * Mathf.Abs(Mathf.Sin(part * (count + 1) * Mathf.PI));
        meal.ShapeInHand.localPosition = Vector3.Lerp(placeWhenDown, meal.PlaceAtMouth, raised) + Vector3.up * push;
        meal.ShapeInHand.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(meal.TurnAtMouth), raised);
        if (meal.Shrinks != null)
        {
            meal.Shrinks.localScale = Vector3.one * MealMotion.SizeLeft(meal.MouthfulsTaken, meal.Mouthfuls, smallestSize);
        }
    }
}
