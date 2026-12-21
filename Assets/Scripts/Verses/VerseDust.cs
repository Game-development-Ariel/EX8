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
    private const int Grains = 4200;
    // The four corners of a grain, in their order around it, and the two triangles between them.
    private static readonly Vector2[] CornerPlaces = { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
    private static readonly int[] TriangleCorners = { 0, 1, 2, 0, 2, 3 };
    private const int Corners = 4;
    private const float Half = 0.5f;
    private const float FullTurn = Mathf.PI * 2f;

    // Where a grain starts: around the verse and under it, in heights of the verse.
    private static readonly Vector2 StartsFrom = new Vector2(0.3f, 0.9f);
    private static readonly Vector2 StartHeight = new Vector2(-1.7f, -0.5f);
    private const float StartsHigherInFront = 0.5f;
    private static readonly Vector2 StartDepth = new Vector2(-0.5f, 0.9f);

    // Its way takes this part of the whole writing, and ends when its letter is written.
    private const float WayPart = 0.42f;
    private const float PastTheEnd = 1.232f;
    // It shines at the beginning of its way, and goes out in the last part of it, when it becomes the letter.
    private const float LightsUpUntil = 0.25f;
    private const float GoesOutFrom = 0.9f;
    private const float LeftInTheLetter = 0.07f;
    // It doesn't fly in a straight line: how much it bends, and how much it floats while it is far.
    private const float Bend = 0.16f;
    private const float BendAside = 0.22f;
    private const float Float = 0.09f;
    private static readonly Vector3 FloatSpeed = new Vector3(1.3f, 1.1f, 0.9f);
    private const float TwinkleSpeed = 5f;
    private const float LeastTwinkle = 0.4f;
    // From the middle of a grain to its edge. While it is far from its letter it is larger.
    private static readonly Vector2 GrainSize = new Vector2(0.0089f, 0.0208f);
    private const float LargerWhenLoose = 1.6f;
    private static readonly Color GrainColor = new Color(0.7f, 0.27f, 0.04f);
    // From how bright a grain looks on the screen to how much light it gives.
    private const float Gamma = 2.2f;

    private struct Grain
    {
        public Vector3 From;
        public Vector3 To;
        public float Turn;
        public float Size;
        public float Phase;
        public float Aside;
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
                From = new Vector3(Mathf.Cos(angle) * far, Random.Range(StartHeight.x, StartHeight.y) + Mathf.Abs(Mathf.Sin(angle)) * StartsHigherInFront, Random.Range(StartDepth.x, StartDepth.y)),
                To = to,
                Turn = turn,
                Size = Random.Range(GrainSize.x, GrainSize.y),
                Phase = Random.Range(0f, FullTurn),
                Aside = Random.Range(-Half, Half) * BendAside,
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
            float way = Mathf.Clamp01((part * PastTheEnd - grain.Turn + WayPart) / WayPart);
            float done = Mathf.SmoothStep(0f, 1f, way);
            Vector3 place = Vector3.Lerp(grain.From, grain.To, done);
            place += new Vector3(grain.Aside, Bend, 0f) * Mathf.Sin(done * Mathf.PI);
            float loose = 1f - done;
            Vector3 drift = seconds * FloatSpeed + Vector3.one * grain.Phase;
            place += new Vector3(Mathf.Sin(drift.x), Mathf.Cos(drift.y), Mathf.Sin(drift.z)) * (Float * loose);

            float light = Mathf.SmoothStep(0f, 1f, way / LightsUpUntil) * Mathf.Lerp(1f, LeftInTheLetter, Mathf.SmoothStep(0f, 1f, (done - GoesOutFrom) / (1f - GoesOutFrom)));
            float twinkle = Mathf.Lerp(LeastTwinkle, 1f, Half + Half * Mathf.Sin(seconds * TwinkleSpeed + grain.Phase));
            Color color = GrainColor;
            color.a = Mathf.Pow(light * twinkle * fade, Gamma);

            int first = i * Corners;
            for (int corner = 0; corner < Corners; corner++)
            {
                // From the middle of the grain to its corner. Size is half of its width.
                Vector2 away = (CornerPlaces[corner] - Vector2.one * Half) / Half * (grain.Size * (1f + loose * LargerWhenLoose));
                corners[first + corner] = place + (Vector3)away;
                colors[first + corner] = color;
            }
        }
        mesh.vertices = corners;
        mesh.colors = colors;
    }
}
