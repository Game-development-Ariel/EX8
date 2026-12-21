using System;
using UnityEngine;

/// <summary>
/// Put out the electricity. When a guard repaired it before he had what he needs from the dark, the task is open again.
/// </summary>
public class PowerTask : LevelTask
{
    [SerializeField] private MainPower power;

    [Tooltip("What he needs the dark for. When he has all of it the power doesn't matter any more")]
    [SerializeField] private Pickup[] neededFor = new Pickup[0];

    public override bool IsDone => power.LeverIsDown || Array.TrueForAll(neededFor, thing => !thing.IsInItsPlace);
}
