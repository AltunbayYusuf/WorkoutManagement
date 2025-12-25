using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class ExerciseController : Controller
{
    private readonly IManager _manager;

    public ExerciseController(IManager manager)
    {
        _manager = manager;
    }

    public IActionResult Details(int id)
    {
        var exercise = _manager.GetExerciseWithWorkouts(id);

        if (exercise == null)
        {
            return NotFound();
        }

        var vm = new ExerciseDetailsViewModel
        {
            Exercise = exercise,

            WorkoutsContainingExercise =
                exercise.WorkoutExercises.Select(we => we.Workout),

            AllWorkouts = _manager.GetAllWorkouts()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToWorkout(int exerciseId, int selectedWorkoutId, int order)
    {
        try
        {
            _manager.AddExerciseToWorkout(selectedWorkoutId, exerciseId, order);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Details", new { id = exerciseId });
    }
}