using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/workouts")]
    public class WorkoutsController : ControllerBase
    {
        private readonly IManager _manager;

        public WorkoutsController(IManager manager)
        {
            _manager = manager;
        }

        
        [HttpGet]
        public IActionResult GetAll()
        {
            var workouts = _manager.GetAllWorkouts()
                .Select(w => new WorkoutDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    Description = w.Description,
                    Duration = w.Duration,
                    WorkoutType = w.WorkoutType
                });

            return Ok(workouts);
        }
    }
}