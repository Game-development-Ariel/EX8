using UnityEngine;

/// <summary>
/// The hero's box in his cell. He puts in it the food he brought with one press of the action key, and there it is safe:
/// it is the place of a Stash. Next to it he can also eat from it.
/// While he brings no food the box is locked, so its words don't cover other things he can do in the cell.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class FoodBox : HeroPlace
{
    [SerializeField] private Transform hero;
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;

    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The task of filling the box. While it is open its title is written next to the key. Can be empty")]
    [SerializeField] private LevelTask keepTask;

    [Tooltip("The words next to the key when there is no such task now")]
    [SerializeField] private string prompt = "put it in the box";

    [Tooltip("His thought when he put something in it")]
    [SerializeField] private string thoughtWhenFilled = "In the box it is safe. Next to it: R to eat and drink, when I want.";

    [Tooltip("Seconds the thought stays on the screen")]
    [SerializeField] private float thoughtSeconds = 5f;

    [Tooltip("Closer than this to where he stands at the box, in meters along the floor, he can put things in it and eat from it")]
    [SerializeField] private float radius = 1.5f;

    private static readonly ItemKind[] Kept = { ItemKind.Food, ItemKind.Water };

    private Interactable interactable;

    public override bool HeroIsThere
    {
        get
        {
            Vector3 away = hero.position - interactable.StandPlace;
            away.y = 0f;
            return away.magnitude <= radius;
        }
    }

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        interactable.Used += Fill;
        carrier.Changed += FollowHisHands;
        FollowHisHands();
    }

    private void OnDisable()
    {
        interactable.Used -= Fill;
        carrier.Changed -= FollowHisHands;
    }

    private void Update()
    {
        interactable.Prompt = keepTask != null && keepTask.IsOpen ? keepTask.Title : prompt;
    }

    private void Fill()
    {
        foreach (ItemKind kind in Kept)
        {
            stash.PutIn(carrier.Give(kind));
        }
        thoughts.Show(thoughtWhenFilled, thoughtSeconds);
    }

    private void FollowHisHands()
    {
        interactable.enabled = System.Array.Exists(Kept, kind => carrier.CountOf(kind) > 0);
    }
}
