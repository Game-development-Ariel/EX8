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
            Assert.IsNotEmpty(layout.guards, layout.name);
            foreach (GuardRoute route in layout.guards)
            {
                Assert.IsEmpty(route.Problems(layout), layout.name + ": " + string.Join(" ", route.Problems(layout)));
            }
        }
    }

    [Test]
    public void EveryLevelHasMoreEyesThanTheOneBeforeAndCamerasNoNarrower()
    {
        int eyesBefore = 0;
        float coneBefore = 0f;
        foreach (string path in LevelPaths)
        {
            LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(path);
            LevelLayout layout = level.layout;
            int cameras = layout.FindAll(LevelLayout.CameraOne).Count + layout.FindAll(LevelLayout.CameraTwo).Count;
            int eyes = layout.guards.Count + cameras;

            Assert.Greater(eyes, eyesBefore, level.name);
            // The playtest bots showed that a wider cone on the medium level closes the junction, so it may stay the same.
            Assert.GreaterOrEqual(level.cameraConeAngle, coneBefore, level.name);
            eyesBefore = eyes;
            coneBefore = level.cameraConeAngle;
        }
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

    // One tile in the middle of each way between the junction and the storeroom of the easy level, as (column, row).
    private static readonly Vector2Int WestPassage = new Vector2Int(11, 6);
    private static readonly Vector2Int MiddlePassage = new Vector2Int(16, 5);
    private static readonly Vector2Int EastPassage = new Vector2Int(20, 5);
    private static readonly Vector2Int Shaft = new Vector2Int(8, 7);

    [Test]
    public void OnTheEasyLevelEachOfTheFourWaysLeadsToTheFoodByItself()
    {
        LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelSettings>(LevelPaths[0]).layout;
        var ways = new[] { WestPassage, MiddlePassage, EastPassage, Shaft };
        Vector2Int food = layout.FindAll(LevelLayout.Food)[0];
        foreach (Vector2Int open in ways)
        {
            Dictionary<Vector2Int, int> steps = layout.StepsFrom(layout.HeroStartTile(),
                tile => layout.IsWalkable(tile) && (tile == open || System.Array.IndexOf(ways, tile) < 0));

            Assert.IsTrue(steps.ContainsKey(food), "Only through " + open);
        }
        Assert.IsFalse(layout.StepsFrom(layout.HeroStartTile(),
            tile => layout.IsWalkable(tile) && System.Array.IndexOf(ways, tile) < 0).ContainsKey(food), "There is a fifth way.");
    }
}
