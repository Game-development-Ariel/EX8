using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the tasks of a day with a hidden way: bread, water and a spade from the tunnel, the box in the cell, and opening the shaft.
/// Every task has its reason, waits for the ones before it, and ties its thing to it, so nothing is offered before he knows what it is for.
/// </summary>
public static class WayTasksBuilder
{
    private const int HopeFromKeeping = 10;
    private const string ReasonOfKeeping = "food and water";

    // Where he stands for every thing, in tiles from the middle of the thing's tile, to the right and down on the map.
    private static readonly Vector2 InFrontOfFood = new Vector2(0f, -0.4f);
    private static readonly Vector2 NextToSpade = new Vector2(0f, 0.4f);
    private static readonly Vector2 NextToBox = new Vector2(0.4f, 0.7f);

    /// <summary>The tasks from the food to the open shaft. They open when the wind task is done.</summary>
    public static List<LevelTask> Build(LevelLayout layout, Transform taskParent, GameObject game, Carrier carrier, LevelGame built, List<Pickup> pickups, LevelTask wind)
    {
        TakeTask bread = Take(taskParent, layout, carrier, pickups, ItemKind.Food, LevelLayout.Food, InFrontOfFood, wind,
            "Take bread from the storeroom",
            "I am hungry, and hunger drops the hope twice as fast.",
            "Bread. R to eat it now, or keep it for the box in the cell.");
        TakeTask water = Take(taskParent, layout, carrier, pickups, ItemKind.Water, LevelLayout.Water, InFrontOfFood, wind,
            "Take water from the storeroom",
            "Water that is not salty. It is kept in the box too.",
            "Water. R to drink it now, or keep it for the box in the cell.");
        TakeTask spade = Take(taskParent, layout, carrier, pickups, ItemKind.Spade, LevelLayout.Spade, NextToSpade, wind,
            "Find a folding spade in the tunnel",
            "Somebody once dug in the narrow passage between the hall and the storeroom. Maybe a tool is left there. Without it the stones in the cell won't move.",
            "A folding spade. Whoever dug here left it. Now I can open the wall.");
        KeepFoodTask keep = Keep(layout, taskParent, carrier, built.Stash, pickups, bread, water);
        UseTask open = Open(taskParent, built.Way.StonesToMove, keep, spade);

        WallTool tool = game.AddComponent<WallTool>();
        SetupTools.SetField(tool, "carrier", carrier);
        SetupTools.SetField(tool, "stash", built.Stash);
        SetupTools.SetField(tool, "cell", built.Cell);
        built.Thinkers.Add(tool);
        WayThoughts thoughts = game.AddComponent<WayThoughts>();
        SetupTools.SetField(thoughts, "way", built.Way);
        built.Thinkers.Add(thoughts);
        return new List<LevelTask> { bread, water, spade, keep, open };
    }

    /// <summary>A thing can be used only while its task is open, and the task waits for the others.</summary>
    public static void OpenAfter(LevelTask task, Interactable thing, params Object[] others)
    {
        SetupTools.SetArray(task, "after", others);
        SetupTools.SetField(thing.gameObject.AddComponent<OpenWithTask>(), "task", task);
    }

    private static TakeTask Take(Transform taskParent, LevelLayout layout, Carrier carrier, List<Pickup> pickups, ItemKind kind, char letter, Vector2 stand,
        LevelTask wind, string title, string why, string thought)
    {
        Pickup pickup = pickups.Find(one => one.Kind == kind);
        Interactable thing = pickup.GetComponent<Interactable>();
        StandPlaces.Set(thing, layout, layout.FindAll(letter)[0], stand, StandPlaces.TaskReach);
        SetupTools.SetText(thing, "prompt", title);
        TakeTask task = LevelGameBuilder.AddTask<TakeTask>(taskParent, title, thought, 0, "", false, pickup.transform);
        SetupTools.SetText(task, "hint", why);
        SetupTools.SetField(task, "thing", pickup);
        SetupTools.SetField(task, "carrier", carrier);
        OpenAfter(task, thing, wind);
        return task;
    }

    private static KeepFoodTask Keep(LevelLayout layout, Transform taskParent, Carrier carrier, Stash stash, List<Pickup> pickups, LevelTask bread, LevelTask water)
    {
        FoodBox box = stash.GetComponent<FoodBox>();
        Interactable thing = box.GetComponent<Interactable>();
        StandPlaces.Set(thing, layout, layout.FindAll(LevelLayout.FoodBox)[0], NextToBox, StandPlaces.TaskReach);
        KeepFoodTask task = LevelGameBuilder.AddTask<KeepFoodTask>(taskParent, "Put the bread and the water in the box in the cell",
            "Bread and water in the box. Slowly, so it lasts. Next to it: R to eat and drink.",
            HopeFromKeeping, ReasonOfKeeping, false, box.transform);
        SetupTools.SetText(task, "hint", "What is in the box is safe, and I can eat and drink from it later.");
        SetupTools.SetArray(task, "food", pickups.FindAll(one => one.Kind == ItemKind.Food || one.Kind == ItemKind.Water).ToArray());
        SetupTools.SetField(task, "carrier", carrier);
        SetupTools.SetField(task, "stash", stash);
        SetupTools.SetField(task, "box", thing);
        SetupTools.SetArray(task, "after", new Object[] { bread, water });
        SetupTools.SetField(box, "keepTask", task);
        return task;
    }

    private static UseTask Open(Transform taskParent, Interactable stones, LevelTask keep, LevelTask spade)
    {
        const string Title = "Open the shaft in the cell";
        SetupTools.SetText(stones, "prompt", Title);
        UseTask task = LevelGameBuilder.AddTask<UseTask>(taskParent, Title,
            "The shaft is open. Now I have to hide it: if a guard sees an opening in the wall, he will close it.", 0, "", false, stones.transform);
        SetupTools.SetText(task, "hint", "Moving stones is loud and leaves signs. A guard is close? Stop, and hide it with the blanket (Q) before he sees.");
        SetupTools.SetField(task, "thing", stones);
        OpenAfter(task, stones, keep, spade);
        return task;
    }
}
