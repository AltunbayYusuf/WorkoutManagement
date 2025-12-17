using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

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

        // GET: api/workoutexercises/exercise/5
        [HttpGet("exercise/{exerciseId}")]
        public IActionResult GetWorkoutsOfExercise(int exerciseId)
        {
            var workouts = _manager.GetWorkoutsOfExercise(exerciseId);
            return Ok(workouts);
        }

        // POST: api/workoutexercises
        [HttpPost]
        public IActionResult AddExerciseToWorkout([FromBody] WorkoutExercise we)
        {
            _manager.AddExerciseToWorkout(we.WorkoutId, we.ExerciseId, we.Order);
            return Ok();
        }
    }
}