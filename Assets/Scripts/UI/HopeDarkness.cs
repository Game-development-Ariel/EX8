using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// In a level the dark closes in from the sides as the hope falls, and only the middle of the view stays clear.
/// The tutorial has its own narrow view (TunnelVision), because its hope is always low.
/// </summary>
public class HopeDarkness : MonoBehaviour
{
    [SerializeField] private Hope hope;

    [Tooltip("A picture that is clear in the middle and black at the sides")]
    [SerializeField] private Image dark;

    [Tooltip("With this much hope or more there is no dark at all")]
    [SerializeField] private float hopeWhenClear = 70f;

    [Tooltip("With this much hope or less the dark is full")]
    [SerializeField] private float hopeWhenDarkest = 10f;

    private void Update()
    {
        Color color = dark.color;
        color.a = Mathf.InverseLerp(hopeWhenClear, hopeWhenDarkest, hope.Current);
        dark.color = color;
    }
}
