using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A small arrow over the place of every open task. It is seen only when the place is in front of him, also through walls,
/// and it is hidden for the task he already stands at.
/// </summary>
public class GoalArrows : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private Interactor hands;

    [Tooltip("The hero's camera")]
    [SerializeField] private Camera view;

    [Tooltip("The arrows. There are never more goals on the screen than these")]
    [SerializeField] private RectTransform[] arrows = new RectTransform[0];

    [Tooltip("The arrow is this high above the floor, in meters")]
    [SerializeField] private float height = 1.85f;

    [Tooltip("An arrow is still drawn when it is this far out of the screen, as a part of the screen's size")]
    [SerializeField] private float outOfScreen = 0.025f;

    [Header("The movement")]
    [Tooltip("How far the arrow goes up, in pixels of the reference screen")]
    [SerializeField] private float rise = 9.3f;

    [Tooltip("Seconds of going up and coming down again")]
    [SerializeField] private float seconds = 1.4f;

    private void LateUpdate()
    {
        List<LevelTask> open = tasks.OpenTasks();
        // Soft at both ends, like a slow breath.
        float up = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time / seconds * (1f + 1f), 1f)) * rise;
        for (int i = 0; i < arrows.Length; i++)
        {
            Interactable goal = i < open.Count ? open[i].Place.GetComponent<Interactable>() : null;
            bool isSeen = Place(goal, up, arrows[i]);
            arrows[i].gameObject.SetActive(isSeen);
        }
    }

    /// <summary>Puts an arrow over a goal. Returns false when it should not be seen.</summary>
    private bool Place(Interactable goal, float up, RectTransform arrow)
    {
        if (goal == null || hands.Current == goal)
        {
            return false;
        }
        Vector3 place = goal.StandPlace;
        place.y = height;
        Vector3 onScreen = view.WorldToViewportPoint(place);
        if (onScreen.z <= 0f || !IsOnScreen(onScreen.x) || !IsOnScreen(onScreen.y))
        {
            return false;
        }
        arrow.anchorMin = arrow.anchorMax = onScreen;
        arrow.anchoredPosition = Vector2.up * up;
        return true;
    }

    private bool IsOnScreen(float part)
    {
        return part > -outOfScreen && part < 1f + outOfScreen;
    }
}
