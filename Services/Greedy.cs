using System.Diagnostics;
using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;

namespace task_scheduling_management_system.Services;

public class Greedy : IGreedy
{
    public GreedyResult SolveGreedy(DynamicArray<TaskItem> tasks, double maxTime)
    {
        var stopwatch = Stopwatch.StartNew();
        var selectedTasks = new DynamicArray<TaskItem>();
        double totalTime = 0;
        double totalProductivity = 0;

        for (int i = 0; i < tasks.Count; i++)
        {
            var task = tasks[i];
            if (task == null) continue;

            if (totalTime + task.TimeRequired <= maxTime)
            {
                selectedTasks.Add(task);
                totalTime += task.TimeRequired;
                totalProductivity += task.ProductivityValue;
            }
        }

        stopwatch.Stop();

        return new GreedyResult
        {
            SelectedTasks = selectedTasks,
            TotalTime = totalTime,
            TotalProductivity = totalProductivity,
            ExecutionSeconds = stopwatch.Elapsed.TotalSeconds
        };
    }
}
