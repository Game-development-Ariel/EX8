using UnityEngine;

/// <summary>
/// The rule of the last night: one guard leaves the guards' room about every two minutes and looks into the cell.
/// If the hero is not on his mattress when the guard reaches the cell door, he is caught, wherever he is.
/// A little before the guard leaves, CellCheckComing is raised: the hero hears him get up, and the player knows it is time to go back.
/// </summary>
[RequireComponent(typeof(GuardWalk))]
public class CellCheck : MonoBehaviour
{
    [SerializeField] private Mattress mattress;

    [Tooltip("The number of the point on the guard's route where he waits in the guards' room (0 is the first)")]
    [SerializeField] private int waitingPoint;

    [Tooltip("The number of the point on the guard's route that is the cell door")]
    [SerializeField] private int doorPoint = 2;

    [Tooltip("Seconds before he leaves the guards' room at which the hero hears him get up")]
    [SerializeField] private float warningSeconds = 14f;

    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Where the reason of a catch is written, for the player. Empty in the tutorial")]
    [SerializeField] private LastCatch lastCatch;

    [Tooltip("The reason, in the hero's words")]
    [SerializeField] private string reason = "I was not on the mattress at the cell check";

    [Tooltip("Raised when the guard is about to leave for the cell. The HUD shows a thought")]
    [SerializeField] private GameEvent cellCheckComing;

    private GuardWalk walk;
    private bool heroIsAwake;
    private bool warned;

    private void Awake()
    {
        walk = GetComponent<GuardWalk>();
    }

    private void OnEnable()
    {
        walk.ReachedPoint += OnReachedPoint;
        heroAwake.Subscribe(StartChecking);
    }

    private void OnDisable()
    {
        walk.ReachedPoint -= OnReachedPoint;
        heroAwake.Unsubscribe(StartChecking);
    }

    private void StartChecking()
    {
        heroIsAwake = true;
    }

    private void Update()
    {
        bool isWaiting = walk.LastPoint == waitingPoint && walk.SecondsLeftStanding > 0f;
        if (isWaiting && !warned && heroIsAwake && walk.SecondsLeftStanding <= warningSeconds)
        {
            warned = true;
            cellCheckComing.Raise();
        }
    }

    private void OnReachedPoint(int point)
    {
        if (point == waitingPoint)
        {
            // Back in the guards' room: the next round gets its own warning.
            warned = false;
        }
        if (point == doorPoint && heroIsAwake && !mattress.HeroIsOnIt)
        {
            if (lastCatch != null)
            {
                lastCatch.Remember(reason);
            }
            playerCaught.Raise();
        }
    }
}
