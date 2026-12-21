using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the saved data: the progress only goes forward, every stage has one record, and nothing is lost on the way to text and back.</summary>
public class PlayerSaveTests
{
    private const string Easy = "LevelEasy";

    [Test]
    public void ANewPlayerFinishedNothing()
    {
        Assert.AreEqual(0, new PlayerSave().stagesDone);
    }

    [Test]
    public void FinishingAStageMovesThePlayerPastIt()
    {
        var save = new PlayerSave();
        save.FinishStage(0);
        Assert.AreEqual(1, save.stagesDone);
        save.FinishStage(2);
        Assert.AreEqual(3, save.stagesDone);
    }

    [Test]
    public void PlayingAnEarlyStageAgainDoesNotTakeThePlayerBack()
    {
        var save = new PlayerSave();
        save.FinishStage(2);
        save.FinishStage(0);
        Assert.AreEqual(3, save.stagesDone);
    }

    [Test]
    public void AStageHasOneRecord()
    {
        var save = new PlayerSave();
        save.Stage(Easy).catches++;
        save.Stage(Easy).catches++;
        Assert.AreEqual(2, save.Stage(Easy).catches);
        Assert.AreEqual(1, save.stages.Count);
    }

    [Test]
    public void TheFoodInTheBoxWaitsForItsDayAndTheLastOneCounts()
    {
        const string Medium = "LevelMedium";
        var save = new PlayerSave();
        Assert.IsEmpty(save.FoodFor(Medium));
        save.KeepFoodFor(Medium, new List<KeptMeal> { new KeptMeal { mouthfulsLeft = 5 }, new KeptMeal { isWater = true, mouthfulsLeft = 2 } });
        save.KeepFoodFor(Medium, new List<KeptMeal> { new KeptMeal { isWater = true, mouthfulsLeft = 3 } });

        PlayerSave back = JsonUtility.FromJson<PlayerSave>(JsonUtility.ToJson(save));
        List<KeptMeal> food = back.FoodFor(Medium);
        Assert.AreEqual(1, food.Count);
        Assert.IsTrue(food[0].isWater);
        Assert.AreEqual(3, food[0].mouthfulsLeft);

        save.KeepFoodFor(Medium, new List<KeptMeal>());
        Assert.IsEmpty(save.FoodFor(Medium), "The box was empty.");
    }

    [Test]
    public void TheFastestWinIsKept()
    {
        var record = new StageRecord();
        record.AddWin(100f);
        record.AddWin(80f);
        record.AddWin(90f);
        Assert.AreEqual(3, record.wins);
        Assert.AreEqual(80f, record.fastestWinSeconds);
    }

    [Test]
    public void ASaveReadBackFromTextIsTheSame()
    {
        var save = new PlayerSave { playerName = "tester" };
        save.FinishStage(1);
        save.Stage(Easy).catches = 4;
        save.Stage(Easy).AddWin(75.5f);

        PlayerSave read = JsonUtility.FromJson<PlayerSave>(JsonUtility.ToJson(save));

        Assert.AreEqual("tester", read.playerName);
        Assert.AreEqual(2, read.stagesDone);
        Assert.AreEqual(4, read.Stage(Easy).catches);
        Assert.AreEqual(75.5f, read.Stage(Easy).fastestWinSeconds);
    }
}
