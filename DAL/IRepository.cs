using System.Collections.Generic;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL
{
    public interface IRepository
    {
        // Basic CRUD
        Exercise ReadExercise(int id);
        Workout ReadWorkout(int id);

        IEnumerable<Exercise> ReadAllExercises();
        IEnumerable<Workout> ReadAllWorkouts();

        void CreateExercise(Exercise exercise);
        void CreateWorkout(Workout workout);

        // Filters
        IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType);
        IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration);
        IEnumerable<Exercise> ReadExerciseByRepetition(int repetition);

        // Sprint 4 – Eager loading
        IEnumerable<Workout> ReadAllWorkoutsWithExercises();
        IEnumerable<Exercise> ReadAllExercisesWithWorkouts();

        // Sprint 4 – Relationship management
        void CreateWorkoutExercise(WorkoutExercise workoutExercise);
        void DeleteWorkoutExercise(int workoutId, int exerciseId);
        IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId);
        Workout ReadWorkoutWithExercises(int id);
        
        // Sprint 6 - Trainers
        IEnumerable<Trainer> ReadAllTrainers();
        void CreateTrainer(Trainer trainer);
        IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId);


    }
}