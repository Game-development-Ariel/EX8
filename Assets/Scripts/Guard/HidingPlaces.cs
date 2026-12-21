using UnityEngine;

/// <summary>
/// The hiding places of a level. A guard who walks by feels someone who stands close to him, but not someone inside one of these.
/// The light of a flashlight or a camera still finds him there.
/// </summary>
public class HidingPlaces : MonoBehaviour
{
    [Tooltip("The middle of every hiding place, on the floor")]
    [SerializeField] private Vector3[] places = new Vector3[0];

    [Tooltip("How far from the middle, in meters, still counts as inside")]
    [SerializeField] private float radius = 0.9f;

    /// <summary>True when this position is inside a hiding place. The height doesn't matter.</summary>
    public bool Hides(Vector3 position)
    {
        foreach (Vector3 place in places)
        {
            Vector3 away = position - place;
            away.y = 0f;
            if (away.magnitude <= radius)
            {
                return true;
            }
        }
        return false;
    }
}
