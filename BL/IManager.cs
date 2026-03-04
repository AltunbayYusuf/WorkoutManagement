using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.BL
{
    public interface IManager
    {
        IEnumerable<Exercise> GetAllExercises();
        IEnumerable<Workout> GetAllWorkouts();

        Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType workoutType);
        Workout AddWorkout(string name, string description, double duration, WorkoutType workoutType);
        Workout AddWorkout(string name, string description, double duration, WorkoutType workoutType, string? managerUserId);

        IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double? duration);

        IEnumerable<Workout> GetAllWorkoutsWithExercises();

        void AddExerciseToWorkout(int workoutId, int exerciseId);
        void RemoveExerciseFromWorkout(int workoutId, int exerciseId);
        IEnumerable<Exercise> GetExercisesOfWorkout(int workoutId);
        Workout GetWorkoutWithExercises(int id);

        IEnumerable<Trainer> GetAllTrainers();

        Trainer AddTrainer(string name, string email, DateTime birthDate,int experienceYears, double rating, string? phoneNumber);

        IEnumerable<Workout> GetWorkoutsOfExercise(int exerciseId);
        Exercise GetExerciseWithWorkouts(int id);
    }
}