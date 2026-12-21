using UnityEngine;

/// <summary>
/// Builds the piles of crates and the low tables of the big rooms, in a level that has no scenery plan. Sizes are in meters.
/// </summary>
public static class ShaftPropBuilder
{
    // ---- crates and tables of the big rooms
    private static readonly Vector3 BigCrateSize = new Vector3(1.3f, 0.95f, 1.3f);
    private static readonly Vector3 SmallCrateSize = new Vector3(1f, 0.8f, 1.05f);
    private const float SmallCrateTurn = 14f;
    private static readonly Vector3 TableTop = new Vector3(1.5f, 0.06f, 0.9f);
    private const float TableHeight = 0.72f;
    private const float TableLeg = 0.07f;

    /// <summary>A pile of crates in the middle of a tile, taller than the hero: it hides whoever stands behind it.</summary>
    public static void CratePile(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform pile = SetupTools.Child(parent, "Crate Pile").transform;
        pile.position = layout.TileCenter(tile);
        LevelPropBuilder.Solid(PropBuilder.Shape(pile, "Big Crate", PrimitiveType.Cube, Vector3.up * (BigCrateSize.y * Proportions.Half), BigCrateSize, PropBuilder.Wood));
        GameObject small = PropBuilder.Shape(pile, "Small Crate", PrimitiveType.Cube, Vector3.up * (BigCrateSize.y + SmallCrateSize.y * Proportions.Half), SmallCrateSize, PropBuilder.Wood);
        small.transform.localRotation = Quaternion.Euler(0f, SmallCrateTurn, 0f);
        LevelPropBuilder.Solid(small);
    }

    /// <summary>A table. Nobody walks through it, and everybody sees over it, so its box is not on the walls' layer.</summary>
    public static void LowTable(Transform parent, LevelLayout layout, Vector2Int tile)
    {
        Transform table = SetupTools.Child(parent, "Table").transform;
        table.position = layout.TileCenter(tile);
        PropBuilder.Shape(table, "Top", PrimitiveType.Cube, Vector3.up * TableHeight, TableTop, PropBuilder.Wood);
        foreach (float x in new[] { -1f, 1f })
        {
            foreach (float z in new[] { -1f, 1f })
            {
                var place = new Vector3(x * (TableTop.x * Proportions.Half - TableLeg), TableHeight * Proportions.Half, z * (TableTop.z * Proportions.Half - TableLeg));
                PropBuilder.Shape(table, "Leg", PrimitiveType.Cube, place, new Vector3(TableLeg, TableHeight, TableLeg), PropBuilder.Wood);
            }
        }
        BoxCollider box = table.gameObject.AddComponent<BoxCollider>();
        box.size = new Vector3(TableTop.x, TableHeight, TableTop.z);
        box.center = Vector3.up * (TableHeight * Proportions.Half);
    }
}
