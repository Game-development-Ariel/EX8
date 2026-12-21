using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The guards know what should be on the table. A guard who sees the place of a thing that is gone goes to look for it in the cell.
/// </summary>
public class MissingThings : MonoBehaviour
{
    /// <summary>One thing they know, and the place a guard has to see to notice that it is gone.</summary>
    [Serializable]
    public class Known
    {
        public Pickup thing;
        public Vector3 place;

        [Tooltip("What it is, in the hero's words: the bulb")]
        public string name = "";
    }

    [SerializeField] private GuardTeam team;
    [SerializeField] private CellRounds rounds;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("While they laugh at him they notice nothing")]
    [SerializeField] private BreakingPoint breakingPoint;

    [SerializeField] private Known[] known = new Known[0];

    [Tooltip("The check comes this fast, in seconds")]
    [SerializeField] private float secondsUntilCheck = 12f;

    [Tooltip("{0} is the guard's name, and {1} is the thing")]
    [SerializeField] private string thought = "{0} saw that {1} is gone. They are going to check the cell!";
    [SerializeField] private float thoughtSeconds = 7f;

    private readonly HashSet<Known> noticed = new HashSet<Known>();

    private void Update()
    {
        foreach (Known one in known)
        {
            if (one.thing.IsInItsPlace)
            {
                noticed.Remove(one);
            }
            else if (!noticed.Contains(one) && !breakingPoint.IsGoingOn)
            {
                GuardBrain witness = Witness(one.place);
                if (witness != null)
                {
                    Notice(one, witness);
                }
            }
        }
    }

    private GuardBrain Witness(Vector3 place)
    {
        foreach (GuardBrain guard in team.Guards)
        {
            if (!guard.IsAsleep && !guard.IsChasing && !team.IsCheckingTheCell && guard.Eyes.SeesPlace(place))
            {
                return guard;
            }
        }
        return null;
    }

    private void Notice(Known one, GuardBrain witness)
    {
        noticed.Add(one);
        witness.BeWorriedAtLeast(1f);
        thoughts.Show(string.Format(thought, witness.Character.name, one.name), thoughtSeconds);
        rounds.Begin();
        rounds.ComeWithin(secondsUntilCheck);
    }
}
