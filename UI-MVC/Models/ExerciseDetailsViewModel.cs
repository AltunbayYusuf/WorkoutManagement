using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.UI_MVC.Models
{
    public class ExerciseDetailsViewModel
    {
        public Exercise Exercise { get; set; }
        public IEnumerable<Workout> WorkoutsContainingExercise { get; set; }
        public IEnumerable<Workout> AllWorkouts { get; set; }

        public int SelectedWorkoutId { get; set; }
        public int Order { get; set; } = 1;
    }
}