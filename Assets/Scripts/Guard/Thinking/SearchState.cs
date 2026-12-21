using UnityEngine;

/// <summary>
/// Something was wrong: a shadow, steps, a noise. The guard goes to the place and looks around it, and then in a few more places near it.
/// If it was the hero that he half saw, and he found nobody, he goes to see who is missing from the cell.
/// </summary>
public class SearchState : GuardState
{
    // How he moves his light: how far to each side in degrees, and how fast (radians of the wave in a second).
    private const float WalkSweep = 20f;
    private const float WalkSpeed = 2f;
    private const float StandSweep = 63f;
    private const float StandSpeed = 1.8f;

    // How many random tiles he tries before he gives up looking for a next place.
    private const int TriesForNextPlace = 20;

    private int placesLeft;
    private float secondsLeft;
    private bool runs;

    public SearchState(GuardBrain guard, Vector3 place, bool sawSomeone, bool runs) : base(guard)
    {
        SawSomeone = sawSomeone;
        this.runs = runs;
        placesLeft = guard.Plan.placesToSearch;
        GoTo(guard.Map.Nearest(guard.Map.TileAt(place)));
    }

    /// <summary>True when he half saw the hero, and didn't only hear something.</summary>
    public bool SawSomeone { get; }

    public override void Tick(float seconds)
    {
        if (!Guard.Motor.Walk(runs ? Guard.Plan.runSpeed : Guard.Plan.searchSpeed, seconds))
        {
            Guard.Motor.Look(Guard.Wave(WalkSweep, WalkSpeed));
            return;
        }
        // He runs only to the first place.
        runs = false;
        Guard.Motor.Look(Guard.Wave(StandSweep, StandSpeed));
        secondsLeft -= seconds;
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
        if (SawSomeone && placesLeft <= 0)
        {
            Guard.Team.LookIntoTheCell(Guard);
        }
    }

    private void GoTo(Vector2Int tile)
    {
        Guard.GoTo(tile, 0f);
        secondsLeft = Guard.Plan.searchSeconds.Random();
    }

    private bool FindNextPlace(out Vector2Int place)
    {
        Vector2Int here = Guard.Map.TileAt(Guard.transform.position);
        int far = Guard.Plan.searchTiles;
        for (int i = 0; i < TriesForNextPlace; i++)
        {
            place = here + new Vector2Int(Mathf.RoundToInt(Random.Range((float)-far, far)), Mathf.RoundToInt(Random.Range((float)-far, far)));
            if (Guard.Map.CanWalk(place) && !Guard.Team.IsInTheCell(place))
            {
                return true;
            }
        }
        place = here;
        return false;
    }
}
