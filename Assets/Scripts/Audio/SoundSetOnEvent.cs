using UnityEngine;

/// <summary>Plays one of a few recordings when an event is raised, with its own volume. For example the chisel when a verse goes into the stone.</summary>
public class SoundSetOnEvent : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;
    [SerializeField] private SoundSet sounds = new SoundSet();
    [SerializeField] private Voices voices;

    private void OnEnable()
    {
        gameEvent.Subscribe(Play);
    }

    private void OnDisable()
    {
        gameEvent.Unsubscribe(Play);
    }

    private void Play()
    {
        sounds.Play(voices.Next());
    }
}
