using UnityEngine;

/// <summary>
/// The hero's box in his cell. He puts in it what he brought with one press of the action key, and there it is safe:
/// it is the place of a Stash. Next to it he can also eat from it.
/// While he brings nothing the box is locked, so its words don't cover other things he can do in the cell.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class FoodBox : HeroPlace
{
    [SerializeField] private Transform hero;
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;

    [Tooltip("Closer than this to the box, in meters along the floor, he can put things in it and eat from it")]
    [SerializeField] private float radius = 1.5f;

    private Interactable interactable;

    public override bool HeroIsThere
    {
        get
        {
            Vector3 away = hero.position - transform.position;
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

    private void Fill()
    {
        stash.PutIn(carrier.GiveEverything());
    }

    private void FollowHisHands()
    {
        interactable.enabled = carrier.Count > 0;
    }
}
