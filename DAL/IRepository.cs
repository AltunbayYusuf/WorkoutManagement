using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL
{
    public interface IRepository
    {
        Exercise ReadExercise(int id);
        Workout ReadWorkout(int id);

        IEnumerable<Exercise> ReadAllExercises();
        IEnumerable<Workout> ReadAllWorkouts();

        void CreateExercise(Exercise exercise);
        void CreateWorkout(Workout workout);

        IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType);
        IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration);
        IEnumerable<Exercise> ReadExerciseByRepetition(int repetition);

        IEnumerable<Workout> ReadAllWorkoutsWithExercises();
        IEnumerable<Exercise> ReadAllExercisesWithWorkouts();

        void CreateWorkoutExercise(WorkoutExercise workoutExercise);
        void DeleteWorkoutExercise(int workoutId, int exerciseId);
        IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId);
        Workout ReadWorkoutWithExercises(int id);
        
        IEnumerable<Trainer> ReadAllTrainers();
        void CreateTrainer(Trainer trainer);
        IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId);
        IEnumerable<WorkoutExercise> ReadWorkoutExercisesOfWorkout(int workoutId);



    }
}