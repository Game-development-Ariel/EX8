using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds what the days after day 23 have: the parts of the lamp and the food in their exact places, the switch of the electricity,
/// the tasks of the day in their order, and what the guards do about all of it. The places and the numbers of a day are in its
/// LaterDayPlan asset. The words of the tasks are here, and after the build they are fields in the scene.
/// </summary>
public static class LaterDayBuilder
{
    // He can use a thing from this far around the place he stands on, in meters. A thing behind a table is a little farther.
    private const float StandingRoom = 1.6f;

    // ---- the switch: where it is on the wall, in tiles, and how high in meters
    private static readonly Vector2 LeverPlace = new Vector2(28f, 11.92f);
    private static readonly Vector2 LeverStand = new Vector2(28f, 12.6f);
    private const float LeverHeight = 1.22f;
    private static readonly Quaternion FacesSouth = Quaternion.Euler(0f, 180f, 0f);
    // The guard who repairs it faces the panel, and the guard who looks at the sandbags faces them. In degrees around the up axis.
    private const float FacesNorth = 0f;
    private const float FacesTheSandbags = 180f;

    // ---- building the lamp on the mattress
    private static readonly Vector2 BenchPlace = new Vector2(3.6f, 4.4f);
    private const float BuildSeconds = 3f;
    private const int HopeFromLamp = 25;

    // ---- the sandbags, the root and the sky
    private static readonly Vector2 SandbagsStand = new Vector2(5f, 19.8f);
    private const float MoveSandbagsSeconds = 3f;
    private static readonly Vector2 HomePlace = new Vector2(4f, 6f);
    private const float WriteSeconds = 4f;
    private const int HopeFromWriting = 30;

    // ---- the white sandbag leans on the others. Its place is in tiles, and its height in meters
    private static readonly Vector2 WhiteBagPlace = new Vector2(7.3f, 18.45f);
    private const float WhiteBagHeight = 0.12f;

    // ---- the page at the dead end
    private const float ReadSeconds = 1.5f;
    private const int HopeFromPage = 5;

    private const int HopeFromFood = 10;

    // The things a guard misses are seen from above the table, in meters.
    private const float SeenAtHeight = 0.8f;

    // ---------------------------------------------------------------- the things and the tasks

    /// <summary>
    /// Builds the things and the tasks of the day, in the order he is asked to do them. quietPlaces are the places where he can pray:
    /// the first one is his mattress. Returns the things he can take.
    /// </summary>
    public static List<Pickup> BuildDay(LevelSettings level, Transform things, Transform taskParent, GameObject game,
        DigSite digSite, int metersToDig, List<Interactable> quietPlaces, LevelGame built, List<Object> tasks)
    {
        LaterDayPlan plan = level.laterDay;
        LevelLayout layout = level.layout;
        var parts = new List<Pickup>();
        foreach (PlacedThing thing in plan.lampParts)
        {
            parts.Add(BuildThing(thing, things, layout, built));
        }
        built.LampParts = parts;
        var food = new List<Pickup>();
        foreach (PlacedThing thing in plan.food)
        {
            food.Add(BuildThing(thing, things, layout, built));
        }

        if (plan.hasLever)
        {
            tasks.Add(BuildLever(things, taskParent, layout, built, parts));
        }
        for (int i = 0; i < parts.Count; i++)
        {
            tasks.Add(PartTask(taskParent, plan.lampParts[i], parts[i], built.Carrier));
        }
        if (parts.Count > 0)
        {
            LevelTask lamp = BuildBench(things, taskParent, game, layout, built, parts, quietPlaces[0]);
            SetupTools.SetArray(lamp, "after", tasks.GetRange(tasks.Count - parts.Count, parts.Count).ToArray());
            tasks.Add(lamp);
            tasks.Add(BuildSandbags(things, taskParent, layout, digSite, lamp));
        }
        tasks.AddRange(DigTasks(level, things, taskParent, digSite, metersToDig, built, tasks));
        tasks.Add(FoodTask(taskParent, food, built));
        if (level.canWriteOnSandbag)
        {
            tasks.Add(WhiteSandbagTask(plan, things, taskParent, layout));
        }
        BuildPage(plan, things, layout, built);
        BuildSupport(game, digSite, metersToDig, built);

        var all = new List<Pickup>(parts);
        all.AddRange(food);
        return all;
    }

