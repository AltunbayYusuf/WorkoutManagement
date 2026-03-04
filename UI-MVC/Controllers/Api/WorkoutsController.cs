using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UI_MVC.Models.Dto;
using WorkoutManagement.BL;
using WorkoutManagement.DAL.EF;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/workouts")]
    public class WorkoutsController : ControllerBase
    {
        private readonly IManager _manager;
        private readonly WorkoutDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public WorkoutsController(
            IManager manager,
            WorkoutDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _manager = manager;
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        [AllowAnonymous]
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

        // Sprint 7: PUT - alleen owner of admin
        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkoutDto dto)
        {
            if (dto == null)
                return BadRequest("Missing body.");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id);
            if (workout == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("admin");
            var isOwner = workout.ManagerUserId != null && workout.ManagerUserId == userId;

            if (!isAdmin && !isOwner)
                return Forbid();

            workout.Description = dto.Description;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}