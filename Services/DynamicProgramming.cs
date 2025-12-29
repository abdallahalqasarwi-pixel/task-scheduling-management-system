using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;
using System.Diagnostics;

namespace task_scheduling_management_system.Services;

public class DynamicProgrammingService : IDynamicProgramming
{
    private sealed class PathNode
    {
        public int TaskIndex { get; }
        public PathNode Prev { get; }

        public PathNode(int taskIndex, PathNode prev)
        {
            TaskIndex = taskIndex;
            Prev = prev;
        }
    }

    public DPResult SolveDynamicProgramming(DynamicArray<TaskItem> tasks, double maxTime)
    {
        const int timeScale = 2;

        int n = tasks.Count;
        int tableSize = (int)(maxTime * timeScale);

        var stopwatch = Stopwatch.StartNew();

        var dp = new double[tableSize + 1];

        var path = new PathNode[tableSize + 1];

        for (int i = 0; i < n; i++)
        {
            var task = tasks[i];
            if (task == null) continue;

            int taskTimeUnits = (int)(task.TimeRequired * timeScale);

            for (int t = tableSize; t >= taskTimeUnits; t--)
            {
                double includeValue = dp[t - taskTimeUnits] + task.ProductivityValue;
                double excludeValue = dp[t];

                if (includeValue > excludeValue)
                {
                    dp[t] = includeValue;
                    path[t] = new PathNode(i, path[t - taskTimeUnits]);
                }
            }
        }

        var selectedTasks = new DynamicArray<TaskItem>();
        var node = path[tableSize];

        while (node != null)
        {
            var task = tasks[node.TaskIndex];
            if (task != null)
                selectedTasks.Add(task);

            node = node.Prev;
        }

        stopwatch.Stop();

        return new DPResult
        {
            MaxProductivity = dp[tableSize],
            SelectedTasks = selectedTasks,
            DPArray = dp,
            ExecutionSeconds = stopwatch.Elapsed.TotalSeconds
        };
    }

}
