using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the game of a level needs from the HUD, and what the HUD needs from the game. The level's builder passes it
/// from LevelGameBuilder to HudBuilder, so the two builders don't have to know each other's objects.
/// </summary>
public class LevelGame
{
    public Hope Hope;
    public Interactor Hands;
    public Carrier Carrier;
    public Lamp Lamp;
    public LevelTasks Tasks;
    public LevelRound Round;
    public Transform Hero;
    public Transform Mattress;
    public Transform[] Guards;

    /// <summary>The hero's hunger. Null in a level without hunger.</summary>
    public Hunger Hunger;

    /// <summary>The eating key, or null in a level without hunger.</summary>
    public Eating Eating;

    /// <summary>The digging of the level. Both are null in a level with nothing to dig.</summary>
    public DigTunnel Tunnel;
    public GuardHearing Hearing;

    /// <summary>The hidden way out of the cell and what belongs to it. All null in a level without a shaft.</summary>
    public HiddenWay Way;
    public HomeCell Cell;
    public Interactor BlanketHands;
    public Interactable Blanket;

    /// <summary>The electricity of the tunnel. Null on a day when nothing puts it out.</summary>
    public MainPower Power;

    /// <summary>The checks of the cell. Null on day 23.</summary>
    public CellRounds Rounds;

    /// <summary>The parts of the lamp he looks for, in the order of the day's plan.</summary>
    public List<Pickup> LampParts = new List<Pickup>();

    /// <summary>Shows a verse inside the world.</summary>
    public VerseSight Verses;

    /// <summary>What the hero has hidden at home: under the mattress or in his box.</summary>
    public Stash Stash;

    /// <summary>What is left in the box for the next day. Null in a level without a box.</summary>
    public KeptFood KeptFood;

    /// <summary>The scripts that show the hero's thoughts. The HUD gives each of them its thought line (the field "thoughts").</summary>
    public readonly List<Object> Thinkers = new List<Object>();
}

/// <summary>
/// Builds the game of a level on top of its map: the things the hero takes (food, water, the spade), the sandbags
/// (the earth he digs is built by DigBuilder, and the things of the days after day 23 by LaterDayBuilder), the quiet places,
/// the tasks, and the rules (hope that runs down, the prayer, the lamp, the bombings, the breaking point). Which of them a level has is written in its LevelSettings asset
/// and in its map. The words of the tasks are here, and after the build they are fields in the scene.
/// Everything the hero uses is built under "Things" and not under the tunnel, because the tunnel is drawn as one still piece.
/// </summary>
public static class LevelGameBuilder
{
    // ---- how the hero uses things: seconds of holding the action key. 0 is one press.
    private const float LookSeconds = 1f;
    private const float TouchSandbagsSeconds = 1.5f;

    // ---- the hope the tasks give (the design's table "what raises hope")
    private const int HopeFromMarks = 10;
    private const int HopeFromSandbags = 5;

    // ---- the hero's lamp: a weak warm light. It shines from just behind his left shoulder and not from the bulb in his hand:
    // a light that close to his hands and to the earth would burn them white.
    private static readonly Color LampColor = new Color(1f, 0.82f, 0.55f);
    private const float LampRange = 7f;
    private const float LampIntensity = 2.1f;
    private static readonly Vector3 LampPlace = new Vector3(-0.3f, 0.05f, -0.15f);

    // The things the hero uses stand at this height above the floor, so the marker of a task floats at a good height.
    private const float ThingHeight = 0.5f;

    // He prays standing in the quiet place itself, and not from next to it.
    private const float QuietPlaceReach = 1f;
    // In a cell with a box he prays at the edge of the mattress. In tiles from its middle, to the right and down on the map.
    private static readonly Vector2 EdgeOfTheMattress = new Vector2(0.6f, 0.4f);
    // The same for the sandbags, which he reaches from the side of the shaft.
    private static readonly Vector2 InFrontOfSandbags = new Vector2(0f, -0.2f);

