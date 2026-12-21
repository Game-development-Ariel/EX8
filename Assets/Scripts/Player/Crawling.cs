using UnityEngine;

/// <summary>
/// The hero crawls in the low shaft. He starts to bend down a little before its mouth, so his eyes never go through the wall
/// above it, and he stands up when he is out. On his hands and knees he is slower.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class Crawling : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;
    [SerializeField] private HeadBob head;

    [Tooltip("The middle of every tile of the shaft, on the floor")]
    [SerializeField] private Vector3[] lowTiles = new Vector3[0];

    [Tooltip("The side of a tile, in meters")]
    [SerializeField] private float tileSize = 1.5f;

    [Tooltip("The way into the shaft. While it is closed there is nowhere to bend to")]
    [SerializeField] private HiddenWay way;

    [Tooltip("He starts to bend this far from the shaft, in meters")]
    [SerializeField] private float bendDistance = 0.95f;

    [Tooltip("The height of his eyes while he crawls, in meters")]
    [SerializeField] private float crawlEyeHeight = 0.75f;

    [Tooltip("The height of his body while he crawls, in meters. Lower than the shaft")]
    [SerializeField] private float crawlBodyHeight = 1f;

    [Tooltip("The part of his walking speed that is left while he crawls")]
    [Range(0f, 1f)]
    [SerializeField] private float speedPart = 0.65f;

    [Tooltip("How fast his head goes down and up: the part of the way that is left which it goes every second")]
    [SerializeField] private float bendSpeed = 10f;

    // The middle of a tile is half its side from its edge, and the middle of his body is half his height above his feet.
    private const float Half = 0.5f;

    private CharacterController body;
    private float standingEyeHeight;
    private float standingBodyHeight;

    /// <summary>True while he is in the shaft itself, where no guard can see him.</summary>
    public bool IsInShaft { get; private set; }

    private void Awake()
    {
        body = GetComponent<CharacterController>();
        standingBodyHeight = body.height;
    }

    private void Start()
    {
        standingEyeHeight = head.RestHeight;
    }

    private void Update()
    {
        float distance = DistanceToShaft();
        IsInShaft = distance <= 0f;
        bool isLow = IsInShaft || (distance < bendDistance && (way.IsOpen || way.IsPastTheWay(transform.position)));
        head.RestHeight = Mathf.Lerp(head.RestHeight, isLow ? crawlEyeHeight : standingEyeHeight, bendSpeed * Time.deltaTime);
        // The body is measured from the feet, so its middle goes down with its height.
        body.height = isLow ? crawlBodyHeight : standingBodyHeight;
        body.center = Vector3.up * (body.height * Half);
        movement.SetCrawlSpeed(IsInShaft ? speedPart : 1f);
    }

    /// <summary>How far he is from the closest tile of the shaft, in meters along the floor. 0 inside it.</summary>
    private float DistanceToShaft()
    {
        float closest = float.MaxValue;
        float half = tileSize * Half;
        foreach (Vector3 tile in lowTiles)
        {
            float x = Mathf.Max(0f, Mathf.Abs(transform.position.x - tile.x) - half);
            float z = Mathf.Max(0f, Mathf.Abs(transform.position.z - tile.z) - half);
            closest = Mathf.Min(closest, new Vector2(x, z).magnitude);
        }
        return closest;
    }
}
