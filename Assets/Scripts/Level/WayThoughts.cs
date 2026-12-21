using UnityEngine;

/// <summary>What the hero tells himself when he hides the hole in the wall with the blanket.</summary>
public class WayThoughts : MonoBehaviour
{
    [SerializeField] private HiddenWay way;
    [SerializeField] private ThoughtLine thoughts;

    [SerializeField] private string thoughtWhenHidden = "The shaft is hidden.";
    [SerializeField] private string thoughtWhenStonesAreHidden = "The blanket hides the stones I moved.";

    [Tooltip("Seconds the thought stays on the screen")]
    [SerializeField] private float thoughtSeconds = 5f;

    private void OnEnable()
    {
        way.Covered += Think;
    }

    private void OnDisable()
    {
        way.Covered -= Think;
    }

    private void Think(bool isOpenWay)
    {
        thoughts.Show(isOpenWay ? thoughtWhenHidden : thoughtWhenStonesAreHidden, thoughtSeconds);
    }
}