    private static Pickup BuildThing(PlacedThing thing, Transform things, LevelLayout layout, LevelGame built)
    {
        GameObject place = SmallThingsBuilder.AtPlace(things, layout, thing.places[0], thing.kind + " to Take", ShapeOf(thing.kind), out GameObject shape);
        Pickup pickup = LevelGameBuilder.MakePickup(place, shape, thing.kind, thing.prompt, thing.holdSeconds, built.Carrier);
        Interactable usable = SmallThingsBuilder.UsedFromItsPlace(place.GetComponent<Interactable>());
        if (thing.hasCurrent)
        {
            SetupTools.SetFlag(usable, "isLocked", true);
            SetupTools.SetText(usable, "promptWhileLocked", "there is current in it! First: pull the lever down");
            SetupTools.SetField(place.AddComponent<LiveCable>(), "power", built.Power);
        }
        if (thing.places.Count > 1)
        {
            OneOfPlaces one = place.AddComponent<OneOfPlaces>();
            SetupTools.SetField(one, "shape", shape.transform);
            SetupTools.SetVectors(one, "standPlaces", thing.places.ConvertAll(spot => layout.PlaceOf(spot.standAt)).ToArray());
            SetupTools.SetVectors(one, "shapePlaces", thing.places.ConvertAll(spot => layout.PlaceOf(spot.place) + Vector3.up * spot.height).ToArray());
        }
        return pickup;
    }

    private static System.Func<Transform, GameObject> ShapeOf(ItemKind kind)
    {
        return kind switch
        {
            ItemKind.Cable => SmallThingsBuilder.CableCoil,
            ItemKind.Bulb => SmallThingsBuilder.BulbOnBox,
            ItemKind.Water => SmallThingsBuilder.Bottle,
            _ => SmallThingsBuilder.Bread,
        };
    }

    /// <summary>The place of a task that is not a thing: somewhere he has to stand.</summary>
    private static Transform Spot(Transform things, LevelLayout layout, string name, Vector2 place)
    {
        Transform spot = SetupTools.Child(things, name).transform;
        spot.position = layout.PlaceOf(place);
        return spot;
    }

    /// <summary>A place where he holds the action key.</summary>
    private static Interactable WorkPlace(Transform things, LevelLayout layout, string name, Vector2 place, string prompt, float seconds)
    {
        Interactable usable = SetupTools.MakeUsable(Spot(things, layout, name, place).gameObject, prompt, seconds, true);
        SetupTools.SetNumber(usable, "reach", StandingRoom);
        return usable;
    }

    private static LevelTask UseTaskOf(Transform taskParent, Interactable thing, string title, string why, string thought, int hope, string reason, bool isOptional)
    {
        UseTask task = LevelGameBuilder.AddTask<UseTask>(taskParent, title, thought, hope, reason, isOptional, thing.transform);
        SetupTools.SetText(task, "hint", why);
        SetupTools.SetField(task, "thing", thing);
        // The words next to the key are the words of the journal.
        SetupTools.SetText(thing, "prompt", title);
        return task;
    }

    private static LevelTask BuildLever(Transform things, Transform taskParent, LevelLayout layout, LevelGame built, List<Pickup> parts)
    {
        Transform wall = SetupTools.Child(things, "Lever of the Electricity").transform;
        wall.SetPositionAndRotation(layout.PlaceOf(LeverPlace) + Vector3.up * LeverHeight, FacesSouth);
        GameObject lever = SmallThingsBuilder.Lever(wall);
        StandPlaces.Set(lever.GetComponent<Interactable>(), layout.PlaceOf(LeverStand), StandPlaces.TaskReach);
        PowerLever power = lever.GetComponent<PowerLever>();
        SetupTools.SetField(built.Power, "lever", power);

        PowerTask task = LevelGameBuilder.AddTask<PowerTask>(taskParent, "Pull the lever of the electricity down",
            "Dark. The camera is blind, and a guard is on his way to fix it. Fast!", 0, "", false, lever.transform);
        SetupTools.SetText(task, "hint", "the cable I need has current in it. It has to be off before I touch it");
        SetupTools.SetField(task, "power", built.Power);
        // The cable of the collapsed part has no current and nobody misses it, so the dark is not needed for it.
        SetupTools.SetArray(task, "neededFor", parts.FindAll(part => IsGuarded(part)).ToArray());
        return task;
    }

    /// <summary>True for a part he can take only in the dark, or while the guards' room is empty: the reasons to pull the lever.</summary>
    private static bool IsGuarded(Pickup part)
    {
        return part.Kind == ItemKind.Bulb || part.GetComponent<LiveCable>() != null;
    }

