using UnityEngine;

/// <summary>The sound of the work on the wall of the cell: a stroke on the stones again and again while he moves them, and the stones that fall when the way opens.</summary>
public class WallWorkSound : MonoBehaviour
{
    [SerializeField] private HiddenWay way;
    [SerializeField] private StrokeSounds strokes;
    [SerializeField] private SoundSet opened = new SoundSet();
    [SerializeField] private Voices voices;

    [Tooltip("Seconds of one stroke")]
    [SerializeField] private float secondsPerStroke = 0.86f;

    [Tooltip("The part of a stroke's time that passes before it hits, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float hitPart = 0.5f;

    private float lastTime;

    private void OnEnable()
    {
        way.Opened += PlayOpened;
    }

    private void OnDisable()
    {
        way.Opened -= PlayOpened;
    }

    private void Update()
    {
        if (way.IsBeingWorked && StrokeRhythm.Hits(lastTime, Time.time, secondsPerStroke, hitPart))
        {
            strokes.OnStone();
        }
        lastTime = Time.time;
    }

    private void PlayOpened()
    {
        opened.Play(voices.Next());
    }
}
