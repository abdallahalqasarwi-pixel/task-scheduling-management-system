using task_scheduling_management_system.DataStructures;

namespace task_scheduling_management_system.Models;

public class DPResult
{
    public double MaxProductivity {get;set;}
    public DynamicArray<TaskItem> SelectedTasks {get;set;} = new();
    public double[] DPArray {get;set;} = Array.Empty<double>();
    public double ExecutionSeconds {get;set;}
}
