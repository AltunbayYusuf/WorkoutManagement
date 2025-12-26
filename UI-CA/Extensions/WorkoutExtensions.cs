using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI.CA.Extensions;

public static class WorkoutExtensions
{
    public static string GetStringRepresentation(this Workout workout)
    {
        var trainerName = workout.Trainer != null ? workout.Trainer.Name : "unknown";

        return $"Name: {workout.Name}\t" +
               $"Description: {workout.Description}\t" +
               $"Duration: {workout.Duration:0.##}h\t" +
               $"Type: {workout.WorkoutType}\t" +
               $"Trainer: {trainerName}";
    }

    public static string GetDetailedStringRepresentation(this Workout workout)
    {
        var header = GetStringRepresentation(workout);

        if (workout.WorkoutExercises == null || !workout.WorkoutExercises.Any())
            return header + "\n    Exercises: none";

        var lines = workout.WorkoutExercises
            .OrderBy(we => we.Order)
            .Select(we =>
                $"    [{we.Order}] {we.Exercise?.Name ?? "unknown exercise"}");

        return header + "\nExercises:\n" + string.Join("\n", lines);
    }
}