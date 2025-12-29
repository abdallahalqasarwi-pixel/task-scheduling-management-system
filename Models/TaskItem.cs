namespace task_scheduling_management_system.Models;

public class TaskItem
{
    public string Name { get; private set; } = string.Empty;
    public double TimeRequired { get; private set; }
    public double ProductivityValue { get; private set; }

    private TaskItem()
    {

    }

    private TaskItem(string name, double timeRequired, double productivityValue)
    {
        Name = name;
        TimeRequired = timeRequired;
        ProductivityValue = productivityValue;
    }

    public static TaskItem Create(string name, double timeRequired, double productivityValue)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException("Task name is required.");
        }

        if (timeRequired <= 0)
        {
            throw new ArgumentException("Task's time required must be more than zero.");
        }

        if (productivityValue <= 0)
        {
            throw new ArgumentException("Task's productivity value must be more than zero.");
        }

        return new TaskItem(name, timeRequired, productivityValue);
    }
}
