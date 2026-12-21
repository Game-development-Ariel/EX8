using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// <summary>
/// What the test menu can do in the scene that is open now: finish a task, put the hero somewhere, and make the moments of
/// the story happen. It uses the same public parts the player's hands and the HUD use, so what it makes happen is what
/// happens in the real game.
/// </summary>
public class TestActions
{
    // Holding the key on a thing for this many seconds at once completes anything in the game.
    private const float LongerThanAnyHold = 1000f;

    // A task that needs things never needs more than this many, so the loop that brings them always ends.
    private const int MostThingsInATask = 10;

    // The asset name of the event of a bombing.
    private const string ExplosionEvent = "Explosion";
    private const float SecondsWithoutPower = 5f;

    // Shown next to the hope bar when the menu changes the hope.
    private const string HopeReason = "test menu";

    // The names of the fields in Lamp that hold the battery: what is left in it, and its size.
    private const string SecondsLeftField = "secondsLeft";
    private const string BatterySecondsField = "batterySeconds";

    // ---- looking for a free place to stand next to a thing: rings around it, the closest first, in meters
    private static readonly float[] Rings = { 0f, 0.6f, 0.9f, 1.2f, 1.5f, 1.9f };
    private const int PlacesOnARing = 16;
    private const float FullTurn = 360f;
    private const float Half = 0.5f;
    // He stands this much above the floor while the place is checked, so the floor itself does not count as something in the way.
    private const float AboveTheFloor = 0.1f;
    private const float FloorSearchDistance = 1f;
    private const string WallsLayer = "Walls";

    private readonly FirstPersonMovement movement;
    private readonly Hope hope;
    private readonly Lamp lamp;
    private readonly LevelTasks tasks;
    private readonly Mattress mattress;
    private readonly DigSite digSite;
    private readonly Vector3 guardsRoom;

    public TestActions()
    {
        movement = Object.FindAnyObjectByType<FirstPersonMovement>(FindObjectsInactive.Include);
        hope = movement != null ? movement.GetComponent<Hope>() : null;
        lamp = movement != null ? movement.GetComponent<Lamp>() : null;
        tasks = Object.FindAnyObjectByType<LevelTasks>();
        mattress = Object.FindAnyObjectByType<Mattress>();
        digSite = Object.FindAnyObjectByType<DigSite>();
        GuardBody guard = Object.FindAnyObjectByType<GuardBody>();
        HasGuard = guard != null;
        // This object is made when the scene opens, before the guard takes his first step: he starts in the guards' room.
        guardsRoom = HasGuard ? guard.transform.position : Vector3.zero;
    }

    /// <summary>True while the player controls the hero. The film, the opening eyes and a catch are not the time to move him.</summary>
    public bool HeroCanMove => movement != null && movement.enabled;

    public bool HasGuard { get; }

    public bool HasTasks => tasks != null;

    public bool HasMattress => mattress != null;

    public bool HasBattery => lamp != null && lamp.HasBattery;

    public bool CanDig => digSite != null && digSite.CurrentBlock != null;

    public bool HasBombing => Object.FindAnyObjectByType<Bombing>() != null;

    public bool HasCellCheck => Object.FindAnyObjectByType<CellRounds>() != null;

