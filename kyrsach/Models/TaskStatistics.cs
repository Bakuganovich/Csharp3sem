namespace Kyrsach.Models;

/// <summary>Summary values displayed above the task list.</summary>
public readonly struct TaskStatistics
{
    public TaskStatistics(int total, int completed)
    {
        Total = total;
        Completed = completed;
    }

    public int Total { get; }

    public int Completed { get; }
}
