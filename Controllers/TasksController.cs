using Microsoft.AspNetCore.Mvc;
using task_scheduling_management_system.Models;
using task_scheduling_management_system.Services;

namespace task_scheduling_management_system.Controllers;

public class TasksController : Controller
{
    private readonly ITaskFileService _fileService;
    private readonly ITaskStore _taskStore;

    public TasksController(ITaskFileService fileService, ITaskStore taskStore)
    {
        _fileService = fileService;
        _taskStore = taskStore;
    }

    public IActionResult Index()
    {
        ViewBag.AvailableHours = _taskStore.TimeLimitHours;
        return View(_taskStore.Tasks);
    }

    [HttpPost]
    public IActionResult Upload(IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            using (var stream = file.OpenReadStream())
            {
                var (parsedTasks, availableHours) = _fileService.ParseTasksFile(stream);
                _taskStore.SetTasks(parsedTasks);
                _taskStore.TimeLimitHours = availableHours;
            }
            TempData["Success"] = $"Uploaded {_taskStore.Tasks.Count} tasks successfully! Available hours: {_taskStore.TimeLimitHours:F1}";
        }
        else
        {
            TempData["Error"] = "Please select a valid file.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AddTask(string name, double timeRequired, double productivityValue)
    {
        if (string.IsNullOrWhiteSpace(name) || timeRequired <= 0 || productivityValue <= 0)
        {
            TempData["Error"] = "Invalid task data. All fields must be filled correctly.";
            return RedirectToAction("Index");
        }

        _taskStore.Tasks.Add(TaskItem.Create(name, timeRequired, productivityValue));
        TempData["Success"] = "Task added successfully!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteTask(int index)
    {
        if (index >= 0 && index < _taskStore.Tasks.Count)
        {
            _taskStore.Tasks.RemoveAt(index);
            TempData["Success"] = "Task deleted successfully!";
        }

        return RedirectToAction("Index");
    }

    [HttpGet, HttpPost]
    public IActionResult Download()
    {
        byte[] fileBytes = _fileService.ExportTasksToFile(_taskStore.Tasks, _taskStore.TimeLimitHours);
        return File(fileBytes, "text/plain", "tasks.txt");
    }
}