    /// <summary>The bulb whose taking starts the breaking point. Null when there is none to take.</summary>
    public Pickup Bulb
    {
        get
        {
            foreach (Pickup pickup in Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None))
            {
                if (pickup.Kind == ItemKind.Bulb && pickup.IsInItsPlace && Object.FindAnyObjectByType<BreakingPoint>() != null)
                {
                    return pickup;
                }
            }
            return null;
        }
    }

    public LevelTask NextTask => tasks != null ? tasks.NextTask : null;

    public int HopeNow => hope.Current;

    /// <summary>The things in the scene the hero can be put next to. Of the earth only the meter that is dug now.</summary>
    public List<Interactable> Places()
    {
        var places = new List<Interactable>();
        foreach (Interactable thing in Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None))
        {
            bool isEarth = thing.GetComponent<EarthBlock>() != null;
            if (!isEarth || (CanDig && thing == digSite.CurrentBlock.Dig))
            {
                places.Add(thing);
            }
        }
        return places;
    }

    // ---------------------------------------------------------------- tasks

    /// <summary>Does the next task for the player: uses its thing, brings its things home, or digs its meters.</summary>
    public void FinishNextTask()
    {
        LevelTask task = NextTask;
        if (task is DigTask)
        {
            while (!task.IsDone && CanDig)
            {
                DigOneMeter();
            }
        }
        else if (task is StashTask)
        {
            BringHome(task);
        }
        else if (task is RootTask)
        {
            DigOneMeter();
        }
        else if (task is HomeTask || task is ReachTask)
        {
            PutHeroAt(task.Place.position);
        }
        else if (task is TakeTask)
        {
            Use(task.Place.GetComponent<Interactable>());
            // What he took is his only at home.
            GoToMattress();
        }
        else if (task != null && task.Place.TryGetComponent(out Interactable thing))
        {
            Use(thing);
        }
    }

    public void DigOneMeter()
    {
        if (CanDig)
        {
            Use(digSite.CurrentBlock.Dig);
        }
    }

    /// <summary>Uses a thing as if the player held the key on it long enough.</summary>
    public void Use(Interactable thing)
    {
        thing.Unlock();
        thing.Hold(LongerThanAnyHold);
    }

    // The place of such a task is always the next thing that was not taken yet, and then the box, when the level has one.
    // On the mattress of the other levels everything he carries is hidden.
    private void BringHome(LevelTask task)
    {
        for (int i = 0; i < MostThingsInATask; i++)
        {
            if (task.Place.TryGetComponent(out Pickup pickup) && pickup.IsInItsPlace)
            {
                Use(pickup.GetComponent<Interactable>());
            }
        }
        if (task.Place.GetComponent<FoodBox>() != null)
        {
            Use(task.Place.GetComponent<Interactable>());
            return;
        }
        GoToMattress();
    }

    // ---------------------------------------------------------------- moving the hero

    public void GoToMattress()
    {
        PutHeroAt(mattress.transform.position);
    }

    public void GoToGuardsRoom()
    {
        PutHeroAt(guardsRoom);
    }

    /// <summary>Puts the hero in the closest free place next to a thing, and turns him to it.</summary>
    public void PutHeroAt(Vector3 target)
    {
        CharacterController body = movement.GetComponent<CharacterController>();
        Transform hero = movement.transform;
        target.y = hero.position.y;
        // A CharacterController ignores a change of position while it is on. Turned off, it is also not in its own way.
        body.enabled = false;
        if (FreePlaceNextTo(target, body, out Vector3 place))
        {
            hero.position = place;
            Vector3 toTarget = target - place;
            if (toTarget.sqrMagnitude > Waves.Tiny)
            {
                hero.rotation = Quaternion.LookRotation(toTarget);
            }
            movement.ForgetSlowGround();
        }
        else
        {
            Debug.LogWarning("Test menu: no free place to stand next to " + target);
        }
        body.enabled = true;
    }

    private static bool FreePlaceNextTo(Vector3 target, CharacterController body, out Vector3 place)
    {
        foreach (float ring in Rings)
        {
            for (int i = 0; i < PlacesOnARing; i++)
            {
                place = target + Quaternion.Euler(0f, FullTurn * i / PlacesOnARing, 0f) * Vector3.forward * ring;
                if (IsFree(place, target, body))
                {
                    return true;
                }
            }
        }
        place = target;
        return false;
    }

    private static bool IsFree(Vector3 place, Vector3 target, CharacterController body)
    {
        Vector3 middle = place + body.center + Vector3.up * AboveTheFloor;
        Vector3 toEnd = Vector3.up * Mathf.Max(0f, body.height * Half - body.radius);
        if (Physics.CheckCapsule(middle - toEnd, middle + toEnd, body.radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }
        // Not on the other side of a wall, and not outside the tunnel where there is no floor.
        bool isBehindWall = Physics.Linecast(target + body.center, place + body.center, LayerMask.GetMask(WallsLayer), QueryTriggerInteraction.Ignore);
        bool hasFloor = Physics.Raycast(middle, Vector3.down, body.height + FloorSearchDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        return !isBehindWall && hasFloor;
    }

    // ---------------------------------------------------------------- the state of the hero, and the moments of the story

    public void ChangeHope(int change)
    {
        hope.SetTo(hope.Current + change, HopeReason);
    }

    public void FillBattery()
    {
        // In the game nothing fills the battery, so the lamp has no method for it. The menu writes to the field itself,
        // and the game stays with no code that exists only for tests.
        SetBattery(lamp, (float)LampField(BatterySecondsField).GetValue(lamp));
    }

    /// <summary>Sets how many seconds of light are left in the battery.</summary>
    public static void SetBattery(Lamp lamp, float seconds)
    {
        LampField(SecondsLeftField).SetValue(lamp, seconds);
    }

    private static FieldInfo LampField(string name)
    {
        return typeof(Lamp).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
    }

    /// <summary>One bombing now: the power falls, and comes back a few seconds later.</summary>
    public IEnumerator Bomb()
    {
        MainPower power = Object.FindAnyObjectByType<MainPower>();
        FindEvent(ExplosionEvent).Raise();
        power.SetBlasted(true);
        yield return new WaitForSeconds(SecondsWithoutPower);
        power.SetBlasted(false);
    }

    /// <summary>Turns everyone who can catch the hero on or off. Called every frame while it is off, because the power turns cameras on again.</summary>
    public static void LetGuardsCatch(bool canCatch)
    {
        TurnAll<GuardVision>(canCatch);
        TurnAll<GuardHearing>(canCatch);
        TurnAll<CellRounds>(canCatch);
        TurnAll<MissingThings>(canCatch);
        TurnAll<GuardBrain>(canCatch);
        TurnAll<WallWatch>(canCatch);
    }

    private static void TurnAll<T>(bool isOn) where T : Behaviour
    {
        foreach (T script in Object.FindObjectsByType<T>(FindObjectsSortMode.None))
        {
            script.enabled = isOn;
        }
    }

    /// <summary>The event asset with this name, or null when nothing in the scene uses it.</summary>
    public static GameEvent FindEvent(string name)
    {
        foreach (GameEvent gameEvent in Resources.FindObjectsOfTypeAll<GameEvent>())
        {
            if (gameEvent.name == name)
            {
                return gameEvent;
            }
        }
        return null;
    }
}
