using UnityEngine;

/// <summary>
/// Something was wrong: a shadow, steps, a noise. The guard goes to the place and looks around it, and then in a few more places near it.
/// If it was the hero that he half saw, and he found nobody, he goes to see who is missing from the cell.
/// </summary>
public class SearchState : GuardState
{
    private const float WalkSweep = 20f;
    private const float WalkSweepsPerSecond = 0.32f;
    private const float StandSweep = 63f;
    private const float StandSweepsPerSecond = 0.29f;
    // How many random tiles he tries before he gives up looking for a next place.
    private const int TriesForNextPlace = 20;

    private readonly bool sawSomeone;
    private readonly bool runs;
    private int placesLeft;
    private float secondsLeft;

    public SearchState(GuardBrain guard, Vector3 place, bool sawSomeone, bool runs) : base(guard)
    {
        this.sawSomeone = sawSomeone;
        this.runs = runs;
        placesLeft = guard.Plan.placesToSearch;
        GoTo(guard.Map.Nearest(guard.Map.TileAt(place)));
    }

    public override void Tick()
    {
        bool isFirstPlace = placesLeft == Guard.Plan.placesToSearch;
        if (!Guard.Motor.Walk(runs && isFirstPlace ? Guard.Plan.runSpeed : Guard.Plan.searchSpeed))
        {
            Guard.Motor.Look(WalkSweep * Waves.Sine(Time.time * WalkSweepsPerSecond));
            return;
        }
        Guard.Motor.Look(StandSweep * Waves.Sine(Time.time * StandSweepsPerSecond));
        secondsLeft -= Time.deltaTime;
        if (secondsLeft > 0f)
        {
            return;
        }
        placesLeft--;
        if (placesLeft > 0 && FindNextPlace(out Vector2Int next))
        {
            GoTo(next);
            return;
        }
        Guard.BackToRoutine();
        if (sawSomeone)
        {
            Guard.Team.LookIntoTheCell(Guard);
        }
    }

    private void GoTo(Vector2Int tile)
    {
        Guard.GoTo(tile, 0f);
        secondsLeft = Random.Range(Guard.Plan.searchSeconds.x, Guard.Plan.searchSeconds.y);
    }

    private bool FindNextPlace(out Vector2Int place)
    {
        Vector2Int here = Guard.Map.TileAt(Guard.transform.position);
        int far = Guard.Plan.searchTiles;
        for (int i = 0; i < TriesForNextPlace; i++)
        {
            // The upper end of a range of whole numbers is not included, so 1 is added to it.
            place = here + new Vector2Int(Random.Range(-far, far + 1), Random.Range(-far, far + 1));
            if (Guard.Map.CanWalk(place) && !Guard.Team.IsInTheCell(place))
            {
                return true;
            }
        }
        place = here;
        return false;
    }
}
