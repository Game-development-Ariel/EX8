using UnityEngine;

/// <summary>
/// The guard saw the hero outside his cell and runs after him. A hiding place he saw him enter doesn't help, and the cell doesn't either.
/// When he loses him he goes to look for him in the cell. When he already knows that the cell is empty he doesn't lose him any more.
/// </summary>
public class ChaseState : GuardState
{
    private readonly bool knowsWhereHeIs;
    private Vector3 lastSeenPlace;
    private float secondsLost;
    private float secondsToThink;

    public ChaseState(GuardBrain guard, bool knowsWhereHeIs) : base(guard)
    {
        this.knowsWhereHeIs = knowsWhereHeIs;
        lastSeenPlace = guard.Team.HeroPlace;
    }

    public override void Tick()
    {
        GuardPlan plan = Guard.Plan;
        bool isSeen = knowsWhereHeIs || (Guard.Eyes.SeesHero && !Guard.Team.HeroIsBehindTheWall);
        // For a moment he still knows where the hero went, also when a corner hides him.
        if (isSeen || secondsLost < plan.sawHimHideSeconds)
        {
            lastSeenPlace = Guard.Team.HeroPlace;
        }
        secondsLost = isSeen ? 0f : secondsLost + Time.deltaTime;
        if (secondsLost > plan.secondsToLoseHim)
        {
            Guard.BackToRoutine();
            Guard.Team.SearchTheCell(Guard);
            return;
        }

        secondsToThink -= Time.deltaTime;
        if (secondsToThink <= 0f)
        {
            secondsToThink = plan.secondsBetweenThoughts;
            // The only way to someone behind the wall is through the cell.
            Guard.GoTo(Guard.Team.HeroIsBehindTheWall ? Guard.Team.InsideTheCell : Guard.Map.Nearest(Guard.Map.TileAt(lastSeenPlace)), 0f);
        }
        bool isAtTheEnd = Guard.Motor.Walk(plan.runSpeed);
        Vector3 toHero = Guard.Team.HeroPlace - Guard.transform.position;
        toHero.y = 0f;
        // Whoever knows and stands as close as he can get has him too: he pulls him out of the shaft.
        if ((isSeen && toHero.magnitude < plan.catchDistance) || (knowsWhereHeIs && isAtTheEnd))
        {
            Guard.Team.Catch(Guard);
        }
    }
}
