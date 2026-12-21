using UnityEngine;

/// <summary>
/// How much food and water the hero has in him. It goes down with time, and while he is hungry his hope falls faster.
/// Every mouthful on the way fills him a little, and bringing food and water home fills him all the way.
/// This is why the food is worth the danger.
/// </summary>
public class Hunger : MonoBehaviour
{
    [Tooltip("The food when he wakes up, from 0 to 100. The design: 30 on day 23")]
    [SerializeField] private float atStart = 30f;

    [Tooltip("How much of it a whole minute takes")]
    [SerializeField] private float lostPerMinute = 5f;

    [SerializeField] private GameEvent heroAwake;

    [Tooltip("Raised when the food and the water are home")]
    [SerializeField] private GameEvent foodEaten;

    [Tooltip("The end of the level: from here on nothing changes")]
    [SerializeField] private GameEvent levelWon;
    [SerializeField] private GameEvent dayLost;

    private float food;
    private bool isRunning;

    /// <summary>The food as a part of a full belly, from 0 to 1.</summary>
    public float Part => food / HungerRules.Full;

    public bool IsHungry => HungerRules.IsHungry(food);

    /// <summary>How many times faster time takes the hope away now.</summary>
    public float HopeDrainTimes => HungerRules.HopeDrainTimes(food);

    private void Awake()
    {
        food = atStart;
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(Begin);
        foodEaten.Subscribe(Eat);
        levelWon.Subscribe(Stop);
        dayLost.Subscribe(Stop);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Begin);
        foodEaten.Unsubscribe(Eat);
        levelWon.Unsubscribe(Stop);
        dayLost.Unsubscribe(Stop);
    }

    /// <summary>One mouthful of food or water.</summary>
    public void Feed(float amount)
    {
        food = Mathf.Min(food + amount, HungerRules.Full);
    }

    private void Begin()
    {
        isRunning = true;
    }

    private void Stop()
    {
        isRunning = false;
    }

    private void Eat()
    {
        food = HungerRules.Full;
    }

    private void Update()
    {
        if (isRunning)
        {
            food = HungerRules.After(food, lostPerMinute, Time.deltaTime);
        }
    }
}
