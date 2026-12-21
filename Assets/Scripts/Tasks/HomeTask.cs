using UnityEngine;

/// <summary>The last task of a day that ends at home: he is back in his cell, and the blanket hides the shaft.</summary>
public class HomeTask : LevelTask
{
    [SerializeField] private HomeCell cell;
    [SerializeField] private HiddenWay way;

    private bool isHome;

    public override bool IsDone => isHome;

    private void Update()
    {
        isHome |= IsOpen && cell.HeroIsInside && way.IsCovered;
    }
}
