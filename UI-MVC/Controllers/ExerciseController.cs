using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using WorkoutManagement.UI_MVC.Models;


public class ExerciseController : Controller
{
    private readonly IManager _manager;

    public ExerciseController(IManager manager)
    {
        _manager = manager;
    }

    public IActionResult Details(int id)
    {
        var exercise = _manager.GetExercise(id);

        if (exercise == null)
        {
            return NotFound();
        }

        var vm = new ExerciseDetailsViewModel
        {
            Exercise = exercise,
            WorkoutsContainingExercise = _manager.GetWorkoutsOfExercise(id),
            AllWorkouts = _manager.GetAllWorkouts()
        };

        return View(vm);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToWorkout(int exerciseId, int selectedWorkoutId, int order)
    {
        _manager.AddExerciseToWorkout(selectedWorkoutId, exerciseId, order);

        return RedirectToAction("Details", new { id = exerciseId });
    }


}