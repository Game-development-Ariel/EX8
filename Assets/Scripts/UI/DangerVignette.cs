using UnityEngine;
using UnityEngine.UI;

/// <summary>Colors the edges of the screen when a guard sees the hero: the surer the guard is, the stronger the color.</summary>
public class DangerVignette : MonoBehaviour
{
    [SerializeField] private DangerMeter danger;

    [Tooltip("A picture that is full at the edges of the screen and clear in the middle")]
    [SerializeField] private Image edges;

    [Tooltip("How strong the edges get when a guard is sure, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float strongest = 0.9f;

    [Tooltip("How fast the edges follow what the guard sees, per second")]
    [SerializeField] private float followSpeed = 2.5f;

    private void Update()
    {
        Color color = edges.color;
        color.a = Mathf.MoveTowards(color.a, danger.Seen * strongest, followSpeed * Time.deltaTime);
        edges.color = color;
    }
}
