using UnityEngine;

/// <summary>
/// The hero's mattress in a level. It is his place: a guard who sees him on it sees a prisoner where he should be,
/// so on the mattress he is never caught. It is also where he hides what he brings back (the Stash on the same object).
/// "On the mattress" is a distance and not a trigger, because after a catch the hero is put back on it without walking in.
/// </summary>
public class Mattress : HeroPlace
{
    [SerializeField] private Transform hero;

    [Tooltip("Closer than this to the middle of the mattress, in meters along the floor, the hero is on it")]
    [SerializeField] private float radius = 1.1f;

    public override bool HeroIsThere => HeroIsOnIt;

    public bool HeroIsOnIt
    {
        get
        {
            Vector3 away = hero.position - transform.position;
            away.y = 0f;
            return away.magnitude <= radius;
        }
    }
}
