using UnityEngine;

/// <summary>
/// Ties a thing to its task: it can be used only while the task is open. Before that nothing is written next to it,
/// because he doesn't know yet what it is for. When the task is done this script leaves the thing alone.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class OpenWithTask : MonoBehaviour
{
    [SerializeField] private LevelTask task;

    private Interactable thing;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void Update()
    {
        if (!task.IsDone)
        {
            thing.enabled = task.IsOpen;
        }
    }
}
