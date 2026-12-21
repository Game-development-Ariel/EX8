using UnityEngine;

/// <summary>What is heard when he eats and drinks: a crunch for every bite, always in the same order, and for water the cap and then a swallow.</summary>
public class MealSounds : MonoBehaviour
{
    [SerializeField] private MealInHand hand;
    [SerializeField] private GameEvent biteTaken;
    [SerializeField] private GameEvent gulpTaken;
    [SerializeField] private Voices voices;

    [Tooltip("The bites, in the order they are heard in one meal")]
    [SerializeField] private SoundSet bites = new SoundSet();
    [SerializeField] private SoundSet swallows = new SoundSet();
    [SerializeField] private SoundSet bottleOpens = new SoundSet();

    private int bitesInMeal;

    private void OnEnable()
    {
        hand.Started += StartMeal;
        biteTaken.Subscribe(Bite);
        gulpTaken.Subscribe(Swallow);
    }

    private void OnDisable()
    {
        hand.Started -= StartMeal;
        biteTaken.Unsubscribe(Bite);
        gulpTaken.Unsubscribe(Swallow);
    }

    private void StartMeal(Meal meal)
    {
        bitesInMeal = 0;
        if (meal.GetComponent<Pickup>().Kind == ItemKind.Water)
        {
            bottleOpens.Play(voices.Next());
        }
    }

    private void Bite()
    {
        bites.PlayNumber(bitesInMeal, voices.Next());
        bitesInMeal++;
    }

    private void Swallow()
    {
        swallows.Play(voices.Next());
    }
}
