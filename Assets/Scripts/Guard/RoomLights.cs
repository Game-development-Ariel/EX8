using UnityEngine;

/// <summary>
/// Which lamps of the level reach each tile, as groups of light (rendering layers). SceneryBuilder finds it when the scene is built.
/// Whoever walks between the rooms asks it, so he is lit by the lamps of the room he is in, and not through a wall.
/// </summary>
public class RoomLights : MonoBehaviour
{
    [SerializeField] private LevelLayout layout;

    [Tooltip("The groups of every tile, row after row. 0 for a wall")]
    [SerializeField] private uint[] groups = new uint[0];

    /// <summary>The groups of light at a place. 0 inside a wall.</summary>
    public uint At(Vector3 place)
    {
        Vector2Int tile = layout.TileAt(place);
        return layout.IsWall(tile) ? 0 : groups[tile.y * layout.ColumnCount + tile.x];
    }
}
