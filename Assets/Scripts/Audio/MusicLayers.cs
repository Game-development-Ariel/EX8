using UnityEngine;

/// <summary>
/// The music of a level: layers with one tempo and one key that start together and never stop. How loud each one is follows
/// what happens (HeroEars) by the rules of MusicMix, so the music always fits and never starts again from its beginning.
/// </summary>
public class MusicLayers : MonoBehaviour
{
    [SerializeField] private HeroEars ears;

    [Header("The layers")]
    [SerializeField] private MusicLayer tunnel = new MusicLayer();
    [SerializeField] private MusicLayer hunted = new MusicLayer();
    [SerializeField] private MusicLayer chase = new MusicLayer();
    [SerializeField] private MusicLayer prayer = new MusicLayer();
    [SerializeField] private MusicLayer breathing = new MusicLayer();

    [Tooltip("Seconds from the moment everything is loaded until all the layers start together")]
    [SerializeField] private float secondsBeforeStart = 0.1f;

    [Tooltip("About how many seconds the music needs to go behind the wall, and to come back")]
    [SerializeField] private float muffleFadeSeconds = 0.375f;

    [Tooltip("About how many seconds the music needs to disappear under the blows")]
    [SerializeField] private float cutSeconds = 0.075f;

    private MusicLayer[] all;
    private bool isPlaying;
    private float readingPart;
    private float versePart;

    private void Awake()
    {
        all = new[] { tunnel, hunted, chase, prayer, breathing };
        foreach (MusicLayer layer in all)
        {
            layer.Load();
        }
    }

    private void Update()
    {
        if (!isPlaying)
        {
            StartWhenLoaded();
            return;
        }
        if (AudioListener.pause)
        {
            return;
        }
        float seconds = Time.unscaledDeltaTime;
        HeardMoment now = ears.Now;
        // The journal puts the whole tunnel behind a wall. The music of a prayer goes there only while a verse is in the air.
        readingPart = MusicMix.Follow(readingPart, now.IsReading ? 1f : 0f, muffleFadeSeconds, seconds);
        versePart = MusicMix.Follow(versePart, now.HasVerse ? 1f : 0f, muffleFadeSeconds, seconds);

        Follow(tunnel, MusicMix.Tunnel(now, ears.Fear, ears.Chase), readingPart, seconds);
        Follow(hunted, MusicMix.Hunted(now, ears.Fear, ears.Chase), readingPart, seconds);
        Follow(chase, MusicMix.Chase(now, ears.Chase), readingPart, seconds);
        Follow(prayer, MusicMix.Prayer(now), versePart, seconds);
        Follow(breathing, MusicMix.Breathing(now, ears.Fear, ears.Chase), 0f, seconds);
    }

    private void StartWhenLoaded()
    {
        foreach (MusicLayer layer in all)
        {
            if (!layer.IsLoaded)
            {
                return;
            }
        }
        isPlaying = true;
        double start = AudioSettings.dspTime + secondsBeforeStart;
        foreach (MusicLayer layer in all)
        {
            layer.StartAt(start);
        }
    }

    private void Follow(MusicLayer layer, float wanted, float muffledPart, float seconds)
    {
        if (ears.Now.IsBeaten)
        {
            layer.Follow(wanted, muffledPart, cutSeconds, seconds);
        }
        else
        {
            layer.Follow(wanted, muffledPart, seconds);
        }
    }
}
