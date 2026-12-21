using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The tasks of a level. Every frame it asks each task if it is done. The first time a task is done it shows the hero's
/// thought, gives the hope, and tells whoever listens. A task that became undone (a guard took the thing) is rewarded again
/// when it is done again. A task can wait for others, and all the open ones can be done in any order.
/// The level is ready to end when every task that is not optional is done.
/// </summary>
public class LevelTasks : MonoBehaviour
{
    [SerializeField] private LevelTask[] tasks;
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Raised every time a task is done. The sound listens to it")]
    [SerializeField] private GameEvent taskDone;

    [Tooltip("Seconds the thought of a finished task stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    // For every task, true after its thought and hope were given. False again when it became undone.
    private bool[] rewarded;

    public LevelTask[] Tasks => tasks;

    /// <summary>Raised when a task is done, and when it is undone again, so whoever shows the tasks can follow.</summary>
    public event Action Changed;

    /// <summary>True when every task that the level needs is done. The optional ones don't count.</summary>
    public bool AllDone
    {
        get
        {
            foreach (LevelTask task in tasks)
            {
                if (!task.IsDone && !task.IsOptional)
                {
                    return false;
                }
            }
            return true;
        }
    }

    /// <summary>The first open task that the level needs, or null when all are done.</summary>
    public LevelTask NextTask
    {
        get
        {
            foreach (LevelTask task in tasks)
            {
                if (task.IsOpen && !task.IsOptional)
                {
                    return task;
                }
            }
            return null;
        }
    }

    /// <summary>All the tasks he can do now, in the order of the journal.</summary>
    public List<LevelTask> OpenTasks()
    {
        var open = new List<LevelTask>();
        foreach (LevelTask task in tasks)
        {
            if (task.IsOpen && !task.IsOptional)
            {
                open.Add(task);
            }
        }
        return open;
    }

    private void Awake()
    {
        rewarded = new bool[tasks.Length];
    }

    private void Update()
    {
        for (int i = 0; i < tasks.Length; i++)
        {
            if (!rewarded[i] && tasks[i].IsDone)
            {
                rewarded[i] = true;
                Reward(tasks[i]);
            }
            else if (rewarded[i] && !tasks[i].IsDone)
            {
                rewarded[i] = false;
                Changed?.Invoke();
            }
        }
    }

    private void Reward(LevelTask task)
    {
        if (task.ThoughtWhenDone != "")
        {
            thoughts.Show(task.ThoughtWhenDone, thoughtSeconds);
        }
        if (task.HopeWhenDone > 0)
        {
            hope.Add(task.HopeWhenDone, task.HopeReason);
        }
        if (task.RaisedWhenDone != null)
        {
            task.RaisedWhenDone.Raise();
        }
        taskDone.Raise();
        Changed?.Invoke();
    }
}
