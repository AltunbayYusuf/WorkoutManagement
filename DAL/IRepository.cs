using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL
{
    public interface IRepository
    {
        IEnumerable<Exercise> ReadAllExercises();
        IEnumerable<Workout> ReadAllWorkouts();

        void CreateExercise(Exercise exercise);
        void CreateWorkout(Workout workout);

        IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double? duration);
        
        IEnumerable<Workout> ReadAllWorkoutsWithExercises();

        void CreateWorkoutExercise(WorkoutExercise workoutExercise);
        void DeleteWorkoutExercise(int workoutId, int exerciseId);
        IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId);
        Workout ReadWorkoutWithExercises(int id);

        IEnumerable<Trainer> ReadAllTrainers();
        void CreateTrainer(Trainer trainer);
        IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId);
        IEnumerable<WorkoutExercise> ReadWorkoutExercisesOfWorkout(int workoutId);
        Exercise ReadExerciseWithWorkouts(int id);
        bool WorkoutExists(int workoutId);
        bool ExerciseExists(int exerciseId);
        bool WorkoutExerciseExists(int workoutId, int exerciseId);
        int GetNextWorkoutExerciseOrder(int workoutId);

    }
}