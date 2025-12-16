using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainersController : ControllerBase
    {
        private readonly IManager _manager;

        public TrainersController(IManager manager)
        {
            _manager = manager;
        }

        // GET: /api/trainers
        [HttpGet]
        public IActionResult GetAll()
        {
            var trainers = _manager.GetAllTrainers();
            return Ok(trainers);
        }

        // POST: /api/trainers
        [HttpPost]
        public IActionResult Create([FromBody] Trainer trainer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _manager.AddTrainer(
                trainer.Name,
                trainer.Email,
                trainer.BirthDate,
                trainer.ExperienceYears,
                trainer.Rating
            );

            return Created("", trainer);
        }
    }
}