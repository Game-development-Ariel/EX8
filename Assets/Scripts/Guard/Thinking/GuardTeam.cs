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

    [Header("What the hero thinks. {0} is the name of the guard")]
    [Tooltip("Seconds a long message stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    [Tooltip("Seconds a short message stays on the screen")]
    [SerializeField] private float shortThoughtSeconds = 5f;

    [SerializeField] private string thoughtWhenSeen = "{0} saw me and is running at me! Now the cell won't help either.";
    [SerializeField] private string thoughtWhenCameraSaw = "The camera saw me! {0} is running at me, and he will come into the cell too. If the shaft is open, hide it fast!";
    [SerializeField] private string thoughtWhenOnlyCameraSaw = "The camera saw me!";
    [SerializeField] private string thoughtWhenCellIsEmpty = "The guard found an empty cell. He is running to catch me!";
    [SerializeField] private string thoughtWhenHalfSeen = "{0} saw somebody for a moment, and is going to check that I am in the cell!";
    [SerializeField] private string thoughtWhenCellIsFull = "The guard saw me in the cell and left. Now I have time until the next check.";

    [Header("Why he was caught. {0} is the name of the guard")]
    [SerializeField] private string reasonSeen = "{0} saw me and caught me.";
    [SerializeField] private string seenByGuard = "{0} saw me outside";
    [SerializeField] private string seenByCamera = "The camera saw me";
    [SerializeField] private string reasonSearched = ", and the guard came into the cell and searched.";
    [SerializeField] private string reasonSearchedAndHole = ". He came into the cell, searched and saw an opening in the wall.";
    [SerializeField] private string causeSearchedEmptyCell = ", found an empty cell and ran to look for me. ";
    [SerializeField] private string reasonHole = "{0} came in and saw an opening in the wall.";
    [SerializeField] private string causeEmptyCell = "The cell was empty. ";

    // What made the guards run after him, written before the reason of the catch. Empty when it was only a look.
    private string cause = "";
    // Who saw him outside first.
    private string seen = "";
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
        cause = "";
        seen = "";
    }

    /// <summary>Writes a message about this guard on the screen. {0} in the words is his name.</summary>
    public void Tell(GuardBrain guard, string words, float seconds)
    {
        thoughts.Show(string.Format(words, guard.Character.name), seconds);
    }

    /// <summary>What made this guard run after the hero. It is told again when he is caught for it. {0} in the words is the guard's name.</summary>
    public void Blame(GuardBrain guard, string words)
    {
        cause = string.Format(words, guard.Character.name);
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
        MarkAsSeen(string.Format(seenByGuard, guard.Character.name));
        Tell(guard, thoughtWhenSeen, shortThoughtSeconds);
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
        MarkAsSeen(seenByCamera);
        cause = "";
        GuardBrain closest = searcher != null ? searcher : ClosestWhoCanGo();
        if (closest == null)
        {
            thoughts.Show(thoughtWhenOnlyCameraSaw, thoughtSeconds);
            return;
        }
        Tell(closest, thoughtWhenCameraSaw, thoughtSeconds);
        SearchTheCell(closest);
    }

    private GuardBrain ClosestWhoCanGo()
    {
        GuardBrain closest = null;
        foreach (GuardBrain guard in guards)
        {
            bool canGo = !guard.IsChasing && (!guard.HasErrand || guard.IsBusyWithHero);
            if (canGo && (closest == null || guard.DistanceToHero < closest.DistanceToHero))
            {
                closest = guard;
            }
        }
        return closest;
    }

    /// <summary>
    /// A guard runs to the cell to search it. If it is empty he runs after the hero, and now he knows where to look.
    /// Only one guard does it.
    /// </summary>
    public void SearchTheCell(GuardBrain guard)
    {
        MarkAsSeen(string.Format(seenByGuard, guard.Character.name));
        if (searcher != null)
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
                Catch(guard, seen + (way.LeavesSign ? reasonSearchedAndHole : reasonSearched));
            }
            else
            {
                CellIsEmpty(guard, seen + causeSearchedEmptyCell);
            }
        });
    }

    /// <summary>A guard half saw somebody and found nobody. He goes to see who is missing from the cell, and leaves when all is well.</summary>
    public void LookIntoTheCell(GuardBrain guard)
    {
        LookIntoTheCell(guard, thoughtWhenHalfSeen);
    }

    /// <summary>The same for any other reason, with what the hero thinks when the guard sets out. {0} in it is the guard's name.</summary>
    public void LookIntoTheCell(GuardBrain guard, string thought)
    {
        if (IsLookingForHim || IsCheckingTheCell || guard.HasErrand)
        {
            return;
        }
        Tell(guard, thought, thoughtSeconds);
        IsCheckingTheCell = true;
        guard.Send(guard.Plan.lookIntoTheCell, () => SeeWhoIsInTheCell(guard));
    }

    private void SeeWhoIsInTheCell(GuardBrain guard)
    {
        IsCheckingTheCell = false;
        if (!cell.HeroIsInside)
        {
            CellIsEmpty(guard, causeEmptyCell);
        }
        else if (way.LeavesSign)
        {
            Catch(guard, reasonHole);
        }
        else
        {
            thoughts.Show(thoughtWhenCellIsFull, shortThoughtSeconds);
        }
    }

    /// <summary>What he carries at the first moment he is seen is lost, also if he gets it home. who is remembered for the reason of the catch.</summary>
    private void MarkAsSeen(string who)
    {
        if (!IsLookingForHim)
        {
            IsLookingForHim = true;
            seen = who;
            seizedThings.Mark();
        }
    }

    private void CellIsEmpty(GuardBrain guard, string why)
    {
        thoughts.Show(thoughtWhenCellIsEmpty, shortThoughtSeconds);
        Blame(guard, why);
        guard.Chase(true);
    }

    // ---------------------------------------------------------------- a catch

    /// <summary>The guard who ran after him has him.</summary>
    public void Catch(GuardBrain guard)
    {
        Catch(guard, cause + reasonSeen);
    }

    /// <summary>The guard has him, and this is how he knew. {0} in the reason is the guard's name.</summary>
    public void Catch(GuardBrain guard, string reason)
    {
        lastCatch.Remember(string.Format(reason, guard.Character.name));
        // What he brought to the cell after he was seen is taken too. What he still carries, his Carrier loses by itself.
        seizedThings.Take();
        if (way.LeavesSign || cell.HeroIsInTheShaft)
        {
            way.CloseByGuard();
        }
        playerCaught.Raise();
    }
}
