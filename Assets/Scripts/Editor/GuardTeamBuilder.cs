using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Connects the guards who think (GuardBuilder.BuildThinking) to each other and to the hero: the team, the cameras that call them,
/// and what they hear and see of the wall of the cell.
/// </summary>
public static class GuardTeamBuilder
{
    /// <summary>Builds the team of a level with a guard plan. Returns the watch over the wall, for the danger meter.</summary>
    public static WallWatch Build(LevelSettings level, GameObject game, GameObject hero, LevelGame built, GuardVision[] guards, List<Vector2Int> furniture)
    {
        LevelLayout layout = level.layout;
        SeizedThings seized = game.AddComponent<SeizedThings>();
        SetupTools.SetField(seized, "carrier", built.Carrier);
        SetupTools.SetField(seized, "stash", built.Stash);

        GuardTeam team = game.AddComponent<GuardTeam>();
        var brains = new Object[guards.Length];
        for (int i = 0; i < guards.Length; i++)
        {
            brains[i] = guards[i].GetComponent<GuardBrain>();
            SetupTools.SetField(brains[i], "team", team);
        }
        Vector2Int door = layout.FindAll(LevelLayout.Door)[0];
        Vector2Int inward = InwardFrom(layout, door);
        SetupTools.SetArray(team, "guards", brains);
        SetupTools.SetField(team, "layout", layout);
        SetupTools.SetField(team, "hero", hero.GetComponent<FirstPersonMovement>());
        SetupTools.SetField(team, "cell", built.Cell);
        SetupTools.SetField(team, "way", built.Way);
        SetupTools.SetField(team, "seizedThings", seized);
        SetupTools.SetField(team, "playerCaught", GameAssets.PlayerCaught);
        var fields = new SerializedObject(team);
        fields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        fields.FindProperty("insideTheCell").vector2IntValue = door + inward;
        fields.FindProperty("outsideTheCell").vector2IntValue = door - inward;
        SerializedProperty taken = fields.FindProperty("furniture");
        taken.arraySize = furniture.Count;
        for (int i = 0; i < furniture.Count; i++)
        {
            taken.GetArrayElementAtIndex(i).vector2IntValue = furniture[i];
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
        built.Thinkers.Add(team);

        foreach (CameraSweep camera in Object.FindObjectsByType<CameraSweep>(FindObjectsSortMode.None))
        {
            SetupTools.SetFlag(camera.GetComponent<GuardVision>(), "catchesByItself", false);
            SetupTools.SetField(camera.gameObject.AddComponent<CameraAlarm>(), "team", team);
        }

        WallWatch watch = game.AddComponent<WallWatch>();
        SetupTools.SetField(watch, "team", team);
        SetupTools.SetField(watch, "way", built.Way);
        SetupTools.SetField(watch, "cell", built.Cell);
        SetupTools.SetNumber(watch, "walls", LayerMask.GetMask(GameAssets.WallsLayer));
        built.Thinkers.Add(watch);
        return watch;
    }

    /// <summary>The tiles where a guard starts or does something. Nothing of the dressing stands there.</summary>
    public static HashSet<Vector2Int> TilesToKeepFree(GuardPlan plan)
    {
        var tiles = new HashSet<Vector2Int>();
        foreach (GuardActivity activity in plan.activities)
        {
            tiles.Add(activity.tile);
        }
        foreach (GuardCharacter character in plan.characters)
        {
            tiles.Add(character.startTile);
        }
        return tiles;
    }

    /// <summary>The step from the door into the cell.</summary>
    private static Vector2Int InwardFrom(LevelLayout layout, Vector2Int door)
    {
        HashSet<Vector2Int> cell = layout.CellTiles();
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (cell.Contains(door + side))
            {
                return side;
            }
        }
        return Vector2Int.zero;
    }
}
