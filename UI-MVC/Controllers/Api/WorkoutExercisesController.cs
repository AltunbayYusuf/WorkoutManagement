using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/workoutexercises")]
    public class WorkoutExercisesController : ControllerBase
    {
        private readonly IManager _manager;
        private readonly UserManager<IdentityUser> _userManager;

        public WorkoutExercisesController(IManager manager, UserManager<IdentityUser> userManager)
        {
            _manager = manager;
            _userManager = userManager;
        }

        [HttpGet("exercise/{exerciseId}")]
        public IActionResult GetWorkoutsOfExercise(int exerciseId)
        {
            var workouts = _manager.GetWorkoutsOfExercise(exerciseId);
            return Ok(workouts);
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddExerciseToWorkout([FromBody] WorkoutExerciseDto dto)
        {
            if (dto == null || dto.WorkoutId <= 0 || dto.ExerciseId <= 0)
            {
                return BadRequest("Invalid payload.");
            }

            var workout = _manager.GetWorkoutWithExercises(dto.WorkoutId);
            if (workout == null)
            {
                return NotFound("Workout not found.");
            }

            var currentUserId = _userManager.GetUserId(User);
            var isOwner = !string.IsNullOrWhiteSpace(currentUserId) && currentUserId == workout.ManagerUserId;
            var isAdmin = User.IsInRole("admin");

            if (!isOwner && !isAdmin)
            {
                return Forbid();
            }

            _manager.AddExerciseToWorkout(dto.WorkoutId, dto.ExerciseId);
            return Ok();
        }
    }
}