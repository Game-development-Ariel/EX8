using UnityEngine;

/// <summary>
/// The electricity of the tunnel. Two things put it out: the switch in the electric room, until a guard repairs it,
/// and a bombing, for a few seconds. It comes back only when both are over. Whatever works on it (lamps, cameras, a cable with
/// current) hears PowerOut and PowerBack from here only.
/// </summary>
public class MainPower : MonoBehaviour
{
    [Tooltip("The switch in the electric room. Empty on a night without it")]
    [SerializeField] private PowerLever lever;

    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;

    [Tooltip("Raised when he pulled the switch all the way down. Its sound listens to it")]
    [SerializeField] private GameEvent leverPulled;

    private bool isBlasted;
    private bool leverWasDown;

    /// <summary>True from the moment he pulled the switch down until a guard lifted it.</summary>
    public bool LeverIsDown => lever != null && lever.IsDown;

    public bool IsOut { get; private set; }

    /// <summary>A guard lifted the switch.</summary>
    public void Repair()
    {
        lever.Lift();
    }

    /// <summary>A bombing cut the power, or its few seconds are over.</summary>
    public void SetBlasted(bool isOut)
    {
        isBlasted = isOut;
    }

    private void Update()
    {
        if (LeverIsDown && !leverWasDown)
        {
            leverPulled.Raise();
        }
        leverWasDown = LeverIsDown;
        bool isOutNow = LeverIsDown || isBlasted;
        if (isOutNow != IsOut)
        {
            IsOut = isOutNow;
            (IsOut ? powerOut : powerBack).Raise();
        }
    }
}
