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

    [Tooltip("Where a guard stands when he looks into the cell")]
    [SerializeField] private Vector2Int insideTheCell;

    [Tooltip("Where a guard stands when he blocks the way to the cell")]
    [SerializeField] private Vector2Int outsideTheCell;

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

    [Header("How long, in seconds")]
    [SerializeField] private float secondsOfLookingIn = 3f;
    [SerializeField] private float secondsOfBlocking = 5f;
    [Tooltip("Seconds a long message stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    [Tooltip("Seconds a short message stays on the screen")]
    [SerializeField] private float shortThoughtSeconds = 5f;

    [Header("What the hero thinks. {0} is the name of the guard")]
    [SerializeField] private string thoughtWhenSeen = "{0} saw me and is running at me! Now the cell won't help either.";
    [SerializeField] private string thoughtWhenCameraSaw = "The camera saw me! {0} is running at me, and he will come into the cell too. If the shaft is open, hide it fast!";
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
    private GuardBrain visitor;

    public GuardMap Map => map ??= new GuardMap(layout, furniture);

    public IReadOnlyList<GuardBrain> Guards => guards;
    public Vector3 HeroPlace => hero.transform.position;
    public bool HeroIsBehindTheWall => cell.HeroIsBehindTheWall;

    /// <summary>Where a guard stands when he looks into the cell.</summary>
    public Vector2Int InsideTheCell => insideTheCell;

    /// <summary>Where a guard stands when he guards the way to the cell.</summary>
    public Vector2Int OutsideTheCell => outsideTheCell;

    /// <summary>True from the moment the hero was seen outside until he pays for it.</summary>
    public bool IsLookingForHim => searcher != null;

    /// <summary>True while a guard is on his way to the cell, or looks into it.</summary>
    public bool IsCheckingTheCell => (searcher != null && searcher.HasErrand) || (visitor != null && visitor.HasErrand);

    private void OnEnable()
    {
        playerCaught.Subscribe(Forget);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(Forget);
    }

    private void Forget()
    {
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

    /// <summary>True when the hero walks right behind this guard, with no wall between them.</summary>
    public bool HeroIsHeardBy(GuardBrain guard)
    {
        if (!hero.IsWalking || cell.HeroIsThere)
        {
            return false;
        }
        return Vector3.Distance(guard.transform.position, HeroPlace) < guard.Plan.hearsStepsWithin && NothingBetween(guard);
    }

    /// <summary>True when no wall stands between a guard and the hero.</summary>
    public bool NothingBetween(GuardBrain guard)
    {
        Vector3 ears = Vector3.up * earHeight;
        return !Physics.Linecast(guard.transform.position + ears, HeroPlace + ears, walls);
    }

    // ---------------------------------------------------------------- the hero was seen

    /// <summary>A guard is sure that he saw the hero outside. He runs after him, and another one goes to block the way home.</summary>
    public void HeroWasSeen(GuardBrain guard)
    {
        seizedThings.Mark();
        RememberWhoSaw(string.Format(seenByGuard, guard.Character.name));
        Tell(guard, thoughtWhenSeen, shortThoughtSeconds);
        guard.Chase(false);
        foreach (GuardBrain other in guards)
        {
            if (other != guard && other.IsFree)
            {
                other.Send(new GuardErrand
                {
                    Tile = outsideTheCell,
                    LooksAt = hero.transform.position,
                    Seconds = secondsOfBlocking,
                    Runs = true,
                });
                return;
            }
        }
    }

    /// <summary>A camera saw the hero. It can't catch him, so the closest guard runs to the cell.</summary>
    public void CameraSawHero()
    {
        if (IsLookingForHim)
        {
            return;
        }
        foreach (GuardBrain guard in guards)
        {
            if (guard.IsChasing)
            {
                return; // Somebody already runs after him.
            }
        }
        seizedThings.Mark();
        RememberWhoSaw(seenByCamera);
        GuardBrain closest = ClosestGuard();
        Tell(closest, thoughtWhenCameraSaw, thoughtSeconds);
        SearchTheCell(closest);
    }

    /// <summary>A guard runs to the cell to search it. If it is empty he runs after the hero, and now he knows where to look.</summary>
    public void SearchTheCell(GuardBrain guard)
    {
        searcher = guard;
        guard.BeWorried(1f);
        guard.Send(LookInto(true, () =>
        {
            if (cell.HeroIsInside)
            {
                Catch(guard, seen + (way.LeavesSign ? reasonSearchedAndHole : reasonSearched));
            }
            else
            {
                CellIsEmpty(guard, seen + causeSearchedEmptyCell);
            }
        }));
    }

    /// <summary>A guard half saw somebody and found nobody. He goes to see who is missing from the cell, and leaves when all is well.</summary>
    public void LookIntoTheCell(GuardBrain guard)
    {
        LookIntoTheCell(guard, thoughtWhenHalfSeen);
    }

    /// <summary>The same for any other reason, with what the hero thinks when the guard sets out.</summary>
    public void LookIntoTheCell(GuardBrain guard, string thought)
    {
        if (IsLookingForHim)
        {
            return;
        }
        visitor = guard;
        Tell(guard, thought, thoughtSeconds);
        guard.Send(LookInto(false, () =>
        {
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
                Tell(guard, thoughtWhenCellIsFull, shortThoughtSeconds);
            }
        }));
    }

    private void RememberWhoSaw(string who)
    {
        if (seen.Length == 0)
        {
            seen = who;
        }
    }

    private void CellIsEmpty(GuardBrain guard, string why)
    {
        Tell(guard, thoughtWhenCellIsEmpty, shortThoughtSeconds);
        Blame(guard, why);
        guard.Chase(true);
    }

    private GuardErrand LookInto(bool runs, System.Action done)
    {
        return new GuardErrand { Tile = insideTheCell, LooksAt = way.SignPlace, Seconds = secondsOfLookingIn, Runs = runs, Done = done };
    }

    private GuardBrain ClosestGuard()
    {
        GuardBrain closest = guards[0];
        foreach (GuardBrain guard in guards)
        {
            if (Vector3.Distance(guard.transform.position, HeroPlace) < Vector3.Distance(closest.transform.position, HeroPlace))
            {
                closest = guard;
            }
        }
        return closest;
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
