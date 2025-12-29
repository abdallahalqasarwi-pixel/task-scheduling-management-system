using task_scheduling_management_system.DataStructures;
using task_scheduling_management_system.Models;

namespace task_scheduling_management_system.Services;

public interface ITaskFileService
{
    (DynamicArray<TaskItem> tasks, double availableHours) ParseTasksFile(Stream fileStream);
    byte[] ExportTasksToFile(DynamicArray<TaskItem> tasks, double availableHours);
}