    private static LevelTask PartTask(Transform taskParent, PlacedThing thing, Pickup pickup, Carrier carrier)
    {
        TakeTask task = LevelGameBuilder.AddTask<TakeTask>(taskParent, thing.title, thing.thought, 0, "", false, pickup.transform);
        SetupTools.SetText(task, "hint", thing.why);
        SetupTools.SetField(task, "thing", pickup);
        SetupTools.SetText(pickup.GetComponent<Interactable>(), "prompt", thing.title);
        SetupTools.SetField(task, "carrier", carrier);
        return task;
    }

    private static LevelTask BuildBench(Transform things, Transform taskParent, GameObject game, LevelLayout layout, LevelGame built, List<Pickup> parts, Interactable prayer)
    {
        Interactable build = WorkPlace(things, layout, "Lamp to Build", BenchPlace, "build the light", BuildSeconds);
        LampBench bench = build.gameObject.AddComponent<LampBench>();
        SetupTools.SetArray(bench, "parts", parts.ToArray());
        SetupTools.SetField(bench, "stash", built.Stash);
        SetupTools.SetArray(bench, "waits", new Object[] { prayer });
        SetupTools.SetField(bench, "lampBuilt", GameAssets.LampBuilt);

        KeptAtHome kept = game.AddComponent<KeptAtHome>();
        SetupTools.SetField(kept, "carrier", built.Carrier);
        SetupTools.SetField(kept, "stash", built.Stash);
        SetupTools.SetField(kept, "cell", built.Cell);
        built.Thinkers.Add(kept);

        return UseTaskOf(taskParent, build, "Build the light on the mattress", "the cell is the only place where I can sit in quiet",
            "My hands remember how. The first light here that is mine.\nF lights it, and the battery lasts a minute.", HopeFromLamp, "my own light", false);
    }

    private static LevelTask BuildSandbags(Transform things, Transform taskParent, LevelLayout layout, DigSite digSite, LevelTask lamp)
    {
        Interactable move = WorkPlace(things, layout, "Sandbags to Use", SandbagsStand, "move the sandbags", MoveSandbagsSeconds);
        SetupTools.SetField(digSite, "opensWhenUsed", move);
        LevelTask task = UseTaskOf(taskParent, move, "Move the sandbags", "the sand there is soft. Behind them I can dig",
            "Behind the bags, a small hole.\nSomeone started to dig here before me.", 0, "", false);
        // Without a light there is no digging.
        WayTasksBuilder.OpenAfter(task, move, lamp);
        return task;
    }

    /// <summary>The digging, and what comes after it: going home on day 140, and the root and the sky on the last night.</summary>
    private static List<LevelTask> DigTasks(LevelSettings level, Transform things, Transform taskParent, DigSite digSite, int metersToDig, LevelGame built, List<Object> before)
    {
        LaterDayPlan plan = level.laterDay;
        LevelLayout layout = level.layout;
        SetupTools.SetNumber(digSite, "secondsForRoot", plan.rootSeconds);
        DigTask dig = LevelGameBuilder.AddTask<DigTask>(taskParent, plan.digTitle, "", 0, "", false, digSite.transform);
        SetupTools.SetText(dig, "hint", plan.digWhy);
        SetupTools.SetField(dig, "digSite", digSite);
        SetupTools.SetNumber(dig, "meters", metersToDig);
        // On day 140 the digging waits for the sandbags. On the last night it is the first task.
        SetupTools.SetArray(dig, "after", before.GetRange(Mathf.Max(0, before.Count - 1), Mathf.Min(1, before.Count)).ToArray());
        var tasks = new List<LevelTask> { dig };
        if (plan.endsAtHome)
        {
            HomeTask home = LevelGameBuilder.AddTask<HomeTask>(taskParent, "Go back to the cell and hide the shaft", "", 0, "", false, Spot(things, layout, "Home", HomePlace));
            SetupTools.SetText(home, "hint", "a guard who looks in has to see an ordinary cell");
            SetupTools.SetField(home, "cell", built.Cell);
            SetupTools.SetField(home, "way", built.Way);
            SetupTools.SetArray(home, "after", new Object[] { dig });
            tasks.Add(home);
            return tasks;
        }
        Vector2Int rootTile = layout.FindAll(LevelLayout.Root)[0];
        RootTask root = LevelGameBuilder.AddTask<RootTask>(taskParent, "Break the root", "I feel cold air.", 0, "", false, Spot(things, layout, "Root to Break", rootTile));
        SetupTools.SetText(root, "hint", "the last meter");
        SetupTools.SetField(root, "digSite", digSite);
        SetupTools.SetArray(root, "after", new Object[] { dig });
        tasks.Add(root);
        Vector2Int outTile = layout.FindAll(LevelLayout.WayOut)[0];
        ReachTask reach = LevelGameBuilder.AddTask<ReachTask>(taskParent, "Get out", "", 0, "", false, Spot(things, layout, "The Sky", outTile));
        SetupTools.SetText(reach, "hint", "the sky");
        SetupTools.SetField(reach, "hero", built.Hero);
        SetupTools.SetArray(reach, "after", new Object[] { root });
        tasks.Add(reach);
        return tasks;
    }

