using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI.CA.Extensions;

public static class ExerciseExtensions
{
    public static string GetStringRepresentation(this Exercise exercise)
    {
        var difficulty = exercise.DifficultyLevel.HasValue
            ? exercise.DifficultyLevel.Value.ToString()
            : "unknown";

        return $"Title: {exercise.Name}\t" +
               $"Sets: {exercise.Sets}\t" +
               $"Reps: {exercise.Repetitions}\t" +
               $"Difficulty: {difficulty}\t" +
               $"Type: {exercise.WorkoutType}";
    }
}