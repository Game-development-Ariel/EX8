using UnityEngine;

/// <summary>A task that is done when he gets to a place, after another task opened the way to it.</summary>
public class ReachTask : LevelTask
{
    [SerializeField] private Transform hero;
    [SerializeField] private LevelTask after;

    [Tooltip("Closer than this to the place, in meters along the floor, he is there")]
    [SerializeField] private float distance = 1.6f;

    private bool isThere;

    public override bool IsDone => isThere;

    private void Update()
    {
        Vector3 away = hero.position - Place.position;
        away.y = 0f;
        isThere |= after.IsDone && away.magnitude < distance;
    }
}