    /// <summary>
    /// Builds the game of the level. The hero, the mattress and the guards are already built. digLayers is the earth layer of
    /// every tile of the tunnel he digs, verses shows the verse of a prayer, and guards are the eyes of the guards, in the order of the level's list.
    /// </summary>
    public static LevelGame Build(LevelSettings level, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers,
        GameObject game, GameObject hero, Transform head, GameObject mattressObject, GuardVision[] guards, VerseSight verses)
    {
        LevelLayout layout = level.layout;
        var built = new LevelGame { Hero = hero.transform, Mattress = mattressObject.transform, Hope = hero.GetComponent<Hope>(), Verses = verses };
        built.Hands = hero.GetComponent<Interactor>();
        built.Guards = new Transform[guards.Length];
        for (int i = 0; i < guards.Length; i++)
        {
            built.Guards[i] = guards[i].transform;
        }

        Carrier carrier = AddToHero(level, hero, head, built);
        built.Carrier = carrier;
        Mattress mattress = mattressObject.GetComponent<Mattress>();
        Transform things = new GameObject("Things").transform;
        built.Stash = ShaftBuilder.FoodBox(level, things, carrier, built);
        built.Power = BuildPower(level, game);
        Transform taskParent = SetupTools.Child(game.transform, "Tasks").transform;
        var tasks = new List<Object>();

        Interactable wind = ShaftBuilder.BuildWay(level, things, hero, head, built);
        DigSite digSite = BuildDigging(level, dressing, digLayers, things, hero, head, built, out int metersToDig);
        List<Interactable> quietPlaces = BuildQuietPlaces(level, things, hero.GetComponent<Prayer>());
        List<Pickup> pickups;
        if (level.laterDay != null)
        {
            pickups = LaterDayBuilder.BuildDay(level, things, taskParent, game, digSite, metersToDig, quietPlaces, built, tasks);
        }
        else
        {
            pickups = BuildPickups(level, things, carrier);
            LevelTask windTask = ShaftBuilder.WindTask(taskParent, wind);
            tasks.Add(windTask);
            if (level.findTheMarks)
            {
                tasks.Add(MarksTask(level, things, taskParent, hero.GetComponent<Prayer>(), verses));
            }
            tasks.AddRange(WayTasksBuilder.Build(taskParent, game, carrier, built, pickups, windTask));
            tasks.Add(SoftWallTask(layout, things, taskParent, (LevelTask)tasks[tasks.Count - 1]));
        }
        DiscoveryBuilder.BuildMemories(level, things, built);
        DiscoveryBuilder.LetGuardsFeel(level, game, guards);

        built.Tasks = game.AddComponent<LevelTasks>();
        SetupTools.SetArray(built.Tasks, "tasks", tasks.ToArray());
        SetupTools.SetField(built.Tasks, "hope", built.Hope);
        SetupTools.SetField(built.Tasks, "taskDone", GameAssets.TaskDone);
        built.Thinkers.Add(built.Tasks);

        built.Hunger = BuildHunger(level, game);
        built.KeptFood = KeptFoodBuilder.Build(level, game, things, carrier, built.Stash, pickups);
        MealBuilder.Build(built, hero, built.Stash, pickups);
        SmallThingsBuilder.ConnectFoodBox(built.Stash, hero.GetComponent<MealInHand>());
        HandsBuilder.Build(built, hero, head);
        BuildRules(level, game, mattress, built);
        if (level.hasBreakingPoint)
        {
            BuildBreakingPoint(game, mattress, pickups, built);
        }
        return built;
    }

    // ---------------------------------------------------------------- the hero

