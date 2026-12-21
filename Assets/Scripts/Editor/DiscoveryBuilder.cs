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

    /// <summary>A note in every place the level has for one, each with its own memory from the level's list.</summary>
    public static void BuildMemories(LevelSettings level, Transform things, LevelGame built)
    {
        List<ThingPlace> spots = level.PlacesOf(LevelLayout.Memory);
        if (spots.Count != level.memories.Length)
        {
            Debug.LogError($"{level.name}: there are {spots.Count} places for memories ('m') and the list has {level.memories.Length} memories.");
        }
        for (int i = 0; i < spots.Count && i < level.memories.Length; i++)
        {
            GameObject note = SmallThingsBuilder.AtPlace(things, level.layout, spots[i], "Memory", SmallThingsBuilder.NoteOnCrate, out GameObject shape);
            Interactable read = SmallThingsBuilder.UsedFromItsPlace(SetupTools.MakeUsable(note, "read the note", ReadSeconds, true));
            SetupTools.SetNumber(read, "reach", StandPlaces.SideReach);
            SetupTools.SetNumber(read, "memory", (int)WorkMemory.LostWhenReleased);
            HopeMemory memory = note.AddComponent<HopeMemory>();
            SetupTools.SetField(memory, "hope", built.Hope);
            SetupTools.SetField(memory, "shape", shape);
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
