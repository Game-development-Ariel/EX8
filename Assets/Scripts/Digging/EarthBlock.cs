using UnityEngine;

/// <summary>
/// One meter of earth that is not dug yet. Its face is made of rough pieces. With every stroke the face goes back
/// a little, each piece by its own amount, so the earth never looks like a flat wall. The block also blocks the way,
/// and the part that blocks gets shorter with the face. This object is turned so its forward (+Z) points at the digger.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class EarthBlock : MonoBehaviour
{
    // A piece of the face is never thinner than this, in meters, so it does not flicker with the wall behind it.
    private const float ThinnestPiece = 0.02f;

    // From the middle of a thing to its edge. The block's own place is the middle of its tile.
    private const float Half = 0.5f;

    // The hollow grows and shrinks over the whole meter like half a wave: nothing at the start, deepest in the middle.
    private const float WavesInAMeter = 0.5f;

    [Tooltip("The pieces of the face. Each is a box that reaches from the far end of the tile to the face")]
    [SerializeField] private Transform[] pieces = new Transform[0];

    [Tooltip("Lumps of earth that sit on the face, so it does not look cut with a knife. Each moves back with the piece behind it")]
    [SerializeField] private Transform[] lumps = new Transform[0];

    [Tooltip("The box that stops the hero and the guards' eyes")]
    [SerializeField] private BoxCollider wall;

    [Tooltip("How deep the whole block is, in meters: one tile")]
    [SerializeField] private float depth = 1.5f;

    [Tooltip("How uneven the face is: a piece can stick out this much more than the others, in meters")]
    [SerializeField] private float roughness = 0.16f;

    [Tooltip("The height at which the spoon hits the face, in meters above the floor")]
    [SerializeField] private float hitHeight = 1.26f;

    [Tooltip("How much deeper the earth is dug where the spoon hits than at the edges, in meters: the face is a hollow")]
    [SerializeField] private float hollowDepth = 0.22f;

    [Tooltip("How far from where the spoon hits the hollow reaches, in meters")]
    [SerializeField] private float hollowRadius = 0.75f;

    [Tooltip("The part of the pieces that crumble a little differently with every stroke, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float partThatCrumbles = 0.35f;

    [Tooltip("A stone inside this meter. Empty for a meter with no stone")]
    [SerializeField] private DigStone stone;

    [Tooltip("The part of the meter that is dug when the spoon meets the stone, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float stoneAtPart = 0.5f;

    [Tooltip("True for the last block: the root of the tree")]
    [SerializeField] private bool isRoot;

    private Interactable dig;
    private float dugPart;

    // How far every piece sticks out of the face. It stays the same from stroke to stroke, so the face does not flicker.
    private float[] sticksOut;

    // Where the end of every piece is now, along the block's forward, and the piece every lump sits on.
    private float[] endOfPiece;
    private int[] pieceOfLump;

    /// <summary>The thing the hero holds the action key on to dig this meter.</summary>
    public Interactable Dig => dig;

    public DigStone Stone => stone;

    public bool IsRoot => isRoot;

    /// <summary>True while a stone stops the digging: the spoon reached it, and it is not loose yet.</summary>
    public bool StoneIsInTheWay => stone != null && !stone.IsLoose && dig.Progress >= stoneAtPart;

    /// <summary>The place on the face where the spoon hits, in the world.</summary>
    public Vector3 FacePoint => transform.TransformPoint(new Vector3(0f, hitHeight, FaceDistance));

    // How far the face is from the middle of the tile, toward the digger.
    private float FaceDistance => depth * Half - dugPart * depth;

    private void Awake()
    {
        dig = GetComponent<Interactable>();
        sticksOut = new float[pieces.Length];
        endOfPiece = new float[pieces.Length];
        for (int i = 0; i < pieces.Length; i++)
        {
            sticksOut[i] = Random.value * roughness;
        }
        pieceOfLump = new int[lumps.Length];
        for (int i = 0; i < lumps.Length; i++)
        {
            pieceOfLump[i] = ClosestPiece(lumps[i].localPosition);
        }
        ShowDug(0f);
    }

    /// <summary>The earth fell back: the meter is whole again.</summary>
    public void Restore()
    {
        gameObject.SetActive(true);
        dig.Forget();
        ShowDug(0f);
    }

    /// <summary>The piece of the face that a place on the face belongs to: the one whose middle is the closest, looking from the front.</summary>
    private int ClosestPiece(Vector3 place)
    {
        int closest = 0;
        float smallest = float.MaxValue;
        for (int i = 0; i < pieces.Length; i++)
        {
            Vector2 away = (Vector2)pieces[i].localPosition - (Vector2)place;
            if (away.sqrMagnitude < smallest)
            {
                smallest = away.sqrMagnitude;
                closest = i;
            }
        }
        return closest;
    }

    /// <summary>
    /// Moves the face back so this part of the meter is gone, from 0 to 1. Some pieces crumble to a new uneven end,
    /// and around the place the spoon hits the earth is dug deeper than at the edges.
    /// </summary>
    public void ShowDug(float part)
    {
        dugPart = Mathf.Clamp01(part);
        float left = depth * (1f - dugPart);
        // The hollow is there only while the meter is being dug: a whole meter and a finished one have none.
        float hollow = hollowDepth * Waves.Sine(dugPart * WavesInAMeter);
        for (int i = 0; i < pieces.Length; i++)
        {
            Transform piece = pieces[i];
            if (dugPart > 0f && Random.value < partThatCrumbles)
            {
                sticksOut[i] = Random.value * roughness;
            }
            Vector3 place = piece.localPosition;
            float fromHit = new Vector2(place.x, place.y - hitHeight).magnitude;
            float dugDeeper = hollow * (1f - Mathf.Clamp01(fromHit / hollowRadius));
            float length = Mathf.Max(ThinnestPiece, left + sticksOut[i] - dugDeeper);
            Vector3 scale = piece.localScale;
            scale.z = length;
            piece.localScale = scale;
            // The far end of the piece stays at the far end of the tile.
            place.z = -depth * Half + length * Half;
            piece.localPosition = place;
            endOfPiece[i] = -depth * Half + length;
        }
        for (int i = 0; i < lumps.Length; i++)
        {
            // A lump sits half in the earth, at the end of its piece.
            Vector3 place = lumps[i].localPosition;
            place.z = endOfPiece[pieceOfLump[i]];
            lumps[i].localPosition = place;
        }
        wall.size = new Vector3(wall.size.x, wall.size.y, Mathf.Max(ThinnestPiece, left));
        wall.center = new Vector3(wall.center.x, wall.center.y, -depth * Half + wall.size.z * Half);
    }
}
