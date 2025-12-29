using task_scheduling_management_system.DataStructures;

namespace task_scheduling_management_system.Models;

public class GreedyResult
{
    public double TotalProductivity { get; set; }
    public double TotalTime { get; set; }
    public double ExecutionSeconds { get; set; }
    public DynamicArray<TaskItem> SelectedTasks { get; set; } = new();
}
