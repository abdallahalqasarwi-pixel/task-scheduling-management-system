using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;

namespace task_scheduling_management_system.Services;

public interface IGreedy
{
    GreedyResult SolveGreedy(DynamicArray<TaskItem> tasks, double maxTime);
}