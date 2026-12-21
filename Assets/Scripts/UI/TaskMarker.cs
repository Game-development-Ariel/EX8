using UnityEngine;

/// <summary>
/// Points the marker on the screen at the next task of the level, and at the mattress when the hero carries something
/// to bring home or when only the way back is left.
/// Every level has it: without it, players of the medium and the hard levels did not know where to go.
/// </summary>
public class TaskMarker : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private LevelRound round;
    [SerializeField] private TargetIndicator indicator;
    [SerializeField] private Transform mattress;
    [SerializeField] private Carrier carrier;

    [Tooltip("True when everything he carries goes home first. False when the task itself says where to go next")]
    [SerializeField] private bool pointsHomeWhileCarrying = true;

    private void Update()
    {
        LevelTask next = tasks.NextTask;
        if (pointsHomeWhileCarrying && carrier.Count > 0)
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
