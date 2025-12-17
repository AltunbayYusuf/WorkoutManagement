using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;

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

        // GET: /api/workouts
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_manager.GetAllWorkouts());
        }
    }
}