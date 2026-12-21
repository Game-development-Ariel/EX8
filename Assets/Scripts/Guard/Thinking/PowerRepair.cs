using UnityEngine;

/// <summary>
/// The power fell because the switch is down, so a guard walks to the panel and lifts it. The guards' room notices first.
/// If the hero interrupts him, he goes on with it later. After it the guards know that somebody was there, and they start to check the cell.
/// </summary>
public class PowerRepair : MonoBehaviour
{
    [SerializeField] private MainPower power;
    [SerializeField] private GuardTeam team;
    [SerializeField] private LevelLayout layout;
    [SerializeField] private CellRounds rounds;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("What he does. The hero is not the reason, so a catch doesn't end it")]
    [SerializeField] private GuardErrand repair = new GuardErrand { seconds = 8f, isAboutHero = false };

    [SerializeField] private string thoughtWhenFirstRepaired = "The guard repaired the power, and understood that somebody pulled the switch down.\nFrom now on they check that I am in the cell!";
    [SerializeField] private string thoughtWhenRepaired = "The guard repaired the power.";
    [SerializeField] private float thoughtSeconds = 7f;

    private bool wasDown;

    private void Update()
    {
        if (power.LeverIsDown && !wasDown)
        {
            ClosestToTheAlarm().Send(repair, Finish);
        }
        wasDown = power.LeverIsDown;
    }

    private void Finish()
    {
        power.Repair();
        thoughts.Show(rounds.HaveStarted ? thoughtWhenRepaired : thoughtWhenFirstRepaired, thoughtSeconds);
        rounds.Begin();
    }

    /// <summary>A guard in the guards' room, and if there is none the one who is closest to the panel.</summary>
    private GuardBrain ClosestToTheAlarm()
    {
        GuardBrain best = null;
        float shortest = float.MaxValue;
        bool bestIsInTheRoom = false;
        foreach (GuardBrain guard in team.Guards)
        {
            bool isInTheRoom = LevelZones.ZoneOf(layout, layout.TileAt(guard.transform.position), layout.CellTiles()) == Zone.GuardRoom;
            float away = Vector3.Distance(guard.transform.position, layout.TileCenter(repair.tile));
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
