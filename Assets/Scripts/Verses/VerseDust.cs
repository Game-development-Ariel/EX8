using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The dust of light a verse is made of: grains that come out of the floor and the dark, fly to the letters and become them.
/// It lives in the same space as the letters: the whole verse is one unit high, with its middle at this object.
/// </summary>
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VerseDust : MonoBehaviour
{
    private const int Grains = 700;
    // The four corners of a grain, in their order around it, and the two triangles between them.
    private static readonly Vector2[] CornerPlaces = { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
    private static readonly int[] TriangleCorners = { 0, 1, 2, 0, 2, 3 };
    private const int Corners = 4;
    private const float Half = 0.5f;
    private const float FullTurn = Mathf.PI * 2f;

    // Where a grain starts: around the verse and under it, in heights of the verse.
    private static readonly Vector2 StartsFrom = new Vector2(0.3f, 0.9f);
    private static readonly Vector2 StartHeight = new Vector2(-1.7f, -0.5f);
    private static readonly Vector2 StartDepth = new Vector2(-0.5f, 0.9f);

    // Its way takes this part of the whole writing, and ends when its letter is written.
    private const float WayPart = 0.38f;
    // It shines at the beginning of its way, and goes out in the last part of it, when it becomes the letter.
    private const float LightsUpUntil = 0.25f;
    private const float GoesOutFrom = 0.88f;
    // It doesn't fly in a straight line: how much it bends, and how much it floats while it is far.
    private const float Bend = 0.18f;
    private const float Float = 0.05f;
    private const float FloatSpeed = 1.3f;
    private const float TwinkleSpeed = 5f;
    private const float LeastTwinkle = 0.45f;
    private static readonly Vector2 GrainSize = new Vector2(0.008f, 0.022f);
    private static readonly Color GrainColor = new Color(1.6f, 1.1f, 0.55f);

    private struct Grain
    {
        public Vector3 From;
        public Vector3 To;
        public float Turn;
        public float Size;
        public float Phase;
    }

    private readonly Grain[] grains = new Grain[Grains];
    private readonly Vector3[] corners = new Vector3[Grains * Corners];
    private readonly Color[] colors = new Color[Grains * Corners];
    private Mesh mesh;

    private void OnDestroy()
    {
        Destroy(mesh);
    }

    public void Build(VerseLetters letters, Material material)
    {
        var pictures = new Vector2[Grains * Corners];
        var triangles = new List<int>();
        for (int i = 0; i < Grains; i++)
        {
            Vector2 to = letters.AnyPlace(out float turn);
            float angle = Random.Range(0f, FullTurn);
            float far = Random.Range(StartsFrom.x, StartsFrom.y) * letters.Aspect;
            grains[i] = new Grain
            {
                From = new Vector3(Mathf.Cos(angle) * far, Random.Range(StartHeight.x, StartHeight.y), Random.Range(StartDepth.x, StartDepth.y)),
                To = to,
                Turn = turn,
                Size = Random.Range(GrainSize.x, GrainSize.y),
                Phase = Random.Range(0f, FullTurn),
            };
            int first = i * Corners;
            CornerPlaces.CopyTo(pictures, first);
            foreach (int corner in TriangleCorners)
            {
                triangles.Add(first + corner);
            }
        }
        mesh = new Mesh { name = "Dust of Light" };
        mesh.MarkDynamic();
        mesh.vertices = corners;
        mesh.uv = pictures;
        mesh.SetTriangles(triangles, 0);
        // The grains fly far from the middle, so the camera must not decide that the dust is out of the picture.
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (letters.Aspect * Corners));
        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    /// <summary>The dust when this part of the verse is written, from 0 to 1. seconds is the time since the verse began.</summary>
    public void Fly(float part, float seconds, float fade)
    {
        for (int i = 0; i < Grains; i++)
        {
            Grain grain = grains[i];
            float way = Mathf.Clamp01((part - grain.Turn * (1f - WayPart)) / WayPart);
            float done = Mathf.SmoothStep(0f, 1f, way);
            Vector3 place = Vector3.Lerp(grain.From, grain.To, done);
            place += Vector3.up * (Mathf.Sin(done * Mathf.PI) * Bend);
            float drift = seconds * FloatSpeed + grain.Phase;
            place += new Vector3(Mathf.Sin(drift), Mathf.Cos(drift), 0f) * (Float * (1f - done));

            float light = Mathf.SmoothStep(0f, 1f, way / LightsUpUntil) * (1f - Mathf.SmoothStep(0f, 1f, (way - GoesOutFrom) / (1f - GoesOutFrom)));
            float twinkle = Mathf.Lerp(LeastTwinkle, 1f, Half + Half * Mathf.Sin(seconds * TwinkleSpeed + grain.Phase));
            Color color = GrainColor;
            color.a = light * twinkle * fade;

            int first = i * Corners;
            for (int corner = 0; corner < Corners; corner++)
            {
                // From the middle of the grain to its corner. Size is half of its width.
                Vector2 away = (CornerPlaces[corner] - Vector2.one * Half) / Half * grain.Size;
                corners[first + corner] = place + (Vector3)away;
                colors[first + corner] = color;
            }
        }
        mesh.vertices = corners;
        mesh.colors = colors;
    }
}
