using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class WorkoutController : Controller
{
    private readonly IManager _manager;

    public WorkoutController(IManager manager)
    {
        _manager = manager;
    }

    public IActionResult Index()
    {
        var workouts = _manager.GetAllWorkouts();
        return View(workouts);
    }

    public IActionResult Details(int id)
    {
        var workout = _manager.GetWorkoutWithExercises(id);

        if (workout == null)
        {
            return NotFound();
        }

        return View(workout);
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(WorkoutCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            var workout = _manager.AddWorkout(
                vm.Name,
                vm.Description,
                vm.Duration,
                vm.WorkoutType
            );

            return RedirectToAction("Details", new { id = workout.Id });
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }
}