    private static LevelTask FoodTask(Transform taskParent, List<Pickup> food, LevelGame built)
    {
        KeepFoodTask task = LevelGameBuilder.AddTask<KeepFoodTask>(taskParent, "Food for the box",
            "Bread and water, in the box. It has to last.", HopeFromFood, "food and water", true, built.Stash.transform);
        SetupTools.SetText(task, "hint", "bread in the storeroom. There was water once on the guards' table, or in the corner of the hall");
        SetupTools.SetArray(task, "food", food.ToArray());
        SetupTools.SetField(task, "carrier", built.Carrier);
        SetupTools.SetField(task, "stash", built.Stash);
        SetupTools.SetField(task, "box", built.Stash.GetComponent<Interactable>());
        return task;
    }

    private static LevelTask WhiteSandbagTask(LaterDayPlan plan, Transform things, Transform taskParent, LevelLayout layout)
    {
        Interactable write = WorkPlace(things, layout, "White Sandbag to Write On", plan.whiteSandbagPlace, "write \"hostage\" on the white sandbag", WriteSeconds);
        // The bag waits there white, and after he wrote the word another one with the word takes its place.
        var bags = new GameObject[] { SmallThingsBuilder.WhiteSack(write.transform, false), SmallThingsBuilder.WhiteSack(write.transform, true) };
        foreach (GameObject bag in bags)
        {
            bag.transform.position = layout.PlaceOf(WhiteBagPlace) + Vector3.up * WhiteBagHeight;
        }
        bags[1].SetActive(false);
        ShownWhenUsed written = write.gameObject.AddComponent<ShownWhenUsed>();
        SetupTools.SetField(written, "shown", bags[1]);
        SetupTools.SetField(written, "hidden", bags[0]);
        return UseTaskOf(taskParent, write, "Write on the white sandbag", "one word, so they will know I am here",
            "\"Hostage\". So they will know I am here.", HopeFromWriting, "they will know I am here", true);
    }

    private static void BuildPage(LaterDayPlan plan, Transform things, LevelLayout layout, LevelGame built)
    {
        Interactable read = WorkPlace(things, layout, "Page to Read", plan.pagePlace, "read the page", ReadSeconds);
        // The simulation shows nothing there: he finds it with his hands.
        GameObject shape = SetupTools.Child(read.transform, "No Shape");
        HopeMemory page = read.gameObject.AddComponent<HopeMemory>();
        SetupTools.SetField(page, "hope", built.Hope);
        SetupTools.SetField(page, "shape", shape);
        SetupTools.SetNumber(page, "hopeGain", HopeFromPage);
        SetupTools.SetText(page, "memory", plan.page);
        SetupTools.SetText(page, "reason", "someone was here before me");
        SetupTools.SetField(page, "memoryFound", GameAssets.MemoryFound);
        built.Thinkers.Add(page);
    }

