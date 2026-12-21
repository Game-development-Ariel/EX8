using UnityEngine;

/// <summary>
/// Lights someone who walks with the lamps of the room he is in. Without it a lamp would light him through the walls.
/// All of him gets the light that is in the middle of his body, as in the map simulation.
/// </summary>
public class LitByRoom : MonoBehaviour
{
    [SerializeField] private RoomLights rooms;

    [Tooltip("The height of the middle of his body, in meters")]
    [SerializeField] private float middle = 1.2f;

    private static readonly int LitAt = Shader.PropertyToID("_LitAt");

    private MaterialPropertyBlock light;
    private Renderer[] parts;
    private uint current;

    private void Awake()
    {
        light = new MaterialPropertyBlock();
        parts = GetComponentsInChildren<Renderer>(true);
    }

    private void LateUpdate()
    {
        Vector4 place = transform.position + Vector3.up * middle;
        place.w = 1f;
        light.SetVector(LitAt, place);
        foreach (Renderer part in parts)
        {
            part.SetPropertyBlock(light);
        }
        uint groups = rooms.At(transform.position);
        if (groups == current || groups == 0)
        {
            return;
        }
        current = groups;
        foreach (Renderer part in parts)
        {
            part.renderingLayerMask = groups;
        }
    }
}
