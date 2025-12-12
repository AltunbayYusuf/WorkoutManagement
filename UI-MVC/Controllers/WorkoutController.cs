using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.UI_MVC.Models;

public class WorkoutController : Controller
{
    private readonly IManager _manager;

    public WorkoutController(IManager manager)
    {
        _manager = manager;
    }

    // GET: /Workout/Index
    public IActionResult Index()
    {
        var workouts = _manager.GetAllWorkouts();
        return View(workouts);
    }

    // GET: /Workout/Details/5
    public IActionResult Details(int id)
    {
        var workout = _manager.GetWorkoutWithExercises(id);

        if (workout == null)
        {
            return NotFound();
        }

        return View(workout);
    }

    // GET: /Workout/Add
    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    // POST: /Workout/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(WorkoutCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var workout = _manager.AddWorkout(
            vm.Name,
            vm.Description,
            vm.Duration,
            vm.WorkoutType
        );

        return RedirectToAction("Details", new { id = workout.Id });
    }
}