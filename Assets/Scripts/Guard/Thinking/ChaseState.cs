using UnityEngine;

/// <summary>
/// The guard saw the hero outside his cell and runs after him. A hiding place he saw him enter doesn't help, and the cell doesn't either.
/// He runs to the last place where he saw him. When he loses him he goes to look for him in the cell. When he already knows
/// that the cell is empty he doesn't lose him any more.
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

    public override void Tick(float seconds)
    {
        GuardPlan plan = Guard.Plan;
        bool canBeFound = knowsWhereHeIs || CanBeFound();
        if (knowsWhereHeIs || (canBeFound && Guard.Eyes.SeesHero))
        {
            secondsLost = 0f;
            lastSeenPlace = Guard.Team.HeroPlace;
        }
        else
        {
            secondsLost += seconds;
        }
        if (secondsLost > plan.secondsToLoseHim)
        {
            // First what he does next, and then back: he goes on without standing.
            Guard.Team.SearchTheCell(Guard);
            Guard.BackToRoutine();
            return;
        }

        secondsToThink -= seconds;
        if (secondsToThink <= 0f)
        {
            secondsToThink = plan.secondsBetweenThoughts;
            // The only way to someone behind the wall is through the hole in it.
            Vector3 goal = knowsWhereHeIs && Guard.Team.HeroIsBehindTheWall ? Guard.Team.PlaceOfTheHole : lastSeenPlace;
            Guard.GoTo(Guard.Map.Nearest(Guard.Map.TileAt(goal)), 0f);
        }
        bool isAtTheEnd = Guard.Motor.Walk(plan.runSpeed, seconds);
        // Whoever knows and stands as close as he can get has him too: he pulls him out of the shaft.
        if ((canBeFound && Guard.DistanceToHero < plan.catchDistance) || (knowsWhereHeIs && isAtTheEnd))
        {
            Guard.Team.Catch(Guard);
        }
    }

    /// <summary>True unless he is behind the wall, or was already in a hiding place when the guard came around the corner.</summary>
    private bool CanBeFound()
    {
        if (Guard.Team.HeroIsBehindTheWall)
        {
            return false;
        }
        return !Guard.Eyes.HeroIsInHidingPlace || secondsLost < Guard.Plan.sawHimHideSeconds;
    }
}
