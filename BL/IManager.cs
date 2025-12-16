using System.Collections.Generic;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.BL
{
    public interface IManager
    {
        //Basic reads
        Exercise GetExercise(int id);
        Workout GetWorkout(int id);

        IEnumerable<Exercise> GetAllExercises();
        IEnumerable<Workout> GetAllWorkouts();

        // Create
        Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType workoutType);
        Workout AddWorkout(string name, string description, double duration, WorkoutType workoutType);

        // Filters
        IEnumerable<Workout> GetWorkoutOfWorkoutType(WorkoutType workoutType);
        IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double duration);
        IEnumerable<Exercise> GetExerciseByRepetition(int repetition);

        // Sprint 4 — Eager loading
        IEnumerable<Workout> GetAllWorkoutsWithExercises();
        IEnumerable<Exercise> GetAllExercisesWithWorkouts();

        // Sprint 4 — Relationship management
        void AddExerciseToWorkout(int workoutId, int exerciseId, int order = 1);
        void RemoveExerciseFromWorkout(int workoutId, int exerciseId);
        IEnumerable<Exercise> GetExercisesOfWorkout(int workoutId);
        Workout GetWorkoutWithExercises(int id);
        
        // Sprint 6 - Trainers
        IEnumerable<Trainer> GetAllTrainers();
        Trainer AddTrainer(string name, string email, DateTime birthDate, int experienceYears, double rating);
        IEnumerable<Workout> GetWorkoutsOfExercise(int exerciseId);

        
    }
}