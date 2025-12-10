namespace WorkoutManagement.BL.Domain
{
    public class WorkoutExercise
    {
        public int WorkoutId { get; set; }
        public Workout Workout { get; set; }

        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; }

        
        public int OrderInWorkout { get; set; }
        public bool IsWarmup { get; set; }
    }
}