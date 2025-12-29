using Microsoft.AspNetCore.Mvc;
using task_scheduling_management_system.Services;

namespace task_scheduling_management_system.Controllers;

public class SchedulerController : Controller
    {
        private readonly IDynamicProgramming _dpService;
        private readonly IGreedy _greedyService;
        private readonly ITaskStore _taskStore;

        public SchedulerController(
            IDynamicProgramming dpService,
            IGreedy greedyService,
            ITaskStore taskStore)
        {
            _dpService = dpService;
            _greedyService = greedyService;
            _taskStore = taskStore;
        }

        public IActionResult DynamicProgramming(double? hours = null, double? maxTime = null)
        {
            if (_taskStore.Tasks.Count == 0)
            {
                TempData["Error"] = "No tasks available. Please upload tasks first.";
                return RedirectToAction("Index", "Tasks");
            }

            double timeLimit = CalculateTimeLimit(hours, maxTime, _taskStore.TimeLimitHours);
            _taskStore.TimeLimitHours = timeLimit;

            var result = _dpService.SolveDynamicProgramming(_taskStore.Tasks, timeLimit);
            ViewBag.MaxTime = timeLimit;
            ViewBag.MaxTimeHours = timeLimit;
            ViewBag.Tasks = _taskStore.Tasks;
            return View(result);
        }

        public IActionResult Comparison(double? hours = null, double? maxTime = null)
        {
            if (_taskStore.Tasks.Count == 0)
            {
                TempData["Error"] = "No tasks available. Please upload tasks first.";
                return RedirectToAction("Index", "Tasks");
            }

            double timeLimit = CalculateTimeLimit(hours, maxTime, _taskStore.TimeLimitHours);
            _taskStore.TimeLimitHours = timeLimit;

            var dpResult = _dpService.SolveDynamicProgramming(_taskStore.Tasks, timeLimit);
            var greedyResult = _greedyService.SolveGreedy(_taskStore.Tasks, timeLimit);

            ViewBag.DPResult = dpResult;
            ViewBag.GreedyResult = greedyResult;
            ViewBag.MaxTime = timeLimit;
            ViewBag.MaxTimeHours = timeLimit;

            return View();
        }

        private static double CalculateTimeLimit(double? hours, double? maxTime, double currentStoredHours)
        {
            if (hours.HasValue && hours.Value > 0)
            {
                return hours.Value;
            }

            if (maxTime.HasValue && maxTime.Value > 0)
            {
                return maxTime.Value;
            }

            if (currentStoredHours > 0)
            {
                return currentStoredHours;
            }

            // Default to 8 hours
            return 8.0;
        }
    }
