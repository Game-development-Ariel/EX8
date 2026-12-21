using UnityEngine;

/// <summary>
/// The walls of the tunnel as they look, for things that lie on them. The boxes that stop the hero are flat,
/// but the walls of a corridor bend into its arch. This shape is off all the time, so the hero and the guards never meet it,
/// and it is on only for the moment it is asked.
/// </summary>
[RequireComponent(typeof(MeshCollider))]
public class RockFace : MonoBehaviour
{
    // A point is looked for from this far in front of the wall, in meters, and this far behind that place.
    private const float StepBack = 0.45f;
    private const float FarthestRock = 1f;

    /// <summary>How far the rock is from a place in this direction, in meters. Infinity when there is none within the distance.</summary>
    public float Distance(Vector3 from, Vector3 direction, float farthest)
    {
        MeshCollider rock = GetComponent<MeshCollider>();
        rock.enabled = true;
        bool isHit = rock.Raycast(new Ray(from, direction), out RaycastHit hit, farthest);
        rock.enabled = false;
        return isHit ? hit.distance : float.PositiveInfinity;
    }

    /// <summary>Moves a point that is near a wall onto the rock itself, and keeps this small gap in front of it.</summary>
    public Vector3 Press(Vector3 point, Vector3 intoWall, float gap)
    {
        float distance = Distance(point - intoWall * StepBack, intoWall, FarthestRock);
        float move = float.IsInfinity(distance) ? 0f : distance - StepBack;
        return point + intoWall * (move - gap);
    }
}
