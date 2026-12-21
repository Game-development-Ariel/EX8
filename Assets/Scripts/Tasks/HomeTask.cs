using UnityEngine;

/// <summary>The last task of a day that ends at home: he is back in his cell, and the blanket hides the shaft.</summary>
public class HomeTask : LevelTask
{
    [SerializeField] private HomeCell cell;
    [SerializeField] private HiddenWay way;

    [Tooltip("What has to be done before going home counts")]
    [SerializeField] private LevelTask after;

    private bool isHome;

    public override bool IsDone => isHome;

    private void Update()
    {
        isHome |= after.IsDone && cell.HeroIsInside && way.IsCovered;
    }
}
