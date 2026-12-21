using UnityEngine;

/// <summary>
/// The power fell because the switch is down, so a guard walks to the panel and lifts it. The guards' room notices first.
/// After it the guards know that somebody was there, and they start to check the cell.
/// </summary>
public class PowerRepair : MonoBehaviour
{
    [SerializeField] private MainPower power;
    [SerializeField] private GuardTeam team;
    [SerializeField] private LevelLayout layout;
    [SerializeField] private CellRounds rounds;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Where he stands to repair, as (column, row), and the way he faces, in degrees: 0 is north")]
    [SerializeField] private Vector2Int panelTile;
    [SerializeField] private float facing;

    [SerializeField] private float repairSeconds = 8f;

    [SerializeField] private string thoughtWhenFirstRepaired = "The power is back. They know somebody pulled the switch.\nFrom now on they check that I am in the cell.";
    [SerializeField] private string thoughtWhenRepaired = "The power is back.";
    [SerializeField] private float thoughtSeconds = 7f;

    private GuardBrain repairer;

    private void Update()
    {
        if (!power.LeverIsDown)
        {
            repairer = null;
            return;
        }
        // Something can take him off his way (he saw the hero, or caught him). Then somebody has to go again.
        if (repairer == null || !repairer.HasErrand)
        {
            Send(ClosestToTheAlarm());
        }
    }

    private void Send(GuardBrain guard)
    {
        repairer = guard;
        if (guard == null)
        {
            return;
        }
        Vector3 panel = layout.TileCenter(panelTile) + Quaternion.Euler(0f, facing, 0f) * Vector3.forward * layout.tileSize;
        guard.Send(new GuardErrand { Tile = panelTile, LooksAt = panel, Seconds = repairSeconds, Done = Finish });
    }

    private void Finish()
    {
        power.Repair();
        thoughts.Show(rounds.HaveStarted ? thoughtWhenRepaired : thoughtWhenFirstRepaired, thoughtSeconds);
        rounds.Begin();
    }

    /// <summary>A free guard who sits in the guards' room, and if there is none the one who is closest to the panel.</summary>
    private GuardBrain ClosestToTheAlarm()
    {
        GuardBrain best = null;
        float shortest = float.MaxValue;
        bool bestIsInTheRoom = false;
        foreach (GuardBrain guard in team.Guards)
        {
            if (guard.IsChasing || guard.HasErrand)
            {
                continue;
            }
            bool isInTheRoom = LevelZones.ZoneOf(layout, layout.TileAt(guard.transform.position), layout.CellTiles()) == Zone.GuardRoom;
            float away = Vector3.Distance(guard.transform.position, layout.TileCenter(panelTile));
            if (isInTheRoom != bestIsInTheRoom ? isInTheRoom : away < shortest)
            {
                best = guard;
                shortest = away;
                bestIsInTheRoom = isInTheRoom;
            }
        }
        return best;
    }
}
