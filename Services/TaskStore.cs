using task_scheduling_management_system.Models;
using task_scheduling_management_system.DataStructures;

namespace task_scheduling_management_system.Services;

public class TaskStore : ITaskStore
{
    private DynamicArray<TaskItem> _tasks = new();

    public DynamicArray<TaskItem> Tasks => _tasks;
    public double TimeLimitHours { get; set; } = 0;

    public void SetTasks(DynamicArray<TaskItem> tasks)
    {
        _tasks = tasks ?? new DynamicArray<TaskItem>();
    }
}
