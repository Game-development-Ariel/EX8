using UnityEngine;

/// <summary>
/// How much food and water the hero has in him. It goes down with time, and while he is hungry his hope falls faster.
/// Only eating and drinking fill him. This is why the food is worth the danger.
/// </summary>
public class Hunger : MonoBehaviour
{
    [Tooltip("The food when he wakes up, from 0 to 100. The design: 30 on day 23")]
    [SerializeField] private float atStart = 30f;

    [Tooltip("How much of it a whole minute takes")]
    [SerializeField] private float lostPerMinute = 5f;

    [SerializeField] private GameEvent heroAwake;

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
        levelWon.Subscribe(Stop);
        dayLost.Subscribe(Stop);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Begin);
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

    private void Update()
    {
        if (isRunning)
        {
            food = HungerRules.After(food, lostPerMinute, Time.deltaTime);
        }
    }
}
