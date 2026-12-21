using UnityEngine;

/// <summary>Break the root at the end of the tunnel.</summary>
public class RootTask : LevelTask
{
    [SerializeField] private DigSite digSite;

    public override bool IsDone => digSite.RootIsBroken;
}
