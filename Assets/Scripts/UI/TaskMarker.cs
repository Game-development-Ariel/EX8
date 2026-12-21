using UnityEngine;

/// <summary>
/// Points the marker on the screen at the next task of the level, and at the mattress when the hero carries something
/// to bring home or when only the way back is left.
/// It is in the levels whose guards walk fixed routes. A day whose guards think has arrows over its open tasks (GoalArrows).
/// </summary>
public class TaskMarker : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private LevelRound round;
    [SerializeField] private TargetIndicator indicator;
    [SerializeField] private Transform mattress;
    [SerializeField] private Carrier carrier;

    private void Update()
    {
        LevelTask next = tasks.NextTask;
        if (carrier.Count > 0)
        {
            indicator.PointAt(mattress);
        }
        else if (next != null)
        {
            indicator.PointAt(next.Place);
        }
        else
        {
            indicator.PointAt(round.OnlyTheWayBackIsLeft ? mattress : null);
        }
    }
}
