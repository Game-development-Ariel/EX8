using UnityEngine;

/// <summary>
/// The sounds of one stroke of the hero's hands, on stone, earth or a root. One stroke is one sound. Once in a few strokes loose earth is heard
/// falling a moment later, and once in a few others his breath, never both. With little hope he breathes more often.
/// </summary>
public class StrokeSounds : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private Voices voices;

    [Header("The recordings")]
    [SerializeField] private SoundSet stone = new SoundSet();
    [SerializeField] private SoundSet earth = new SoundSet();
    [SerializeField] private SoundSet root = new SoundSet();
    [SerializeField] private SoundSet fall = new SoundSet();
    [SerializeField] private SoundSet breath = new SoundSet();

    [Header("After a stroke")]
    [Tooltip("Seconds after a stroke until the loose earth is heard falling")]
    [SerializeField] private float fallDelay = 0.16f;

    [Tooltip("Seconds after a stroke until he breathes out")]
    [SerializeField] private float breathDelay = 0.4f;

    [SerializeField] private int strokesPerFall = 3;

    [Tooltip("He breathes out once in this many strokes, when his hope is good and when it is low")]
    [SerializeField] private int strokesPerBreath = 6;
    [SerializeField] private int strokesPerBreathWhenTired = 4;

    private int strokes;

    public void OnStone()
    {
        Stroke(stone);
    }

    public void OnEarth()
    {
        Stroke(earth);
    }

    public void OnRoot()
    {
        Stroke(root);
    }

    private void Stroke(SoundSet sound)
    {
        sound.Play(voices.Next());
        strokes++;
        // A work time above 1 means the hope is low and his hands are slow: he is tired.
        bool isTired = HopeStates.WorkTime(HopeStates.Of(hope.Current)) > 1f;
        switch (StrokeRhythm.WhatFollows(strokes, isTired ? strokesPerBreathWhenTired : strokesPerBreath, strokesPerFall))
        {
            case StrokeRhythm.After.Breath:
                breath.Play(voices.Next(), breathDelay);
                break;
            case StrokeRhythm.After.Fall:
                fall.Play(voices.Next(), fallDelay);
                break;
        }
    }
}
