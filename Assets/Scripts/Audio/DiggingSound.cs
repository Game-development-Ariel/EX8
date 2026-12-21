using UnityEngine;

/// <summary>
/// The sounds of the digging, one for everything that happens: a stroke on the earth or on the root (StrokeSounds, with the falling earth
/// and his breath), the tick of a stone, the knocks that work it loose, and the thud when it falls or when a meter gives way.
/// </summary>
public class DiggingSound : MonoBehaviour
{
    [SerializeField] private DigSite digSite;
    [SerializeField] private DigStrokes digStrokes;
    [SerializeField] private StrokeSounds strokes;
    [SerializeField] private Voices voices;

    [Header("The sounds")]
    [SerializeField] private SoundSet stoneTick = new SoundSet();
    [SerializeField] private SoundSet thud = new SoundSet();
    [SerializeField] private SoundSet rootCrack = new SoundSet();

    private void OnEnable()
    {
        digStrokes.StrokeLanded += OnStroke;
        digSite.StoneFound += OnStoneFound;
        digSite.StoneKnocked += strokes.OnStone;
        digSite.StoneCameLoose += OnStoneCameLoose;
        digSite.MeterFinished += OnMeterFinished;
    }

    private void OnDisable()
    {
        digStrokes.StrokeLanded -= OnStroke;
        digSite.StoneFound -= OnStoneFound;
        digSite.StoneKnocked -= strokes.OnStone;
        digSite.StoneCameLoose -= OnStoneCameLoose;
        digSite.MeterFinished -= OnMeterFinished;
    }

    private void OnStroke()
    {
        EarthBlock block = digSite.CurrentBlock;
        if (block != null && block.IsRoot)
        {
            strokes.OnRoot();
        }
        else
        {
            strokes.OnEarth();
        }
    }

    private void OnStoneFound()
    {
        stoneTick.Play(voices.Next());
    }

    private void OnStoneCameLoose()
    {
        thud.Play(voices.Next());
    }

    private void OnMeterFinished(bool wasRoot)
    {
        (wasRoot ? rootCrack : thud).Play(voices.Next());
    }
}
