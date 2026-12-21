using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the guards of a level know together. One rule holds it: whoever is seen outside the cell is taken, and running back to the cell
/// doesn't erase it. When a guard sees the hero he runs after him, and another one blocks the way home. When only a camera saw him,
/// or the guard lost him, one of them comes to the cell: an empty cell sends him out to run, and a full one is searched.
/// </summary>
public class GuardTeam : MonoBehaviour
{
    [SerializeField] private GuardBrain[] guards = new GuardBrain[0];

    [Header("The map")]
    [SerializeField] private LevelLayout layout;

    [Tooltip("The tiles the furniture takes. The guards walk around them")]
    [SerializeField] private Vector2Int[] furniture = new Vector2Int[0];

    [Header("The hero")]
    [SerializeField] private FirstPersonMovement hero;
    [SerializeField] private HomeCell cell;
    [SerializeField] private HiddenWay way;
    [SerializeField] private SeizedThings seizedThings;

    [Tooltip("The walls, so steps are not heard through them")]
    [SerializeField] private LayerMask walls;

    [Tooltip("The height of a guard's ears, in meters")]
    [SerializeField] private float earHeight = 1.5f;

    [Header("A catch")]
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private LastCatch lastCatch;
    [SerializeField] private ThoughtLine thoughts;

    [Header("Before the day begins")]
    [Tooltip("The guards live this many seconds before the hero wakes up, so every day finds them in the middle of something else")]
    [SerializeField] private float secondsLivedBefore = 240f;

    [Tooltip("That time is lived in moments of this many seconds")]
    [SerializeField] private float momentSeconds = 0.1f;

    [Header("What the hero thinks")]
    [SerializeField] private float thoughtSeconds = 6f;
    [SerializeField] private string thoughtWhenSeen = "He saw me. Now the cell won't help either.";
    [SerializeField] private string thoughtWhenCameraSaw = "The camera saw me. Someone is running to the cell.";
    [SerializeField] private string thoughtWhenCellIsEmpty = "They found an empty cell. They are looking for me.";
    [SerializeField] private string thoughtWhenHalfSeen = "He is not sure what he saw. He is going to look into the cell.";
    [SerializeField] private string thoughtWhenCellIsFull = "He looked at me, and went away.";

    [Header("Why he was caught")]
    [SerializeField] private string reasonSeen = "a guard saw me outside";
    [SerializeField] private string reasonSearched = "they saw me outside, and searched the cell";
    [SerializeField] private string reasonHole = "a guard saw the hole in the wall";

    private GuardMap map;
    private GuardBrain searcher;

    public GuardMap Map => map ??= new GuardMap(layout, furniture);

    public IReadOnlyList<GuardBrain> Guards => guards;
    public Vector3 HeroPlace => hero.transform.position;
    public bool HeroIsBehindTheWall => cell.HeroIsBehindTheWall;

    /// <summary>The place in front of the hole in the wall of the cell.</summary>
    public Vector3 PlaceOfTheHole => way.SignPlace;

    /// <summary>True from the moment the hero was seen outside until he pays for it.</summary>
    public bool IsLookingForHim { get; private set; }

    /// <summary>True while a guard is on his way to look into the cell, or is there.</summary>
    public bool IsCheckingTheCell { get; private set; }

    /// <summary>True for the guard who runs to search the cell, or found it empty and runs after the hero.</summary>
    public bool IsSearchedBy(GuardBrain guard)
    {
        return searcher == guard;
    }

    private void OnEnable()
    {
        playerCaught.Subscribe(Forget);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(Forget);
    }

    private void Start()
    {
        for (float lived = 0f; lived < secondsLivedBefore; lived += momentSeconds)
        {
            foreach (GuardBrain guard in guards)
            {
                guard.Live(momentSeconds, false);
            }
        }
    }

    private void Forget()
    {
        IsLookingForHim = false;
        IsCheckingTheCell = false;
        searcher = null;
    }

    public bool IsInTheCell(Vector2Int tile)
    {
        return cell.Has(tile);
    }

