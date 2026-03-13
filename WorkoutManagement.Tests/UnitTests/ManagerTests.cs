using System.ComponentModel.DataAnnotations;
using Moq;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.DAL;

namespace WorkoutManagement.Tests.UnitTests;

public class ManagerTests
{
    private readonly Mock<IRepository> _repoMock;
    private readonly Manager _manager;

    public ManagerTests()
    {
        _repoMock = new Mock<IRepository>();
        _manager = new Manager(_repoMock.Object);
    }

    // --- AddExercise ---

    [Fact]
    public void AddExercise_ValidData_ReturnsExercise()
    {
        var result = _manager.AddExercise("Squat", 3, 10, 4, WorkoutType.Legs);
        Assert.NotNull(result);
        Assert.Equal("Squat", result.Name);
    }

    [Fact]
    public void AddExercise_ValidData_CallsCreateExercise()
    {
        _manager.AddExercise("Squat", 3, 10, 4, WorkoutType.Legs);
        _repoMock.Verify(r => r.CreateExercise(It.IsAny<Exercise>()), Times.Once);
    }

    [Fact]
    public void AddExercise_EmptyName_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() =>
            _manager.AddExercise("", 3, 10, 4, WorkoutType.Legs));
    }

    [Fact]
    public void AddExercise_InvalidName_DoesNotCallCreateExercise()
    {
        try { _manager.AddExercise("", 3, 10, 4, WorkoutType.Legs); } catch { }
        _repoMock.Verify(r => r.CreateExercise(It.IsAny<Exercise>()), Times.Never);
    }

    // --- AddExerciseToWorkout ---

    [Fact]
    public void AddExerciseToWorkout_WorkoutNotFound_ThrowsArgumentException()
    {
        _repoMock.Setup(r => r.WorkoutExists(1)).Returns(false);
        Assert.Throws<ArgumentException>(() => _manager.AddExerciseToWorkout(1, 1));
    }

    [Fact]
    public void AddExerciseToWorkout_ExerciseNotFound_ThrowsArgumentException()
    {
        _repoMock.Setup(r => r.WorkoutExists(1)).Returns(true);
        _repoMock.Setup(r => r.ExerciseExists(1)).Returns(false);
        Assert.Throws<ArgumentException>(() => _manager.AddExerciseToWorkout(1, 1));
    }

    [Fact]
    public void AddExerciseToWorkout_AlreadyExists_ThrowsInvalidOperationException()
    {
        _repoMock.Setup(r => r.WorkoutExists(1)).Returns(true);
        _repoMock.Setup(r => r.ExerciseExists(1)).Returns(true);
        _repoMock.Setup(r => r.WorkoutExerciseExists(1, 1)).Returns(true);
        Assert.Throws<InvalidOperationException>(() => _manager.AddExerciseToWorkout(1, 1));
    }

    [Fact]
    public void AddExerciseToWorkout_Valid_CallsCreateWorkoutExercise()
    {
        _repoMock.Setup(r => r.WorkoutExists(1)).Returns(true);
        _repoMock.Setup(r => r.ExerciseExists(1)).Returns(true);
        _repoMock.Setup(r => r.WorkoutExerciseExists(1, 1)).Returns(false);
        _repoMock.Setup(r => r.GetNextWorkoutExerciseOrder(1)).Returns(1);

        _manager.AddExerciseToWorkout(1, 1);

        _repoMock.Verify(r => r.CreateWorkoutExercise(It.IsAny<WorkoutExercise>()), Times.Once);
    }
}