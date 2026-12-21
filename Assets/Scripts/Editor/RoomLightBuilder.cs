using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Keeps in the scene which lamps reach every tile, and connects the guards who think to it, so each is lit by the room he is in.</summary>
public static class RoomLightBuilder
{
    /// <summary>groups are the groups of light of every open tile, as SceneryBuilder found them.</summary>
    public static void Build(LevelLayout layout, Dictionary<Vector2Int, uint> groups, Transform tunnel)
    {
        RoomLights rooms = tunnel.gameObject.AddComponent<RoomLights>();
        SetupTools.SetField(rooms, "layout", layout);
        var fields = new SerializedObject(rooms);
        SerializedProperty saved = fields.FindProperty("groups");
        saved.arraySize = layout.RowCount * layout.ColumnCount;
        for (int i = 0; i < saved.arraySize; i++)
        {
            // Rows follow each other, so the remainder is the column.
            var tile = new Vector2Int(i % layout.ColumnCount, i / layout.ColumnCount);
            saved.GetArrayElementAtIndex(i).uintValue = groups.TryGetValue(tile, out uint reached) ? reached : 0;
        }
        fields.ApplyModifiedPropertiesWithoutUndo();

        foreach (GuardBrain guard in Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None))
        {
            SetupTools.SetField(guard.gameObject.AddComponent<LitByRoom>(), "rooms", rooms);
        }
    }
}