    /// <summary>True when another guard already does this, or is on his way to do it.</summary>
    public bool IsTaken(GuardActivity activity, GuardBrain asking)
    {
        foreach (GuardBrain guard in guards)
        {
            if (guard != asking && guard.Activity == activity)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>True when the hero walks right behind this guard, with no wall between them. In the cell and in a hiding place he is quiet.</summary>
    public bool HeroIsHeardBy(GuardBrain guard)
    {
        return hero.IsWalking && !cell.HeroIsThere && !guard.Eyes.HeroIsInHidingPlace
            && guard.DistanceToHero < guard.Plan.hearsStepsWithin && NothingBetween(guard);
    }

    /// <summary>True when no wall stands between a guard and the hero.</summary>
    public bool NothingBetween(GuardBrain guard)
    {
        return NothingBetween(guard.transform.position, HeroPlace);
    }

    /// <summary>True when no wall stands between two places on the floor.</summary>
    public bool NothingBetween(Vector3 from, Vector3 to)
    {
        Vector3 ears = Vector3.up * earHeight;
        return !Physics.Linecast(from + ears, to + ears, walls);
    }

    // ---------------------------------------------------------------- the hero was seen

    /// <summary>A guard is sure that he saw the hero outside. He runs after him, and another one goes to block the way home.</summary>
    public void HeroWasSeen(GuardBrain guard)
    {
        MarkAsSeen();
        thoughts.Show(thoughtWhenSeen, thoughtSeconds);
        guard.BeWorriedAtLeast(1f);
        guard.Chase(false);
        GuardBrain blocker = System.Array.Find(guards, other => other != guard && other.IsFree);
        if (blocker != null)
        {
            blocker.Send(blocker.Plan.blockTheWay, null);
        }
        foreach (GuardBrain other in guards)
        {
            other.BeWorriedAtLeast(other.Plan.worryOfTheOthers);
        }
    }

    /// <summary>A camera saw the hero. It can't catch him, so the closest guard who can runs to the cell.</summary>
    public void CameraSawHero()
    {
        thoughts.Show(thoughtWhenCameraSaw, thoughtSeconds);
        GuardBrain closest = null;
        foreach (GuardBrain guard in guards)
        {
            bool canGo = !guard.IsChasing && (!guard.HasErrand || guard.IsBusyWithHero);
            if (canGo && (closest == null || guard.DistanceToHero < closest.DistanceToHero))
            {
                closest = guard;
            }
        }
        SearchTheCell(closest);
    }

    /// <summary>
    /// A guard runs to the cell to search it. If it is empty he runs after the hero, and now he knows where to look.
    /// Only one guard does it. guard is null when everybody is busy.
    /// </summary>
    public void SearchTheCell(GuardBrain guard)
    {
        MarkAsSeen();
        if (searcher != null || guard == null)
        {
            return;
        }
        searcher = guard;
        IsCheckingTheCell = true;
        guard.BeWorriedAtLeast(1f);
        guard.Send(guard.Plan.searchTheCell, () =>
        {
            IsCheckingTheCell = false;
            if (cell.HeroIsInside)
            {
                Catch(guard, way.LeavesSign ? reasonHole : reasonSearched);
            }
            else
            {
                CellIsEmpty(guard);
            }
        });
    }

    /// <summary>A guard half saw somebody and found nobody. He goes to see who is missing from the cell, and leaves when all is well.</summary>
    public void LookIntoTheCell(GuardBrain guard)
    {
        if (IsLookingForHim || IsCheckingTheCell || guard.HasErrand)
        {
            return;
        }
        thoughts.Show(thoughtWhenHalfSeen, thoughtSeconds);
        IsCheckingTheCell = true;
        guard.Send(guard.Plan.lookIntoTheCell, () => SeeWhoIsInTheCell(guard));
    }

    private void SeeWhoIsInTheCell(GuardBrain guard)
    {
        IsCheckingTheCell = false;
        if (!cell.HeroIsInside)
        {
            CellIsEmpty(guard);
        }
        else if (way.LeavesSign)
        {
            Catch(guard, reasonHole);
        }
        else
        {
            thoughts.Show(thoughtWhenCellIsFull, thoughtSeconds);
        }
    }

    /// <summary>What he carries at the first moment he is seen is lost, also if he gets it home.</summary>
    private void MarkAsSeen()
    {
        if (!IsLookingForHim)
        {
            IsLookingForHim = true;
            seizedThings.Mark();
        }
    }

    private void CellIsEmpty(GuardBrain guard)
    {
        thoughts.Show(thoughtWhenCellIsEmpty, thoughtSeconds);
        guard.Chase(true);
    }

    // ---------------------------------------------------------------- a catch

    public void Catch(GuardBrain guard)
    {
        Catch(guard, reasonSeen);
    }

    public void Catch(GuardBrain guard, string reason)
    {
        lastCatch.Remember(guard.Character.name + ": " + reason);
        // What he brought to the cell after he was seen is taken too. What he still carries, his Carrier loses by itself.
        seizedThings.Take();
        if (way.LeavesSign || cell.HeroIsBehindTheWall)
        {
            way.CloseByGuard();
        }
        playerCaught.Raise();
    }
}
