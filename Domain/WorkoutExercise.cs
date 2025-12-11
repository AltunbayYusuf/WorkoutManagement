namespace WorkoutManagement.BL.Domain;

public class WorkoutExercise
{
    // Composite Key: WorkoutId + ExerciseId

    public int WorkoutId { get; set; }
    public Workout Workout { get; set; }

    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; }

    public int Order { get; set; }   // bv. volgorde van oefening in de workout
}