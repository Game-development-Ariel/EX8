using UnityEngine;

/// <summary>
/// Lights someone who walks with the lamps of the room he is in. Without it he would be dark, because the lamps are not live lights.
/// All of him gets the light that is in the middle of his body, as in the map simulation.
/// </summary>
public class LitByRoom : MonoBehaviour
{
    [SerializeField] private RoomLights rooms;

    [Tooltip("How high the middle of his body is, in meters")]
    [SerializeField] private float middle = 1.2f;

    private static readonly int RoomLightProperty = Shader.PropertyToID("_RoomLight");
    private static readonly int WeakLightProperty = Shader.PropertyToID("_WeakRoomLight");

    private MaterialPropertyBlock look;
    private Renderer[] parts;
    private Vector3 litAt = Vector3.positiveInfinity;

    private void Awake()
    {
        look = new MaterialPropertyBlock();
        parts = GetComponentsInChildren<Renderer>(true);
    }

    private void LateUpdate()
    {
        Vector3 place = transform.position + Vector3.up * middle;
        if (place == litAt)
        {
            return;
        }
        litAt = place;
        rooms.At(place, out Vector3 steady, out Vector3 weak);
        look.SetVector(RoomLightProperty, steady);
        look.SetVector(WeakLightProperty, weak);
        foreach (Renderer part in parts)
        {
            part.SetPropertyBlock(look);
        }
    }
}
