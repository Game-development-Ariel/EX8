using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>Tests of the guards who think, without a scene: their plan fits the map, they find ways, and they choose sensibly.</summary>
public class GuardPlanTests
{
    private const string EasyLevelPath = "Assets/Data/Levels/EasyLevel.asset";
    private const int Seeds = 12;
    private const float Variety = 3f;

    private LevelSettings level;
    private GuardMap map;

    [SetUp]
    public void LoadTheLevel()
    {
        level = AssetDatabase.LoadAssetAtPath<LevelSettings>(EasyLevelPath);
        map = new GuardMap(level.layout, new Vector2Int[0]);
    }

    [Test]
    public void ThePlanFitsTheMap()
    {
        Assert.IsEmpty(level.guardPlan.Problems(level.layout));
        Assert.AreEqual(2, level.guardPlan.characters.Count);
    }

    [Test]
    public void EveryActivityCanBeReachedAndEveryWayStaysOutOfTheWalls()
    {
        foreach (GuardCharacter character in level.guardPlan.characters)
        {
            foreach (GuardActivity activity in level.guardPlan.activities)
            {
                for (int seed = 0; seed < Seeds; seed++)
                {
                    List<Vector3> way = GuardPaths.Find(map, character.startTile, activity.tile, Variety, seed);
                    Vector3 at = map.PlaceOf(character.startTile);
                    foreach (Vector3 next in way)
                    {
                        Assert.IsTrue(map.IsClearLine(at, next) || Vector3.Distance(at, next) <= level.layout.tileSize + Mathf.Epsilon, activity.name);
                        at = next;
                    }
                    Assert.AreEqual(map.PlaceOf(activity.tile), at, activity.name);
                }
            }
        }
    }

    [Test]
    public void ManyTripsHaveMoreThanOneWay()
    {
        int trips = 0;
        int tripsWithChoice = 0;
        foreach (GuardActivity from in level.guardPlan.activities)
        {
            foreach (GuardActivity to in level.guardPlan.activities)
            {
                if (from == to)
                {
                    continue;
                }
                var ways = new HashSet<string>();
                for (int seed = 0; seed < Seeds; seed++)
                {
                    ways.Add(string.Join(" ", GuardPaths.Find(map, from.tile, to.tile, Variety, seed)));
                }
                trips++;
                tripsWithChoice += ways.Count > 1 ? 1 : 0;
            }
        }
        Assert.Greater(tripsWithChoice, trips / 3, $"Only {tripsWithChoice} of {trips} trips can't be known in advance.");
    }

    [Test]
    public void NoGuardGetsIntoTheShaftOrBehindIt()
    {
        foreach (char symbol in new[] { LevelLayout.ShaftFloor, LevelLayout.CollapsedFloor, LevelLayout.Stones })
        {
            foreach (Vector2Int tile in level.layout.FindAll(symbol))
            {
                Assert.IsFalse(map.CanWalk(tile), symbol + " " + tile);
                Assert.IsTrue(map.CanWalk(map.Nearest(tile)));
            }
        }
    }

    [Test]
    public void WhoeverSitsOrSleepsHasASeatNearTheTileHeWalksTo()
    {
        const float FarthestSeat = 2f;
        foreach (GuardActivity activity in level.guardPlan.activities)
        {
            if (activity.HasSeat)
            {
                Assert.Less(Vector2.Distance(activity.seat, activity.tile), FarthestSeat, activity.name);
            }
        }
    }

    [Test]
    public void TheErrandsOfDay23AreAllAboutTheHero()
    {
        GuardPlan plan = level.guardPlan;
        foreach (GuardErrand errand in new[] { plan.searchTheCell, plan.lookIntoTheCell, plan.blockTheWay, plan.lookForTheNoise, plan.listenByTheCell, plan.listenLonger })
        {
            Assert.IsTrue(errand.isAboutHero);
            Assert.Greater(errand.seconds, 0f);
            Assert.IsTrue(map.CanWalk(errand.tile), errand.tile.ToString());
        }
    }

    [Test]
    public void AWorriedGuardLeavesHisTeaAndGoesToLook()
    {
        Assert.Greater(Wish(true, 0f), Wish(false, 0f) * 0.99f);
        Assert.Greater(Wish(false, 1f), Wish(true, 1f));
        Assert.AreEqual(0f, Wish(true, 1f));
    }

    [Test]
    public void WhatHeDidJustNowHeWantsLess()
    {
        Assert.Greater(GuardChoice.Wish(1f, true, 0f, 90f, 90f, 5f, 30f, 1f), GuardChoice.Wish(1f, true, 0f, 1f, 90f, 5f, 30f, 1f));
        Assert.Greater(GuardChoice.Wish(1f, true, 0f, 90f, 90f, 5f, 30f, 1f), GuardChoice.Wish(1f, true, 0f, 90f, 90f, 50f, 30f, 1f));
    }

    [Test]
    public void TheRoomsHaveTheHeightsOfTheMap()
    {
        LevelLayout layout = level.layout;
        float shaft = layout.HeightAt(layout.FindAll(LevelLayout.ShaftFloor)[0]);
        float corridor = layout.HeightAt(layout.FindAll(LevelLayout.Door)[0]);
        float hall = layout.HeightAt(layout.FindAll(LevelLayout.HallFloor)[0]);
        Assert.Less(shaft, corridor);
        Assert.Less(corridor, hall);
        Assert.AreEqual(hall, layout.TallestRoom);
    }

    private static float Wish(bool isRest, float worry)
    {
        return GuardChoice.Wish(1f, isRest, worry, 90f, 90f, 5f, 30f, 1f);
    }
}
