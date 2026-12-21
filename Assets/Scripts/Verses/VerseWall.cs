using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The verses that went into the stone. It finds a free place for a verse on a wall near the hero, writes it there, and keeps it.
/// Next to a verse in the stone the hope doesn't fall: he made this place a little safer for himself.
/// </summary>
public class VerseWall : MonoBehaviour
{
    [SerializeField] private RockFace rock;
    [SerializeField] private Transform hero;
    [SerializeField] private Font font;
    [SerializeField] private Material material;

    [Tooltip("The light of the closest verse in the stone")]
    [SerializeField] private Light glow;

    [Tooltip("The pictures that are already on the walls. A verse never covers them")]
    [SerializeField] private Vector3[] pictures = new Vector3[0];

    [Tooltip("This close to a verse in the stone, in meters, the hope doesn't fall")]
    [SerializeField] private float holdsWithin = 1.8f;

    // A wall farther than this, in meters, is not near.
    private const float FarWall = 4.5f;
    private const float EyeHeight = 1.45f;

    // The largest a verse in the stone can be, in meters.
    private const float Widest = 1.25f;
    private const float Tallest = 0.56f;

    // The places that are tried on a wall: in front of him, then lower, and then to the sides. In meters.
    private static readonly float[] Sideways = { 0f, -1.4f, 1.4f };
    private static readonly float[] Heights = { 1.62f, 1.02f };
    // A wall counts as flat when these places on it, to the sides of the middle, are as far as the middle is.
    private static readonly float[] FlatChecks = { -0.55f, 0f, 0.55f };
    private const float FlatEnough = 0.3f;

    // Two things closer than this, along the wall and in height, cover each other.
    private const float PictureWidth = 0.5f;
    private const float RowHeight = 0.5f;

    // He looks at a wall when it is this much in front of him: the cosine of about 45 degrees.
    private const float LooksAtIt = 0.7f;
    private const float RockGap = 0.012f;

    // ---- how a verse looks in the stone: a dark edge, a light edge, and a little light that stayed inside
    private const string ShineProperty = "_Shine";
    private static readonly VerseLetters.Layer[] Cut =
    {
        new VerseLetters.Layer(new Vector2(-0.01f, 0.012f), new Color(0.004f, 0.002f, 0.001f, 0.95f)),
        new VerseLetters.Layer(new Vector2(0.008f, -0.01f), new Color(1f, 0.76f, 0.46f, 0.4f)),
        new VerseLetters.Layer(Vector2.zero, new Color(0.87f, 0.38f, 0.06f, 1f)),
    };
    private const float Shine = 0.82f;
    private const float ShineMoves = 0.14f;
    private const float ShineSpeed = 1.3f;
    private const float ShineBetweenVerses = 2f;
    private const float ShineWhenNew = 1.1f;
    private const float SecondsToCool = 2.2f;
    // The light, and the place where the verse holds him, are this far in front of the wall, in meters.
    private const float LightInFront = 0.25f;
    private const float LightIntensity = 0.41f;
    private const float LightMoves = 0.09f;
    private const float LightSpeed = 1.4f;
    private const float LightSeenWithin = 7f;

    private readonly List<Carved> carved = new List<Carved>();

    /// <summary>A place on a wall for a verse. Into is the direction from the room into the rock.</summary>
    public class Place
    {
        public Vector3 Middle;
        public Vector3 Into;
        public float Height;

        // Letters are read from the side their object's -Z points to.
        public Quaternion Rotation => Quaternion.LookRotation(Into);
        public Vector3 InFront => Middle - Into * LightInFront;
    }

    private class Carved
    {
        public Place Place;
        public VerseLetters Letters;
        public float Since;
    }

    public int Count => carved.Count;

    /// <summary>True while he stands next to a verse in the stone.</summary>
    public bool HoldsHim
    {
        get
        {
            Carved closest = Closest(out float distance);
            return closest != null && distance <= holdsWithin;
        }
    }

    private void Awake()
    {
        glow.enabled = false;
    }

    private void Update()
    {
        for (int i = 0; i < carved.Count; i++)
        {
            float hot = 1f - Mathf.Clamp01((Time.unscaledTime - carved[i].Since) / SecondsToCool);
            float shine = Shine + ShineMoves * Mathf.Sin(Time.unscaledTime * ShineSpeed + i * ShineBetweenVerses);
            carved[i].Letters.SetShine(ShineProperty, shine + ShineWhenNew * hot);
        }
        Carved closest = Closest(out float distance);
        glow.enabled = closest != null && distance < LightSeenWithin;
        if (glow.enabled)
        {
            glow.transform.position = closest.Place.InFront;
            glow.intensity = LightIntensity + LightMoves * Mathf.Sin(Time.unscaledTime * LightSpeed);
        }
    }

