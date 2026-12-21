using UnityEngine;

/// <summary>
/// The lamps of the level, for whoever walks between the rooms: the light at a place, with no light that passes through a wall.
/// The walls and the things keep their own light, which was computed when the scene was built (RoomLightBaker).
/// </summary>
public class RoomLights : MonoBehaviour
{
    // The line from a lamp to a place is checked this often, in tiles.
    private const float LineStep = 0.1f;

    [SerializeField] private LevelLayout layout;
    [SerializeField] private RoomLight[] lamps = new RoomLight[0];

    /// <summary>The light at a place: from the lamps that are always the same, and from the weak ones.</summary>
    public void At(Vector3 place, out Vector3 steady, out Vector3 weak)
    {
        steady = Vector3.zero;
        weak = Vector3.zero;
        foreach (RoomLight lamp in lamps)
        {
            Vector3 light = lamp.At(place);
            if (light == Vector3.zero || !IsClear(layout, lamp.place, place))
            {
                continue;
            }
            if (lamp.isWeak)
            {
                weak += light;
            }
            else
            {
                steady += light;
            }
        }
    }

    /// <summary>True when no wall of the map is between the two places.</summary>
    public static bool IsClear(LevelLayout layout, Vector3 from, Vector3 to)
    {
        Vector2 start = OnTheMap(layout, from);
        Vector2 end = OnTheMap(layout, to);
        int steps = Mathf.CeilToInt(Vector2.Distance(start, end) / LineStep);
        for (int i = 1; i <= steps; i++)
        {
            if (layout.IsWall(Vector2Int.RoundToInt(Vector2.Lerp(start, end, (float)i / steps))))
            {
                return false;
            }
        }
        return true;
    }

    private static Vector2 OnTheMap(LevelLayout layout, Vector3 place)
    {
        return new Vector2(place.x, -place.z) / layout.tileSize;
    }
}
