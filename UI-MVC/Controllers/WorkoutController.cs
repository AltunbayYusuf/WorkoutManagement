using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class WorkoutController : Controller
{
    private readonly IManager _manager;
    private readonly UserManager<IdentityUser> _userManager;

    public WorkoutController(IManager manager, UserManager<IdentityUser> userManager)
    {
        _manager = manager;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var workouts = _manager.GetAllWorkouts();
        return View(workouts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var workout = _manager.GetWorkoutWithExercises(id);

        if (workout == null)
        {
            return NotFound();
        }

        // Sprint 7: toon beheerder (email) op detailpagina
        string? managerEmail = null;
        if (!string.IsNullOrWhiteSpace(workout.ManagerUserId))
        {
            var managerUser = await _userManager.FindByIdAsync(workout.ManagerUserId);
            managerEmail = managerUser?.Email;
        }

        ViewBag.ManagerEmail = managerEmail;

        // Sprint 7: bepaal of de ingelogde user mag wijzigen (owner of admin)
        var currentUserId = _userManager.GetUserId(User);
        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var isOwner = isAuthenticated
                      && !string.IsNullOrWhiteSpace(currentUserId)
                      && currentUserId == workout.ManagerUserId;
        var isAdmin = isAuthenticated && User.IsInRole("admin");

        ViewBag.CanEdit = isAuthenticated && (isOwner || isAdmin);

        return View(workout);
    }

    [HttpGet]
    [Authorize]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Add(WorkoutCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            // Sprint 7: koppel workout aan ingelogde user
            var userId = _userManager.GetUserId(User);

            var workout = _manager.AddWorkout(
                vm.Name,
                vm.Description,
                vm.Duration,
                vm.WorkoutType,
                userId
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