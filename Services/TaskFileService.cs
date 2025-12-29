using System.Net;
using System.Text;
using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;

namespace task_scheduling_management_system.Services;

public class TaskFileService : ITaskFileService
{
    public (DynamicArray<TaskItem> tasks, double availableHours) ParseTasksFile(Stream fileStream)
    {
        double availableHours = 8.0; // default available hours

        using (var reader = new StreamReader(fileStream, Encoding.ASCII))
        {
            string line;
            int numberOfTasks = 0;
            DynamicArray<TaskItem> tasks;

            // Load Number of tasks at first line
            line = reader.ReadLine().Trim();
            if (int.TryParse(line, out int taskCount))
            {
                numberOfTasks = taskCount;
                tasks = new DynamicArray<TaskItem>(numberOfTasks);
            }
            else
            {
                tasks = new DynamicArray<TaskItem>();
            }

            // Load available hours from second line
            line = reader.ReadLine().Trim();
            if (double.TryParse(line, out double hours))
            {
                availableHours = hours;
            }

            while ((line = reader.ReadLine()) is not null)
            {
                line = line.Trim();

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split("\t");

                if (parts.Length >= 3)
                {
                    if (double.TryParse(parts[1], out double timeRequired) && double.TryParse(parts[2], out double productivityValue))
                    {
                        tasks.Add(TaskItem.Create(parts[0], timeRequired, productivityValue));
                    }
                }
            }

            return (tasks, availableHours);
        }
    }

    public byte[] ExportTasksToFile(DynamicArray<TaskItem> tasks, double availableHours)
    {
        using (var ms = new MemoryStream()) // File in RAM that write data to it
        {
            using (var writer = new StreamWriter(ms, Encoding.UTF8))
            {
                writer.WriteLine(tasks.Count);
                writer.WriteLine(availableHours.ToString("F1")); // F1 for one decimal place

                for (int i = 0; i < tasks.Count; i++)
                {
                    var task = tasks[i];
                    if (task != null)
                    {
                        writer.WriteLine($"{task.Name}\t{task.TimeRequired:F1}\t{task.ProductivityValue}");
                    }
                }

                writer.Flush(); // Make sure all text in buffer is written to memory
                return ms.ToArray();
            }
        }
    }
}
