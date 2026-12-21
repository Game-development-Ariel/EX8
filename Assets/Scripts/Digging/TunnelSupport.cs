using UnityEngine;

/// <summary>
/// What he dug on this trip holds only when he had the time to support it. Back in his cell the new meters are his.
/// When he is caught before that, the earth falls back and they are lost.
/// </summary>
public class TunnelSupport : MonoBehaviour
{
    [SerializeField] private DigSite digSite;
    [SerializeField] private HomeCell cell;
    [SerializeField] private ThoughtLine thoughts;
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent meterDug;

    [Tooltip("How many meters the day asks for")]
    [SerializeField] private int meters = 3;

    [Header("What he thinks. {0} is a number of meters")]
    [SerializeField] private string oneMore = "One more meter. {0} to go.";
    [SerializeField] private string kept = "Back in time: what I dug stays. Now hide the shaft!";
    [SerializeField] private string collapsed = "I had no time to support the tunnel, and the earth fell in. Meters lost: {0}.";
    [SerializeField] private float seconds = 7f;

    private void OnEnable()
    {
        playerCaught.Subscribe(Collapse);
        meterDug.Subscribe(Count);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(Collapse);
        meterDug.Unsubscribe(Count);
    }

    private void Update()
    {
        if (digSite.FreshMeters > 0 && cell.HeroIsInside)
        {
            digSite.KeepFreshMeters();
            thoughts.Show(kept, seconds);
        }
    }

    private void Count()
    {
        int left = meters - digSite.MetersDug;
        if (left > 0)
        {
            thoughts.Show(string.Format(oneMore, left), seconds);
        }
    }

    private void Collapse()
    {
        if (digSite.FreshMeters > 0)
        {
            thoughts.Show(string.Format(collapsed, digSite.FreshMeters), seconds);
            digSite.LoseFreshMeters();
        }
    }
}
