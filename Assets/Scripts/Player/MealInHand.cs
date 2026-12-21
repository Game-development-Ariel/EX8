using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The hero eats and drinks: his hand brings the food to his mouth, and every mouthful fills him a little.
/// He can walk meanwhile, because the guards don't wait. When he takes water while he still eats, he drinks right after.
/// Being caught ends the meal, and the mouthfuls he didn't take are lost.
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

    private readonly Queue<Meal> waiting = new Queue<Meal>();
    private Meal current;

    private void OnEnable()
    {
        playerCaught.Subscribe(StopEating);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(StopEating);
    }

    public void Eat(Meal meal)
    {
        waiting.Enqueue(meal);
        if (current == null)
        {
            StartCoroutine(EatEverything());
        }
    }

    private void StopEating()
    {
        StopAllCoroutines();
        waiting.Clear();
        if (current != null)
        {
            current.ShapeInHand.gameObject.SetActive(false);
            current = null;
        }
    }

    private IEnumerator EatEverything()
    {
        while (waiting.Count > 0)
        {
            current = waiting.Dequeue();
            yield return EatOne(current);
            current = null;
        }
    }

    private IEnumerator EatOne(Meal meal)
    {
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
            Pose(meal, part, taken, count);
            yield return null;
        }
        while (taken < count)
        {
            taken++;
            hunger.Feed(meal.TakeMouthful());
        }
        meal.ShapeInHand.gameObject.SetActive(false);
    }

    private void Pose(Meal meal, float part, int taken, int count)
    {
        float raised = MealMotion.Raised(part);
        // One soft push toward the mouth for every mouthful.
        float push = raised * nod * Mathf.Abs(Mathf.Sin(part * (count + 1) * Mathf.PI));
        meal.ShapeInHand.localPosition = Vector3.Lerp(placeWhenDown, meal.PlaceAtMouth, raised) + Vector3.up * push;
        meal.ShapeInHand.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(meal.TurnAtMouth), raised);
        if (meal.Shrinks != null)
        {
            meal.Shrinks.localScale = Vector3.one * MealMotion.SizeLeft(taken, count, smallestSize);
        }
    }
}
