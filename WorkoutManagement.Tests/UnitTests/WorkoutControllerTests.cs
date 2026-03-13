using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UI_MVC.Controllers;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.Tests.UnitTests;

public class WorkoutControllerTests
{
    private readonly Mock<IManager> _managerMock;
    private readonly Mock<UserManager<IdentityUser>> _userManagerMock;
    private readonly WorkoutController _controller;

    public WorkoutControllerTests()
    {
        _managerMock = new Mock<IManager>();

        var store = new Mock<IUserStore<IdentityUser>>();
        _userManagerMock = new Mock<UserManager<IdentityUser>>(
            store.Object, null, null, null, null, null, null, null, null);

        _controller = new WorkoutController(_managerMock.Object, _userManagerMock.Object);
    }

    // --- Index ---

    [Fact]
    public void Index_ReturnsViewResult_WithWorkoutList()
    {
        var workouts = new List<Workout>
        {
            new Workout { Id = 1, Name = "Push Day", Duration = 1.0, WorkoutType = WorkoutType.Push }
        };
        _managerMock.Setup(m => m.GetAllWorkouts()).Returns(workouts);

        var result = _controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Workout>>(viewResult.Model);
        Assert.Single(model);
    }

    [Fact]
    public void Index_CallsGetAllWorkouts()
    {
        _managerMock.Setup(m => m.GetAllWorkouts()).Returns(new List<Workout>());

        _controller.Index();

        // VERIFICATION
        _managerMock.Verify(m => m.GetAllWorkouts(), Times.Once);
    }

    // --- Add POST ---

    [Fact]
    public void Add_InvalidModelState_ReturnsViewWithoutCallingManager()
    {
        _controller.ModelState.AddModelError("Name", "Verplicht");

        var vm = new UI_MVC.Models.WorkoutCreateViewModel();
        var result = _controller.Add(vm);

        Assert.IsType<ViewResult>(result);
        // VERIFICATION: manager mag niet worden aangeroepen bij ongeldig model
        _managerMock.Verify(m => m.AddWorkout(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<double>(),
            It.IsAny<WorkoutType>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Add_ValidModelState_CallsAddWorkout()
    {
        var vm = new UI_MVC.Models.WorkoutCreateViewModel
        {
            Name = "Test",
            Description = "Desc",
            Duration = 1.0,
            WorkoutType = WorkoutType.Push
        };

        var workout = new Workout { Id = 1, Name = "Test", Duration = 1.0, WorkoutType = WorkoutType.Push };
        _managerMock.Setup(m => m.AddWorkout(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<double>(),
            It.IsAny<WorkoutType>(),
            It.IsAny<string>())).Returns(workout);

        _userManagerMock.Setup(u => u.GetUserId(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
            .Returns("user-id-123");

        var result = _controller.Add(vm);

        _managerMock.Verify(m => m.AddWorkout(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<double>(),
            It.IsAny<WorkoutType>(),
            It.IsAny<string>()), Times.Once);
    }
}