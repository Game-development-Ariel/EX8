using UnityEngine;

/// <summary>
/// Starts a level that has no opening film. As soon as the scene runs it raises OpeningFinished, the event the film raises
/// in the tutorial, so the same parts wake up: the eyes start to open and the guards start walking.
/// When the eyes are open it raises HeroAwake, and the player controls the hero (there are no frozen days in a level).
/// </summary>
public class LevelStart : MonoBehaviour
{
    [SerializeField] private GameEvent openingFinished;
    [SerializeField] private GameEvent eyesOpen;
    [SerializeField] private GameEvent heroAwake;

    private void OnEnable()
    {
        eyesOpen.Subscribe(WakeUp);
    }

    private void OnDisable()
    {
        eyesOpen.Unsubscribe(WakeUp);
    }

    // Start runs after every OnEnable in the scene, so everyone is already listening.
    private void Start()
    {
        // "Restart" in the pause window asks to skip the menu and the film, and only the tutorial's scene reads it.
        // A level has neither, so the note is cleared here, before it could make a later visit to the menu skip it.
        RestartNote.Clear();
        openingFinished.Raise();
    }

    private void WakeUp()
    {
        heroAwake.Raise();
    }
}
