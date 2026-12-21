using UnityEngine;

/// <summary>
/// A place in the level that can say if the hero is in it right now: his mattress, his whole cell, the box of food.
/// Whoever only needs that answer (the guards' eyes, the eating key) asks this, and doesn't care which place it is.
/// </summary>
public abstract class HeroPlace : MonoBehaviour
{
    public abstract bool HeroIsThere { get; }
}