    private Carved Closest(out float distance)
    {
        Carved closest = null;
        distance = float.PositiveInfinity;
        foreach (Carved verse in carved)
        {
            float away = AlongTheFloor(verse.Place.InFront - hero.position);
            if (away < distance)
            {
                distance = away;
                closest = verse;
            }
        }
        return closest;
    }

    // ---------------------------------------------------------------- finding a place

    /// <summary>How far he sees in this direction, in meters, until the rock or a thing. Never more than farthest.</summary>
    public float FreeWay(Vector3 from, Vector3 direction, float farthest)
    {
        float free = Mathf.Min(farthest, rock.Distance(from, direction, farthest));
        return Physics.Raycast(from, direction, out RaycastHit hit, free, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? hit.distance : free;
    }

    /// <summary>A free place for a verse of this shape on a wall near him: first on the wall he looks at. Null when no wall is near.</summary>
    public Place FindPlace(float aspect)
    {
        float width = Mathf.Min(Widest, Tallest * aspect);
        Vector3 eye = new Vector3(hero.position.x, EyeHeight, hero.position.z);
        List<Vector3> walls = WallsAround(eye);
        foreach (Vector3 into in walls)
        {
            foreach (float aside in Sideways)
            {
                foreach (float height in Heights)
                {
                    if (IsFree(eye, into, aside, height, out Vector3 middle))
                    {
                        return new Place { Middle = middle, Into = into, Height = width / aspect };
                    }
                }
            }
        }
        // No place is left. The oldest verse here makes room for the new one.
        Carved old = carved.Find(verse => AlongTheFloor(verse.Place.Middle - eye) < FarWall);
        if (walls.Count == 0 || old == null)
        {
            return null;
        }
        carved.Remove(old);
        Destroy(old.Letters.gameObject);
        return FindPlace(aspect);
    }

    /// <summary>The directions of the walls that are near, the one he looks at first and then the closest.</summary>
    private List<Vector3> WallsAround(Vector3 eye)
    {
        var walls = new List<Vector3>();
        var order = new Dictionary<Vector3, float>();
        foreach (Vector3 side in new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left })
        {
            float distance = rock.Distance(eye, side, FarWall);
            if (float.IsInfinity(distance) || IsSomethingInTheWay(eye, side, distance))
            {
                continue;
            }
            walls.Add(side);
            order[side] = Vector3.Dot(hero.forward, side) > LooksAtIt ? 0f : distance;
        }
        walls.Sort((one, other) => order[one].CompareTo(order[other]));
        return walls;
    }

    private bool IsFree(Vector3 eye, Vector3 into, float aside, float height, out Vector3 middle)
    {
        Vector3 side = Vector3.Cross(Vector3.up, into);
        Vector3 from = eye + side * aside;
        float distance = rock.Distance(eye, into, FarWall);
        middle = from + into * distance;
        middle.y = height;
        foreach (float check in FlatChecks)
        {
            float there = rock.Distance(from + side * check, into, FarWall);
            // In front of him the wall may bend: the letters bend with it.
            bool isFlat = Mathf.Approximately(aside, 0f) || Mathf.Abs(there - distance) <= FlatEnough;
            if (!isFlat || IsSomethingInTheWay(from + side * check, into, distance))
            {
                return false;
            }
        }
        foreach (Vector3 picture in pictures)
        {
            if (Covers(middle, picture, PictureWidth))
            {
                return false;
            }
        }
        foreach (Carved verse in carved)
        {
            if (Covers(middle, verse.Place.Middle, Widest))
            {
                return false;
            }
        }
        return true;
    }

    private static bool Covers(Vector3 one, Vector3 other, float width)
    {
        return AlongTheFloor(one - other) < width && Mathf.Abs(one.y - other.y) < RowHeight;
    }

    /// <summary>True when crates, a door or a closed blanket stand between him and the wall.</summary>
    private static bool IsSomethingInTheWay(Vector3 from, Vector3 direction, float distance)
    {
        return Physics.Raycast(from, direction, distance - FlatEnough, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private static float AlongTheFloor(Vector3 way)
    {
        way.y = 0f;
        return way.magnitude;
    }

    // ---------------------------------------------------------------- into the stone

    /// <summary>Writes the verse into the wall. It stays there until the day ends.</summary>
    public void Carve(Verse verse, Place place)
    {
        var stone = new GameObject("Verse in the Stone");
        stone.transform.SetParent(transform, false);
        stone.transform.SetPositionAndRotation(place.Middle, place.Rotation);
        stone.transform.localScale = Vector3.one * place.Height;
        VerseLetters letters = stone.AddComponent<VerseLetters>();
        letters.Build(verse, font, material, Cut);
        letters.Bend(corner => stone.transform.InverseTransformPoint(rock.Press(stone.transform.TransformPoint(corner), place.Into, RockGap)));
        carved.Add(new Carved { Place = place, Letters = letters, Since = Time.unscaledTime });
    }
}
