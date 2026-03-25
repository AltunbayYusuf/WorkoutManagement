using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WorkoutManagement.BL;
using UI_MVC.Models;
using Microsoft.AspNetCore.Authorization;

namespace UI_MVC.Controllers;

public class ExerciseController : Controller
{
    private readonly IManager _manager;
    private readonly UserManager<IdentityUser> _userManager;

    public ExerciseController(IManager manager, UserManager<IdentityUser> userManager)
    {
        _manager = manager;
        _userManager = userManager;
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
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult AddToWorkout(int exerciseId, int selectedWorkoutId)
    {
        var workout = _manager.GetWorkoutWithExercises(selectedWorkoutId);
        if (workout == null)
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        var isOwner = !string.IsNullOrWhiteSpace(currentUserId) && currentUserId == workout.ManagerUserId;
        var isAdmin = User.IsInRole("admin");

        if (!isOwner && !isAdmin)
            return Forbid();

        try
        {
            _manager.AddExerciseToWorkout(selectedWorkoutId, exerciseId);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Details", new { id = exerciseId });
    }

}