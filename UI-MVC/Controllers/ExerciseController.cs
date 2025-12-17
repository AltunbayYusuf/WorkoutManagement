using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;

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

        return View(exercise);
    }
}