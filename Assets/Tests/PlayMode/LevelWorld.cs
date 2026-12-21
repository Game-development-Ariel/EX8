using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What a bot knows about the scene it plays in: the map, the hero and the public scripts of the game.
/// It only finds them. A bot reads their public properties and listens to their events, like the HUD does.
/// In the tutorial some of them do not exist, and then they are null.
/// </summary>
public class LevelWorld
{
    public LevelLayout Layout { get; }
    public Transform Hero { get; }
    public FirstPersonMovement Movement { get; }
    public Interactor Hands { get; }
    public Hope Hope { get; }
    public Carrier Carrier { get; }
    public Lamp Lamp { get; }
    public Hunger Hunger { get; }
    public Eating Eating { get; }
    public LevelTasks Tasks { get; }
    public Mattress Mattress { get; }
    public DigSite DigSite { get; }
    public GuardHearing Hearing { get; }
    public GuardWalk[] Guards { get; }
    public GuardVision[] Eyes { get; }

    public LevelWorld(LevelLayout layout)
    {
        Layout = layout;
        Movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        Hero = Movement.transform;
        Hands = Hero.GetComponent<Interactor>();
        Hope = Hero.GetComponent<Hope>();
        Carrier = Hero.GetComponent<Carrier>();
        Lamp = Hero.GetComponent<Lamp>();
        Hunger = Object.FindAnyObjectByType<Hunger>();
        Eating = Hero.GetComponent<Eating>();
        Tasks = Object.FindAnyObjectByType<LevelTasks>();
        Mattress = Object.FindAnyObjectByType<Mattress>();
        DigSite = Object.FindAnyObjectByType<DigSite>();
        Hearing = Object.FindAnyObjectByType<GuardHearing>();
        Guards = Object.FindObjectsByType<GuardWalk>(FindObjectsSortMode.None);
        Eyes = Object.FindObjectsByType<GuardVision>(FindObjectsSortMode.None);
    }

    /// <summary>True while the player controls the hero: he is awake, not caught, and the day is not over.</summary>
    public bool HeroCanMove => Movement != null && Movement.enabled;

    /// <summary>The things in the scene that can be used right now: their object is active and their script is turned on.</summary>
    public static List<Interactable> UsableThings()
    {
        var usable = new List<Interactable>();
        // The search skips objects that are not active, so only the script itself is left to check.
        foreach (Interactable thing in Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None))
        {
            if (thing.enabled)
            {
                usable.Add(thing);
            }
        }
        return usable;
    }
}
