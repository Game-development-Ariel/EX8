using UnityEngine;

/// <summary>
/// One sound for everything he takes, finds or finishes: a warm one when it gives him hope, and a touch when it doesn't.
/// Taking a thing can also finish a task. That is one action, so it has one sound.
/// </summary>
public class FindingSounds : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private GameEvent itemTaken;
    [SerializeField] private GameEvent taskDone;
    [SerializeField] private GameEvent memoryFound;
    [SerializeField] private Voices voices;

    [SerializeField] private SoundSet touch = new SoundSet();
    [SerializeField] private SoundSet warm = new SoundSet();

    [Tooltip("Seconds after a touch in which another one belongs to the same action")]
    [SerializeField] private float secondsOfOneAction = 0.2f;

    private bool[] wasHeard;
    private float lastTouch = float.NegativeInfinity;

    private void Awake()
    {
        wasHeard = new bool[tasks.Tasks.Length];
    }

    private void OnEnable()
    {
        itemTaken.Subscribe(PlayTouch);
        taskDone.Subscribe(PlayFinishedTasks);
        memoryFound.Subscribe(PlayWarm);
    }

    private void OnDisable()
    {
        itemTaken.Unsubscribe(PlayTouch);
        taskDone.Unsubscribe(PlayFinishedTasks);
        memoryFound.Unsubscribe(PlayWarm);
    }

    private void PlayFinishedTasks()
    {
        for (int i = 0; i < wasHeard.Length; i++)
        {
            LevelTask task = tasks.Tasks[i];
            if (wasHeard[i] || !task.IsDone)
            {
                continue;
            }
            wasHeard[i] = true;
            if (task.HopeWhenDone > 0)
            {
                PlayWarm();
            }
            else
            {
                PlayTouch();
            }
        }
    }

    private void PlayTouch()
    {
        if (Time.time < lastTouch + secondsOfOneAction)
        {
            return;
        }
        lastTouch = Time.time;
        touch.Play(voices.Next());
    }

    private void PlayWarm()
    {
        warm.Play(voices.Next());
    }
}
