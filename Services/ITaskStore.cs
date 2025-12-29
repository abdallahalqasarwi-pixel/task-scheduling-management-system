using task_scheduling_management_system.Models;
using task_scheduling_management_system.DataStructures;

namespace task_scheduling_management_system.Services;

public interface ITaskStore
{
    DynamicArray<TaskItem> Tasks { get; }
    double TimeLimitHours { get; set; }
    void SetTasks(DynamicArray<TaskItem> tasks);
}