    /// <summary>What the hero has only in a level: the level's hope, slower legs with less hope, hands that carry, the prayer and the lamp.</summary>
    private static Carrier AddToHero(LevelSettings level, GameObject hero, Transform head, LevelGame built)
    {
        SetupTools.SetNumber(built.Hope, "atStart", level.hopeAtStart);
        SetupTools.SetNumber(built.Hope, "ceiling", level.hopeCeiling);

        FirstPersonMovement movement = hero.GetComponent<FirstPersonMovement>();
        HopeSpeed hopeSpeed = hero.AddComponent<HopeSpeed>();
        SetupTools.SetField(hopeSpeed, "hope", built.Hope);
        SetupTools.SetField(hopeSpeed, "movement", movement);

        Carrier carrier = hero.AddComponent<Carrier>();
        SetupTools.SetField(carrier, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(carrier, "itemTaken", GameAssets.ItemTaken);

        Prayer prayer = hero.AddComponent<Prayer>();
        SetupTools.SetField(prayer, "hope", built.Hope);
        SetupTools.SetArray(prayer, "guards", built.Guards);
        SetupTools.SetField(prayer, "verses", built.Verses);
        SetupTools.SetNumber(prayer, "secondsBetweenPrayers", level.secondsBetweenPrayers);
        SetupTools.SetField(prayer, "prayed", GameAssets.Prayed);
        built.Thinkers.Add(prayer);

        // The lamp's light has no shadows, like the weak light around him: it never draws his own shadow on the wall.
        Light lampLight = SetupTools.Child(head, "Lamp Light").AddComponent<Light>();
        lampLight.transform.localPosition = LampPlace;
        lampLight.type = LightType.Point;
        lampLight.color = LampColor;
        lampLight.range = LampRange;
        lampLight.intensity = LampIntensity;
        built.Lamp = hero.AddComponent<Lamp>();
        SetupTools.SetField(built.Lamp, "lampLight", lampLight);
        SetupTools.SetField(built.Lamp, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(built.Lamp, "lampSwitched", GameAssets.LampSwitched);
        SetupTools.SetFlag(built.Lamp, "isBuilt", level.startsWithLamp);
        SetupTools.SetNumber(built.Lamp, "batterySeconds", level.lampBatterySeconds);
        SetupTools.SetField(built.Lamp, "buildWhenRaised", GameAssets.LampBuilt);

        SetupTools.SetField(head.gameObject.AddComponent<Tremor>(), "shakeWhenRaised", GameAssets.Explosion);
        return carrier;
    }

    // ---------------------------------------------------------------- the things he takes

    /// <summary>The bread, the water and the spade of the first day.</summary>
    private static List<Pickup> BuildPickups(LevelSettings level, Transform things, Carrier carrier)
    {
        var pickups = new List<Pickup>();
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Food, ItemKind.Food, "take the bread", SmallThingsBuilder.Bread);
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Water, ItemKind.Water, "take the water", SmallThingsBuilder.Bottle);
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Spade, ItemKind.Spade, "take the folding spade", SmallThingsBuilder.Spade);
        return pickups;
    }

    /// <summary>The things of one kind, in their exact places in the level. He takes them from the place next to them.</summary>
    private static void AddAtPlaces(List<Pickup> pickups, LevelSettings level, Transform things, Carrier carrier,
        char letter, ItemKind kind, string prompt, System.Func<Transform, GameObject> build)
    {
        foreach (ThingPlace spot in level.PlacesOf(letter))
        {
            GameObject thing = SmallThingsBuilder.AtPlace(things, level.layout, spot, $"{kind} to Take", build, out GameObject shape);
            pickups.Add(MakePickup(thing, shape, kind, prompt, 0f, carrier));
            SmallThingsBuilder.UsedFromItsPlace(thing.GetComponent<Interactable>());
        }
    }

    public static Pickup MakePickup(GameObject thing, GameObject shape, ItemKind kind, string prompt, float holdSeconds, Carrier carrier)
    {
        SetupTools.MakeUsable(thing, prompt, holdSeconds, true);
        Pickup pickup = thing.AddComponent<Pickup>();
        SetupTools.SetNumber(pickup, "kind", (int)kind);
        SetupTools.SetField(pickup, "shape", shape);
        SetupTools.SetField(pickup, "carrier", carrier);
        return pickup;
    }

    /// <summary>A thing that is not in the tunnel, because he already has it at home. It has no shape and no place.</summary>
    public static Pickup HiddenPickup(Transform things, string name, ItemKind kind, Carrier carrier)
    {
        GameObject thing = SetupTools.Child(things, name);
        return MakePickup(thing, SetupTools.Child(thing.transform, "No Shape"), kind, "", 0f, carrier);
    }

    /// <summary>The first thing of a kind, as the place a task points at. Null when the map has none.</summary>
    public static Transform PlaceOf(List<Pickup> pickups, ItemKind kind)
    {
        foreach (Pickup pickup in pickups)
        {
            if (pickup.Kind == kind)
            {
                return pickup.transform;
            }
        }
        return null;
    }

    // ---------------------------------------------------------------- the tasks

    /// <summary>Stage 2 of the design: the tally marks of those who were here before, scratched in the wall by the turn.</summary>
    private static LevelTask MarksTask(LevelSettings level, Transform things, Transform taskParent, Prayer prayer, VerseSight verses)
    {
        LevelLayout layout = level.layout;
        Vector2Int wallTile = layout.FindAll(LevelLayout.TallyMarks)[0];
        // The marks are on a wall tile. He looks at them from the floor tile in front of it.
        GameObject place = SetupTools.Child(things, "Marks to Look At");
        place.transform.position = layout.TileCenter(wallTile + layout.FirstOpenSide(wallTile)) + Vector3.up * ThingHeight;
        const string Title = "Find the marks of those before me";
        Interactable marks = SetupTools.MakeUsable(place, Title, LookSeconds, true);
        SetupTools.SetNumber(marks, "reach", StandPlaces.TaskReach);
        DiscoveryBuilder.AddVerse(level, place, prayer, verses);

        UseTask task = AddTask<UseTask>(taskParent, Title,
            "Lines in the wall. Somebody counted the days here.",
            HopeFromMarks, "I am not the first", false, place.transform);
        SetupTools.SetText(task, "hint", "The journal says: \"We counted too. Find us.\" They are in a passage that ends in a wall. A guard comes to shine his light there, and there is no other way out. Don't linger.");
        SetupTools.SetField(task, "thing", marks);
        return task;
    }

    /// <summary>The sandbags by the turn, on day 23: he only touches them, and learns that the sand is soft.</summary>
    private static LevelTask SoftWallTask(LevelLayout layout, Transform things, Transform taskParent, LevelTask openShaft)
    {
        const string Title = "Crawl in the shaft and see where it goes";
        Vector2Int tile = layout.FindAll(LevelLayout.Sandbags)[0];
        GameObject place = SetupTools.Child(things, "Sandbags to Use");
        place.transform.position = layout.TileCenter(tile) + Vector3.up * ThingHeight;
        LevelPropBuilder.Sandbags(things, layout, tile);
        Interactable touch = SetupTools.MakeUsable(place, Title, TouchSandbagsSeconds, true);
        StandPlaces.Set(touch, layout, tile, InFrontOfSandbags, StandPlaces.TaskReach);
        UseTask task = AddTask<UseTask>(taskParent, Title, "Sandbags, and the earth behind them is soft.",
            HopeFromSandbags, "a place to dig", false, place.transform);
        SetupTools.SetText(task, "hint", "The wind comes from the other side.");
        SetupTools.SetField(task, "thing", touch);
        WayTasksBuilder.OpenAfter(task, touch, openShaft);
        return task;
    }

    public static T AddTask<T>(Transform taskParent, string title, string thought, int hope, string hopeReason, bool isOptional, Transform place)
        where T : LevelTask
    {
        T task = SetupTools.Child(taskParent, title).AddComponent<T>();
        SetupTools.SetText(task, "title", title);
        SetupTools.SetText(task, "thoughtWhenDone", thought);
        SetupTools.SetNumber(task, "hopeWhenDone", hope);
        SetupTools.SetText(task, "hopeReason", hopeReason);
        SetupTools.SetFlag(task, "isOptional", isOptional);
        SetupTools.SetField(task, "place", place);
        return task;
    }

    // ---------------------------------------------------------------- digging

    /// <summary>
    /// The tunnel he digs: a block of earth on every tile that is not dug yet, in the order of the way from the sandbags
    /// (a breadth-first search over the dig tiles). DigBuilder builds the blocks and all that belongs to the digging.
    /// Returns null when the map has nothing to dig.
    /// </summary>
    private static DigSite BuildDigging(LevelSettings level, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers,
        Transform things, GameObject hero, Transform head, LevelGame built, out int metersToDig)
    {
        metersToDig = 0;
        LevelLayout layout = level.layout;
        List<Vector2Int> sandbags = layout.FindAll(LevelLayout.Sandbags);
        if (sandbags.Count == 0)
        {
            return null;
        }
        // Every dig tile with its number of steps from the sandbags. The tiles to dig are sorted by it: the closest first.
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(sandbags[0], layout.IsDigTile);
        var toDig = new List<Vector2Int>();
        foreach (Vector2Int tile in steps.Keys)
        {
            char symbol = layout.SymbolAt(tile);
            if (symbol == LevelLayout.Earth || symbol == LevelLayout.Root)
            {
                toDig.Add(tile);
            }
        }
        if (toDig.Count == 0)
        {
            return null;
        }
        toDig.Sort((first, second) => steps[first].CompareTo(steps[second]));
        // The root at the end is a task of its own.
        metersToDig = toDig.FindAll(tile => layout.SymbolAt(tile) == LevelLayout.Earth).Count;

        DigSite digSite = DigBuilder.Build(level, dressing, digLayers, steps, toDig, things, hero, head, built);
        // On the last night the way in is already open: he dug the first meters on day 140.
        SetupTools.SetFlag(digSite, "isOpen", metersToDig < steps.Count - 1 && layout.FindAll(LevelLayout.Dug).Count > 0);
        return digSite;
    }

    // ---------------------------------------------------------------- quiet places, rules, and the story

    /// <summary>The places where he can pray: his mattress first, and the hiding places in most levels.</summary>
    private static List<Interactable> BuildQuietPlaces(LevelSettings level, Transform things, Prayer prayer)
    {
        var places = new List<Interactable>();
        foreach (Vector2Int tile in level.PrayerTiles())
        {
            GameObject place = SetupTools.Child(things, "Quiet Place");
            place.transform.position = level.layout.TileCenter(tile);
            Interactable pray = SetupTools.MakeUsable(place, "pray", level.prayerSeconds, false);
            SetupTools.SetNumber(pray, "reach", QuietPlaceReach);
            if (tile == level.layout.FindAll(LevelLayout.Mattress)[0] && level.layout.FindAll(LevelLayout.FoodBox).Count > 0)
            {
                StandPlaces.Set(pray, level.layout, tile, EdgeOfTheMattress, StandPlaces.SideReach);
            }
            SetupTools.SetField(place.AddComponent<QuietPlace>(), "prayer", prayer);
            places.Add(pray);
        }
        return places;
    }

    /// <summary>The electricity, or null on a day when nothing puts it out.</summary>
    private static MainPower BuildPower(LevelSettings level, GameObject game)
    {
        if (level.laterDay == null)
        {
            return null;
        }
        MainPower power = game.AddComponent<MainPower>();
        SetupTools.SetField(power, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(power, "powerBack", GameAssets.PowerBack);
        SetupTools.SetField(power, "leverPulled", GameAssets.LeverPulled);
        return power;
    }

    /// <summary>The hero's hunger, or null in a level without it.</summary>
    private static Hunger BuildHunger(LevelSettings level, GameObject game)
    {
        if (level.foodAtStart <= 0f)
        {
            return null;
        }
        Hunger hunger = game.AddComponent<Hunger>();
        SetupTools.SetNumber(hunger, "atStart", level.foodAtStart);
        SetupTools.SetNumber(hunger, "lostPerMinute", level.foodLostPerMinute);
        SetupTools.SetField(hunger, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(hunger, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(hunger, "dayLost", GameAssets.DayLost);
        return hunger;
    }

    /// <summary>The rules of the level: winning, the price of a catch, the hope that runs down, the last prayer, the lost day and the bombings.</summary>
    private static void BuildRules(LevelSettings level, GameObject game, Mattress mattress, LevelGame built)
    {
        built.Round = game.AddComponent<LevelRound>();
        SetupTools.SetField(built.Round, "hope", built.Hope);
        SetupTools.SetField(built.Round, "tasks", built.Tasks);
        SetupTools.SetField(built.Round, "mattress", mattress);
        SetupTools.SetField(built.Round, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(built.Round, "levelWon", GameAssets.LevelWon);
        SetupTools.SetNumber(built.Round, "hopeLostWhenCaught", level.hopeLostWhenCaught);
        SetupTools.SetFlag(built.Round, "endsOnMattress", !level.isLastLevel && !level.endsAtTheLastTask);
        SetupTools.SetField(built.Round, "dayLost", GameAssets.DayLost);
        SetupTools.SetNumber(built.Round, "catchesThatLoseTheDay", level.catchesThatLoseTheDay);

        HopeDrain drain = game.AddComponent<HopeDrain>();
        SetupTools.SetField(drain, "hope", built.Hope);
        SetupTools.SetNumber(drain, "hopeLostPerMinute", level.hopeLostPerMinute);
        SetupTools.SetField(drain, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(drain, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(drain, "dayLost", GameAssets.DayLost);
        SetupTools.SetField(drain, "hunger", built.Hunger);

        LastPrayer lastPrayer = game.AddComponent<LastPrayer>();
        SetupTools.SetField(lastPrayer, "hope", built.Hope);
        SetupTools.SetField(lastPrayer, "dayLost", GameAssets.DayLost);
        SetupTools.SetField(lastPrayer, "verses", built.Verses);

        DayEnd dayEnd = game.AddComponent<DayEnd>();
        SetupTools.SetField(dayEnd, "dayLost", GameAssets.DayLost);
        SetupTools.SetField(dayEnd, "round", built.Round);

        OpeningThought opening = game.AddComponent<OpeningThought>();
        SetupTools.SetField(opening, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetText(opening, "opening", level.openingThought);
        SetupTools.SetField(opening, "keptFood", built.KeptFood);
        built.Thinkers.Add(opening);

        if (level.secondsBetweenBombings > 0f)
        {
            Bombing bombing = game.AddComponent<Bombing>();
            SetupTools.SetField(bombing, "heroAwake", GameAssets.HeroAwake);
            SetupTools.SetField(bombing, "power", built.Power);
            SetupTools.SetField(bombing, "explosion", GameAssets.Explosion);
            SetupTools.SetNumber(bombing, "secondsBetween", level.secondsBetweenBombings);
            SetupTools.SetNumber(bombing, "secondsOfDarkness", level.secondsWithoutPower);
        }
    }

    /// <summary>The breaking point of day 140. It starts when he takes the bulb in the guards' room.</summary>
    private static void BuildBreakingPoint(GameObject game, Mattress mattress, List<Pickup> pickups, LevelGame built)
    {
        Transform bulb = PlaceOf(pickups, ItemKind.Bulb);
        if (bulb == null)
        {
            Debug.LogError("The breaking point starts at the bulb, and the plan of the day has no bulb.");
            return;
        }
        BreakingPoint breaking = game.AddComponent<BreakingPoint>();
        SetupTools.SetField(breaking, "startsWhenUsed", bulb.GetComponent<Interactable>());
        SetupTools.SetField(breaking, "hope", built.Hope);
        SetupTools.SetField(breaking, "mattress", mattress);
        built.Thinkers.Add(breaking);
    }
}
