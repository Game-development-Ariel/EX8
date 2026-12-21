using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The mark over the head of one guard: "!" when he runs after the hero, and "?" when he goes to look or is worried.
/// It is seen only when nothing stands between him and the hero, so it doesn't give away a guard behind a wall.
/// </summary>
public class GuardMark : MonoBehaviour
{
    private const string Chases = "!";
    private const string Wonders = "?";

    [SerializeField] private GuardBrain guard;
    [SerializeField] private Camera view;

    [Tooltip("The colored box that is shown and hidden")]
    [SerializeField] private RectTransform box;
    [SerializeField] private Text sign;

    [Tooltip("The height of the mark over the floor, in meters")]
    [SerializeField] private float height = 2.1f;

    [Tooltip("With more worry than this, from 0 to 1, he has a mark also in his ordinary day")]
    [Range(0f, 1f)]
    [SerializeField] private float worryThatShows = 0.3f;

    // After the camera moved in this frame.
    private void LateUpdate()
    {
        string mark = MarkOf(guard);
        Vector3 onScreen = view.WorldToViewportPoint(guard.transform.position + Vector3.up * height);
        bool isShown = mark != "" && onScreen.z > 0f && guard.Team.NothingBetween(guard);
        box.gameObject.SetActive(isShown);
        if (isShown)
        {
            sign.text = mark;
            box.anchorMin = onScreen;
            box.anchorMax = onScreen;
        }
    }

    private string MarkOf(GuardBrain one)
    {
        if (one.IsChasing)
        {
            return Chases;
        }
        return one.IsSearching || one.Worry > worryThatShows ? Wonders : "";
    }
}
