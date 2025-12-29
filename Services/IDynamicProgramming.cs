using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;

namespace task_scheduling_management_system.Services;

public interface IDynamicProgramming
{
    DPResult SolveDynamicProgramming(DynamicArray<TaskItem> tasks, double maxTime);
}
