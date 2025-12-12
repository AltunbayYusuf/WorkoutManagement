using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

public class WorkoutController : Controller
{
    private readonly IManager _manager;

    public WorkoutController(IManager manager)
    {
        _manager = manager;
    }

    // /Workout/Index
    public IActionResult Index()
    {
        var workouts = _manager.GetAllWorkouts();
        return View(workouts);
    }

    // /Workout/Details/5
    public IActionResult Details(int id)
    {
        var workout = _manager.GetWorkoutWithExercises(id);

        if (workout == null)
        {
            return NotFound();
        }

        return View(workout);
    }
}