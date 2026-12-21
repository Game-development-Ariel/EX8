using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds what makes a side way worth taking: the memories of the family, the verse at the tally marks, and the hiding places
/// where a guard who walks by doesn't feel the hero. Which of them a level has is written in its map and in its LevelSettings asset.
/// </summary>
public static class DiscoveryBuilder
{
    // Seconds of holding the action key at a memory.
    private const float ReadSeconds = 1.5f;

    // Where he stands to read it, in tiles from the middle of its tile, to the right and down on the map.
    private static readonly Vector2 InFrontOfNote = new Vector2(-0.4f, -0.4f);

    // The page lies on the floor and glows softly, so it is seen from the passage outside its corner.
    private static readonly Vector3 PageSize = new Vector3(0.21f, 0.01f, 0.3f);
    private const float PageTurn = 20f;
    private static readonly Color PaperColor = new Color(0.86f, 0.8f, 0.66f);
    private static readonly Color GlowColor = new Color(1f, 0.78f, 0.5f);
    private const float GlowRange = 3f;
    private const float GlowIntensity = 1.1f;
    private const float GlowHeight = 0.5f;

    /// <summary>A page on every memory tile of the map, each with its own memory from the level's list.</summary>
    public static void BuildMemories(LevelSettings level, Transform things, LevelGame built)
    {
        List<Vector2Int> tiles = level.layout.FindAll(LevelLayout.Memory);
        if (tiles.Count != level.memories.Length)
        {
            Debug.LogError($"{level.name}: the map has {tiles.Count} memory tiles ('m') and the list has {level.memories.Length} memories.");
        }
        for (int i = 0; i < tiles.Count && i < level.memories.Length; i++)
        {
            GameObject place = SetupTools.Child(things, "Memory");
            place.transform.position = level.layout.TileCenter(tiles[i]);
            // The shape is hidden when the memory is found, so it is an object of its own.
            Transform shape = SetupTools.Child(place.transform, "Page and Glow").transform;
            PropBuilder.Shape(shape, "Page", PrimitiveType.Cube, Vector3.up * (PageSize.y * Proportions.Half), PageSize, GameAssets.Plain("Paper", PaperColor))
                .transform.localRotation = Quaternion.Euler(0f, PageTurn, 0f);
            PropBuilder.Glow(shape, GlowColor, GlowRange, GlowIntensity).transform.localPosition = Vector3.up * GlowHeight;

            Interactable note = SetupTools.MakeUsable(place, "read the note", ReadSeconds, true);
            StandPlaces.Set(note, level.layout, tiles[i], InFrontOfNote, StandPlaces.SideReach);
            SetupTools.SetNumber(note, "memory", (int)WorkMemory.LostWhenReleased);
            HopeMemory memory = place.AddComponent<HopeMemory>();
            SetupTools.SetField(memory, "hope", built.Hope);
            SetupTools.SetField(memory, "shape", shape.gameObject);
            SetupTools.SetText(memory, "memory", level.memories[i]);
            SetupTools.SetField(memory, "memoryFound", GameAssets.MemoryFound);
            built.Thinkers.Add(memory);
        }
    }

    /// <summary>The verse he sees when he looks at the tally marks. Nothing is built in a level without one.</summary>
    public static void AddVerse(LevelSettings level, GameObject marks, Prayer prayer, VerseSight verses)
    {
        if (level.verseAtTheMarks.IsEmpty)
        {
            return;
        }
        VerseOnTheWall verse = marks.AddComponent<VerseOnTheWall>();
        SetupTools.SetField(verse, "prayer", prayer);
        SetupTools.SetField(verse, "verses", verses);
        var fields = new SerializedObject(verse);
        SerializedProperty words = fields.FindProperty("verse");
        words.FindPropertyRelative("text").stringValue = level.verseAtTheMarks.text;
        words.FindPropertyRelative("source").stringValue = level.verseAtTheMarks.source;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>
    /// Lets the guards feel the hero when he stands close to them, except in the hiding places of the map.
    /// Nothing changes in a level where the distance is 0.
    /// </summary>
    public static void LetGuardsFeel(LevelSettings level, GameObject game, GuardVision[] guards)
    {
        if (level.guardsFeelWithinMeters <= 0f)
        {
            return;
        }
        HidingPlaces hiding = game.AddComponent<HidingPlaces>();
        List<Vector2Int> tiles = level.layout.FindAll(LevelLayout.Hiding);
        var fields = new SerializedObject(hiding);
        SerializedProperty places = fields.FindProperty("places");
        places.arraySize = tiles.Count;
        for (int i = 0; i < tiles.Count; i++)
        {
            places.GetArrayElementAtIndex(i).vector3Value = level.layout.TileCenter(tiles[i]);
        }
        fields.ApplyModifiedPropertiesWithoutUndo();

        foreach (GuardVision vision in guards)
        {
            SetupTools.SetNumber(vision, "feelsWithinMeters", level.guardsFeelWithinMeters);
            SetupTools.SetField(vision, "hidingPlaces", hiding);
        }
    }
}
