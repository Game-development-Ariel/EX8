using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

/// <summary>
/// Everything that is saved about one player: how far he got, and what he did in every stage.
/// It is only data and simple rules, with no cloud and no scene, so it can be tested alone.
/// </summary>
[Serializable]
[Preserve]
public class PlayerSave
{
    [Preserve] public string playerName = "";

    /// <summary>How many stages are behind him: 0 for a new player, 1 after the tutorial, and so on.</summary>
    [Preserve] public int stagesDone;

    [Preserve] public List<StageRecord> stages = new List<StageRecord>();

    /// <summary>The food that waits in his box, for every stage that has some.</summary>
    [Preserve] public List<FoodBoxRecord> boxes = new List<FoodBoxRecord>();

    /// <summary>What waits in the box when this stage begins. A copy, so the save stays for the next try.</summary>
    public List<KeptMeal> FoodFor(string stageName)
    {
        FoodBoxRecord box = boxes.Find(one => one.stage == stageName);
        return box != null ? new List<KeptMeal>(box.meals) : new List<KeptMeal>();
    }

    /// <summary>What will wait in the box when this stage begins. It takes the place of what was there before.</summary>
    public void KeepFoodFor(string stageName, List<KeptMeal> meals)
    {
        boxes.RemoveAll(one => one.stage == stageName);
        if (meals.Count > 0)
        {
            boxes.Add(new FoodBoxRecord { stage = stageName, meals = meals });
        }
    }

    /// <summary>The record of a stage. A stage that was never played gets a new empty record.</summary>
    public StageRecord Stage(string stageName)
    {
        StageRecord record = stages.Find(one => one.stage == stageName);
        if (record == null)
        {
            record = new StageRecord { stage = stageName };
            stages.Add(record);
        }
        return record;
    }

    /// <summary>
    /// Remembers that a stage is finished. Stages are counted from 0, the tutorial.
    /// Playing an early stage again never takes the player back.
    /// </summary>
    public void FinishStage(int stageNumber)
    {
        stagesDone = Math.Max(stagesDone, stageNumber + 1);
    }
}
