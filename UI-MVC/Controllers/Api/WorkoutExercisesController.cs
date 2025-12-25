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

        public WorkoutExercisesController(IManager manager)
        {
            _manager = manager;
        }

        [HttpGet("exercise/{exerciseId}")]
        public IActionResult GetWorkoutsOfExercise(int exerciseId)
        {
            var workouts = _manager.GetWorkoutsOfExercise(exerciseId);
            return Ok(workouts);
        }

        [HttpPost]
        public IActionResult AddExerciseToWorkout([FromBody] WorkoutExerciseDto dto)
        {
            _manager.AddExerciseToWorkout(dto.WorkoutId, dto.ExerciseId, dto.Order);
            return Ok();
        }

    }
}