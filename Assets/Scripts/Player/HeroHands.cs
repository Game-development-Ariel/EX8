using System;
using UnityEngine;

/// <summary>
/// The hero's two hands, as he sees them: what they hold and how they move. It sits on an object under his head (the camera).
/// What he holds is decided in HeldChoice, the change from one thing to another in HeldSwap, and the movements in HandMotion and SpadeStroke.
/// </summary>
public class HeroHands : MonoBehaviour
{
    // How fast the hands follow a change: the part of the way that is left which they go every second.
    private const float ReachSpeed = 7f;
    private const float CrawlSpeed = 6f;

    // While a verse is here the hands go down this far, in meters.
    private const float DownInVerse = 0.5f;

    // The bulb's own light when the lamp is lit, and when its battery is empty.
    private const float GlassWhenLit = 1f;
    private const float GlassWhenEmpty = 0.15f;
    private static readonly int GlowProperty = Shader.PropertyToID("_Glow");

    [Header("What he does")]
    [Tooltip("The hands that work: the action key, and the key of the blanket")]
    [SerializeField] private Interactor[] workers = new Interactor[0];

    [SerializeField] private Carrier carrier;
    [SerializeField] private MealInHand meals;
    [SerializeField] private Lamp lamp;
    [SerializeField] private HeadBob head;
    [SerializeField] private VerseSight verses;

    [Tooltip("The day is over when it is raised, and the hands are gone")]
    [SerializeField] private GameEvent levelWon;

    [Header("What is seen")]
    [Tooltip("The right hand with every thing it can hold, in the order of HeldThing")]
    [SerializeField] private Transform[] held = new Transform[0];

    [Tooltip("The thing itself in every one of them, without the hand, in the same order. Food gets smaller")]
    [SerializeField] private Transform[] things = new Transform[0];

    [Tooltip("The left hand when it is open, and when it is on the floor")]
    [SerializeField] private Transform leftOpen;
    [SerializeField] private Transform leftFlat;

    [Tooltip("The glass of the bulb in his hand")]
    [SerializeField] private Renderer glass;

    [Tooltip("The size of the spade in his hands, as a part of its real size")]
    [SerializeField] private float spadeSize = 0.86f;

    private readonly HeldSwap swap = new HeldSwap();
    private MaterialPropertyBlock glassLook;
    private PowerLever lever;
    private float reach;
    private float low;
    private float strokePart;

    /// <summary>Raised at the moment the spade hits, with the thing it hits: stones, earth or a root.</summary>
    public event Action<Interactable> StrokeLanded;

    /// <summary>What is in his hand now.</summary>
    public HeldThing Shown => swap.Shown;

    private void Awake()
    {
        glassLook = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        levelWon.Subscribe(Hide);
        ShowOnly(swap.Shown);
    }

    private void OnDisable()
    {
        levelWon.Unsubscribe(Hide);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    // After the head moved, and after the hands worked.
    private void LateUpdate()
    {
        Interactable work = Work();
        HandWork? handWork = work != null ? work.HandWork : null;
        HeldThing before = swap.Shown;
        swap.Step(HeldChoice.Of(meals.Current, handWork, carrier.Things, lamp.IsInHand, head.IsLow), Time.deltaTime);
        if (swap.Shown != before)
        {
            ShowOnly(swap.Shown);
        }
        if (handWork == HandWork.Lever)
        {
            lever = work.GetComponent<PowerLever>();
        }
        reach = Follow(reach, work != null && !meals.IsEating && swap.Shown != HeldThing.Spade, ReachSpeed);
        low = Follow(low, head.IsLow, CrawlSpeed);

        float swing = HandMotion.Swing(head.Walked);
        PlaceRight(work, swing);
        PlaceLeft(swing);
        transform.localPosition = Vector3.down * (DownInVerse * verses.Deep);
    }

    /// <summary>What he works on now, or null.</summary>
    private Interactable Work()
    {
        foreach (Interactor worker in workers)
        {
            if (worker.IsWorking)
            {
                return worker.Current;
            }
        }
        return null;
    }

    private static float Follow(float now, bool isOn, float speed)
    {
        return Mathf.Lerp(now, isOn ? 1f : 0f, speed * Time.deltaTime);
    }

    private void PlaceRight(Interactable work, float swing)
    {
        Transform hand = held[(int)swap.Shown];
        if (swap.Shown == HeldThing.Lever)
        {
            // The hand is on the handle, and goes down with it.
            hand.SetPositionAndRotation(lever.HandlePlace, lever.HandTurn);
            return;
        }
        HandPose pose = HandMotion.Right(swap.Shown, swap.Raised, swing, head.IsLow, reach);
        if (swap.Shown == HeldThing.Spade)
        {
            pose = SpadePose(work);
        }
        else if (meals.IsEating && (swap.Shown == HeldThing.Bread || swap.Shown == HeldThing.Water))
        {
            pose = HandMotion.AtMouth(swap.Shown, pose.Place, meals.Part, meals.Mouthfuls);
        }
        hand.localPosition = pose.Place;
        hand.localRotation = pose.Turn;
        if (swap.Shown == HeldThing.Bread)
        {
            ShrinkBread();
        }
        else if (swap.Shown == HeldThing.Bulb)
        {
            glassLook.SetFloat(GlowProperty, lamp.IsLit ? GlassWhenLit : GlassWhenEmpty);
            glass.SetPropertyBlock(glassLook);
        }
    }

    private HandPose SpadePose(Interactable work)
    {
        float part = SpadeStroke.PartAt(Time.time);
        bool hasHit = SpadeStroke.Landed(strokePart, part);
        strokePart = part;
        if (work == null)
        {
            return HandMotion.Spade(swap.Raised, 0f, 0f);
        }
        if (hasHit && work.HandWork == HandWork.Spade)
        {
            StrokeLanded?.Invoke(work);
        }
        return HandMotion.Spade(swap.Raised, SpadeStroke.Strike(part), SpadeStroke.Twist(part));
    }

    private void ShrinkBread()
    {
        Pickup food = HeldChoice.Last(carrier.Things, true);
        Meal bread = meals.Current != null ? meals.Current : food != null ? food.GetComponent<Meal>() : null;
        // While the hand goes down after the last mouthful there is no bread any more, and what is seen keeps its size.
        if (bread != null)
        {
            things[(int)HeldThing.Bread].localScale = Vector3.one * bread.SizeLeft;
        }
    }

    private void PlaceLeft(float swing)
    {
        // The spade takes both hands.
        bool isSeen = swap.Shown != HeldThing.Spade;
        bool isFlat = HandMotion.IsFlat(low);
        leftOpen.gameObject.SetActive(isSeen && !isFlat);
        leftFlat.gameObject.SetActive(isSeen && isFlat);
        (isFlat ? leftFlat : leftOpen).localPosition = HandMotion.Left(low, swing, head.IsLow);
    }

    private void ShowOnly(HeldThing shown)
    {
        for (int i = 0; i < held.Length; i++)
        {
            held[i].gameObject.SetActive(i == (int)shown);
        }
        things[(int)HeldThing.Spade].localScale = Vector3.one * spadeSize;
    }
}
