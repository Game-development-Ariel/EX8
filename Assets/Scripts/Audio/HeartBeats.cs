using UnityEngine;

/// <summary>
/// The hero's heart in a level. Every beat is one sound, so its speed follows him from beat to beat (HeartRules).
/// In a chase the drums of the music are his heart.
/// </summary>
public class HeartBeats : MonoBehaviour
{
    [SerializeField] private HeroEars ears;
    [SerializeField] private SoundSet beat = new SoundSet();
    [SerializeField] private Voices voices;

    private float secondsToNextBeat;

    private void Update()
    {
        if (AudioListener.pause)
        {
            return;
        }
        if (!HeartRules.IsHeard(ears.Now, ears.Fear, ears.Chase))
        {
            secondsToNextBeat = 0f;
            return;
        }
        secondsToNextBeat -= Time.unscaledDeltaTime;
        if (secondsToNextBeat <= 0f)
        {
            secondsToNextBeat = HeartRules.SecondsToNextBeat(ears.Fear);
            beat.Play(voices.Next(), 0f, HeartRules.Volume(ears.Fear), HeartRules.Pitch(ears.Fear));
        }
    }
}
