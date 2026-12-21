using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Tests of the real level assets in the project: every map uses only the legend, is a rectangle, has a mattress and a
/// cell door, every guard can walk his route, and each level is harder than the one before it.
/// </summary>
public class LevelAssetsTests
{
    private static readonly string[] LevelPaths =
    {
        "Assets/Data/Levels/EasyLevel.asset",
        "Assets/Data/Levels/MediumLevel.asset",
        "Assets/Data/Levels/HardLevel.asset",
    };

    private const string TutorialPath = "Assets/Data/TutorialLayout.asset";

    private static IEnumerable<LevelLayout> AllLayouts()
    {
        yield return AssetDatabase.LoadAssetAtPath<LevelLayout>(TutorialPath);
        foreach (string path in LevelPaths)
        {
            yield return AssetDatabase.LoadAssetAtPath<LevelSettings>(path).layout;
        }
    }

    [Test]
    public void EveryMapIsAWellFormedRectangleOfKnownSymbols()
    {
        foreach (LevelLayout layout in AllLayouts())
        {
            Assert.IsNotNull(layout);
            Assert.IsEmpty(layout.UnknownSymbols(), layout.name);
            Assert.IsEmpty(layout.RowsOfWrongLength(), layout.name);
            Assert.AreEqual(1, layout.FindAll(LevelLayout.Mattress).Count, layout.name);
            Assert.AreEqual(1, layout.FindAll(LevelLayout.Door).Count, layout.name);
        }
    }

    [Test]
    public void EveryGuardCanWalkHisRoute()
    {
        foreach (LevelLayout layout in AllLayouts())
        {
            foreach (GuardRoute route in layout.guards)
            {
                Assert.IsEmpty(route.Problems(layout), layout.name + ": " + string.Join(" ", route.Problems(layout)));
            }
        }
    }

    [Test]
    public void EveryLevelHasGuardsAndOnlyOfOneKind()
    {
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);
            bool hasRoutes = level.layout.guards.Count > 0;

            Assert.AreNotEqual(hasRoutes, level.guardPlan != null, level.name + ": either routes on the map or a plan.");
        }
    }

    [Test]
    public void NoLevelHasFewerEyesOrNarrowerCamerasAndTheLastHasTheMost()
    {
        int firstEyes = 0;
        int eyesBefore = 0;
        float coneBefore = 0f;
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);
            LevelLayout layout = level.layout;
            int cameras = layout.FindAll(LevelLayout.CameraOne).Count + layout.FindAll(LevelLayout.CameraTwo).Count;
            int guards = level.guardPlan != null ? level.guardPlan.characters.Count : layout.guards.Count;
            int eyes = guards + cameras;

            Assert.GreaterOrEqual(eyes, eyesBefore, level.name);
            firstEyes = firstEyes == 0 ? eyes : firstEyes;
            // The playtest bots showed that a wider cone on the medium level closes the junction, so it may stay the same.
            Assert.GreaterOrEqual(level.cameraConeAngle, coneBefore, level.name);
            eyesBefore = eyes;
            coneBefore = level.cameraConeAngle;
        }
        Assert.Greater(eyesBefore, firstEyes, "The young guard is there only on the last night.");
    }

    [Test]
    public void EveryLevelHasItsOwnScene()
    {
        var scenes = new HashSet<string>();
        foreach (string path in LevelPaths)
        {
            Assert.IsTrue(scenes.Add(AssetDatabase.LoadAssetAtPath<LevelSettings>(path).sceneName), path);
        }
    }

    [Test]
    public void EveryMemoryOnTheMapHasItsWords()
    {
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);

            Assert.AreEqual(level.layout.FindAll(LevelLayout.Memory).Count, level.memories.Length, level.name);
        }
    }

    [Test]
    public void HePraysOnlyOnTheMattressAndInHidingPlacesNextToAWall()
    {
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);
            LevelLayout layout = level.layout;
            int hidingPlaces = level.praysInHidingPlaces ? layout.FindAll(LevelLayout.Hiding).Count : 0;

            List<Vector2Int> tiles = level.PrayerTiles();

            Assert.AreEqual(1 + hidingPlaces, tiles.Count, level.name);
            foreach (Vector2Int tile in tiles)
            {
                char symbol = layout.SymbolAt(tile);
                Assert.IsTrue(symbol == LevelLayout.Mattress || symbol == LevelLayout.Hiding, level.name + " " + tile);
                Vector2Int wall = layout.WallToLookAt(tile);
                Assert.IsTrue(layout.IsWall(wall), level.name + " " + tile + ": the sign needs a wall.");
                Assert.IsTrue(layout.IsNiche(tile) || wall != tile + layout.FirstWallSide(tile),
                    level.name + " " + tile + ": the crates cover the sign.");
            }
        }
    }

    [Test]
    public void OnTheEasyLevelTheFoodHasMoreThanOneWay()
    {
        LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelSettings>(LevelPaths[0]).layout;
        Vector2Int food = layout.FindAll(LevelLayout.Food)[0];
        Vector2Int door = layout.FindAll(LevelLayout.Door)[0];
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(door, layout.IsWalkable);
        Assert.IsTrue(steps.ContainsKey(food));

        // No single tile of the hall closes the way.
        foreach (Vector2Int closed in layout.FindAll(LevelLayout.HallFloor))
        {
            Assert.IsTrue(layout.StepsFrom(door, tile => layout.IsWalkable(tile) && tile != closed).ContainsKey(food), closed.ToString());
        }
    }
}
