using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.DAL.EF;

namespace WorkoutManagement.Tests.IntegrationTests;

public class ManagerIntegrationTests
{
    private WorkoutDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<WorkoutDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new WorkoutDbContext(options);
    }

    [Fact]
    public void AddWorkout_ValidData_IsSavedToDatabase()
    {
        using var context = CreateContext();
        var repo = new Repository(context);
        var manager = new Manager(repo);

        manager.AddWorkout("Test Workout", "Beschrijving", 1.0, WorkoutType.Push);

        Assert.Equal(1, context.Workouts.Count());
        Assert.Equal("Test Workout", context.Workouts.First().Name);
    }

    [Fact]
    public void AddWorkout_EmptyName_ThrowsAndNotSaved()
    {
        using var context = CreateContext();
        var repo = new Repository(context);
        var manager = new Manager(repo);

        Assert.ThrowsAny<Exception>(() =>
            manager.AddWorkout("", "Beschrijving", 1.0, WorkoutType.Push));

        Assert.Equal(0, context.Workouts.Count());
    }

    [Fact]
    public void AddExercise_ValidData_IsSavedToDatabase()
    {
        using var context = CreateContext();
        var repo = new Repository(context);
        var manager = new Manager(repo);

        manager.AddExercise("Bench Press", 3, 10, 4, WorkoutType.Push);

        Assert.Equal(1, context.Exercises.Count());
    }

    [Fact]
    public void AddExerciseToWorkout_Valid_LinkExists()
    {
        using var context = CreateContext();
        var repo = new Repository(context);
        var manager = new Manager(repo);

        var workout = manager.AddWorkout("Pull Day", "desc", 1.0, WorkoutType.Pull);
        var exercise = manager.AddExercise("Lat Pulldown", 3, 12, 3, WorkoutType.Pull);

        manager.AddExerciseToWorkout(workout.Id, exercise.Id);

        Assert.Equal(1, context.WorkoutExercises.Count());
    }
}