    private static void BuildSupport(GameObject game, DigSite digSite, int metersToDig, LevelGame built)
    {
        TunnelSupport support = game.AddComponent<TunnelSupport>();
        SetupTools.SetField(support, "digSite", digSite);
        SetupTools.SetField(support, "cell", built.Cell);
        SetupTools.SetField(support, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(support, "meterDug", GameAssets.MeterDug);
        SetupTools.SetNumber(support, "meters", metersToDig);
        built.Thinkers.Add(support);
    }

    // ---------------------------------------------------------------- the guards

    /// <summary>
    /// What the guards do on such a day: repair the electricity, check the cell again and again, notice what is gone,
    /// and come to the tunnel when they hear it. The team has to be built already.
    /// </summary>
    public static void BuildGuardsWork(LevelSettings level, GameObject game, GuardTeam team, GuardVision[] guards, LevelGame built)
    {
        LaterDayPlan plan = level.laterDay;
        built.Rounds = BuildRounds(plan, game, team, guards, built);
        BreakingPoint breaking = game.GetComponent<BreakingPoint>();
        if (plan.hasLever)
        {
            PowerRepair repair = game.AddComponent<PowerRepair>();
            SetupTools.SetField(repair, "power", built.Power);
            SetupTools.SetField(repair, "team", team);
            SetupTools.SetField(repair, "layout", level.layout);
            SetupTools.SetField(repair, "rounds", built.Rounds);
            SetErrandPlace(repair, "repair", plan.panelTile, FacesNorth);
            built.Thinkers.Add(repair);
            BuildMissing(plan, level.layout, game, team, breaking, built);
        }
        if (breaking != null)
        {
            SetupTools.SetField(breaking, "rounds", built.Rounds);
        }
        TunnelWatch watch = game.AddComponent<TunnelWatch>();
        SetupTools.SetField(watch, "team", team);
        SetupTools.SetField(watch, "alarm", game.GetComponent<NoiseAlarm>());
        SetupTools.SetField(watch, "hearing", built.Hearing);
        SetupTools.SetField(watch, "digSite", built.Hearing.GetComponent<DigSite>());
        Vector2Int sandbags = level.layout.FindAll(LevelLayout.Sandbags)[0];
        Vector2Int fromTunnel = LevelLayout.FourSides[0];
        SetErrandPlace(watch, "lookAtTheSandbags", sandbags + fromTunnel, FacesTheSandbags);
        foreach (string listening in new[] { "listen", "listenLonger" })
        {
            SetErrandPlace(watch, listening, sandbags + fromTunnel + fromTunnel, FacesTheSandbags);
        }
    }

    private static CellRounds BuildRounds(LaterDayPlan plan, GameObject game, GuardTeam team, GuardVision[] guards, LevelGame built)
    {
        CellRounds rounds = game.AddComponent<CellRounds>();
        // The last guard of the list goes first: the young one, then the suspicious one, and the lazy one only if there is nobody else.
        Object[] order = System.Array.ConvertAll(guards, guard => (Object)guard.GetComponent<GuardBrain>());
        System.Array.Reverse(order);
        SetupTools.SetField(rounds, "team", team);
        SetupTools.SetArray(rounds, "goesFirst", order);
        SetupTools.SetField(rounds, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(rounds, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(rounds, "cellCheckComing", GameAssets.CellCheckComing);
        SetupTools.SetFlag(rounds, "startsWithTheDay", plan.checksFromTheStart);
        SetupTools.SetNumber(rounds, "secondsToFirstCheck", plan.secondsToFirstCheck);
        SetupTools.SetNumber(rounds, "secondsBetweenChecks", plan.secondsBetweenChecks);
        SetupTools.SetNumber(rounds, "keysBeforeCheck", plan.keysBeforeCheck);
        return rounds;
    }

    private static void BuildMissing(LaterDayPlan plan, LevelLayout layout, GameObject game, GuardTeam team, BreakingPoint breaking, LevelGame built)
    {
        MissingThings missing = game.AddComponent<MissingThings>();
        SetupTools.SetField(missing, "team", team);
        SetupTools.SetField(missing, "rounds", built.Rounds);
        SetupTools.SetField(missing, "breakingPoint", breaking);
        var fields = new SerializedObject(missing);
        SerializedProperty known = fields.FindProperty("known");
        for (int i = 0; i < plan.lampParts.Count; i++)
        {
            PlacedThing thing = plan.lampParts[i];
            if (!thing.isMissed)
            {
                continue;
            }
            known.arraySize++;
            SerializedProperty one = known.GetArrayElementAtIndex(known.arraySize - 1);
            one.FindPropertyRelative("thing").objectReferenceValue = built.LampParts[i];
            one.FindPropertyRelative("place").vector3Value = layout.PlaceOf(thing.places[0].standAt) + Vector3.up * SeenAtHeight;
            one.FindPropertyRelative("name").stringValue = thing.kind == ItemKind.Bulb ? "the bulb" : "the cable";
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
        built.Thinkers.Add(missing);
    }

    private static void SetErrandPlace(Object target, string errand, Vector2Int tile, float facing)
    {
        var fields = new SerializedObject(target);
        SerializedProperty place = fields.FindProperty(errand);
        place.FindPropertyRelative("tile").vector2IntValue = tile;
        place.FindPropertyRelative("facing").floatValue = facing;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }
}
