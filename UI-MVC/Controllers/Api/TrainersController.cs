using Microsoft.AspNetCore.Mvc;
using WorkoutManagement.BL;
using UI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;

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

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            var trainers = _manager.GetAllTrainers()
                .Select(t => new TrainerDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Email = t.Email,
                    BirthDate = t.BirthDate,
                    PhoneNumber = t.PhoneNumber,
                    ExperienceYears = t.ExperienceYears,
                    Rating = t.Rating
                });

            return Ok(trainers);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Create([FromBody] CreateTrainerDto dto)
        {
            var createdTrainer = _manager.AddTrainer(
                dto.Name,
                dto.Email,
                dto.BirthDate,
                dto.ExperienceYears,
                dto.Rating,
                dto.PhoneNumber
            );

            var result = new TrainerDto
            {
                Id = createdTrainer.Id,
                Name = createdTrainer.Name,
                Email = createdTrainer.Email,
                ExperienceYears = createdTrainer.ExperienceYears,
                BirthDate = createdTrainer.BirthDate,
                PhoneNumber = createdTrainer.PhoneNumber,
                Rating = createdTrainer.Rating
            };

            return CreatedAtAction(nameof(GetAll),result);
        }
    }
}