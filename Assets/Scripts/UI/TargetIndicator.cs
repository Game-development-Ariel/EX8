using UnityEngine;

/// <summary>
/// A small marker on the screen for one place in the tunnel: the place the current tutorial step
/// points at, or the next task of a level.
/// When the place is in view the marker sits on it. When it is to the side or behind, the marker waits at the edge of the screen
/// and points the way, so the player always knows where to turn, even through walls.
/// </summary>
public class TargetIndicator : MonoBehaviour
{
    [Tooltip("The tutorial, which says where to point in every step. Empty in a level: there other scripts call PointAt")]
    [SerializeField] private TutorialDirector director;
    [SerializeField] private Transform hero;

    [Tooltip("The object that is shown and hidden")]
    [SerializeField] private RectTransform marker;

    [Tooltip("The arrow picture. It points down when it is not turned")]
    [SerializeField] private RectTransform arrow;

    [Tooltip("The hero's camera. The marker is placed where the camera sees the place")]
    [SerializeField] private Camera view;

    [Tooltip("How far from the middle of the screen the marker may go, as a part of the screen. 0.5 is the very edge")]
    [Range(0.1f, 0.5f)]
    [SerializeField] private float edge = 0.42f;

    [Tooltip("The marker points at this height above the place, in meters")]
    [SerializeField] private float heightAbovePlace = 1f;

    [Tooltip("Closer than this, in meters, the marker hides: the hero is there")]
    [SerializeField] private float hideDistance = 1.6f;

    private Transform target;

    private void Start()
    {
        marker.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (director != null)
        {
            director.StepStarted += PointAt;
            director.StepReturned += PointAt;
        }
    }

    private void OnDisable()
    {
        if (director != null)
        {
            director.StepStarted -= PointAt;
            director.StepReturned -= PointAt;
        }
    }

    private void PointAt(TutorialStep step)
    {
        target = step != null ? step.ArrowTarget : null;
    }

    /// <summary>Points the marker at a place. Null hides it.</summary>
    public void PointAt(Transform place)
    {
        target = place;
    }

    private void LateUpdate()
    {
        float distance = target != null ? Vector3.Distance(hero.position, target.position) : 0f;
        bool show = target != null && distance > hideDistance;
        marker.gameObject.SetActive(show);
        if (!show)
        {
            return;
        }

        Vector3 onScreen = view.WorldToViewportPoint(target.position + Vector3.up * heightAbovePlace);
        Vector2 fromMiddle = ScreenEdge.Place(onScreen, edge, out bool outOfView);
        // Out of view the arrow points the way to turn. In view the marker is on the place, and the arrow points down at it.
        arrow.localRotation = outOfView ? Quaternion.Euler(0f, 0f, ScreenEdge.ArrowAngle(fromMiddle)) : Quaternion.identity;

        Vector2 anchor = ScreenEdge.Middle + fromMiddle;
        marker.anchorMin = anchor;
        marker.anchorMax = anchor;
    }
}
