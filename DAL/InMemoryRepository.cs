using System;
using System.Collections.Generic;
using System.Linq;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL
{
    public class InMemoryRepository : IRepository
    {
        private static readonly List<Workout> Workouts = new();
        private static readonly List<Exercise> Exercises = new();

        private static int _workoutIdCounter = 1;
        private static int _exerciseIdCounter = 1;

        static InMemoryRepository()
        {
            Seed();
        }

        private static void Seed()
        {
            // --- Exercises ---
            AddExercise(new Exercise("Dumbell Incline Chest Press", 3, 12, 5, WorkoutType.Push));
            AddExercise(new Exercise("Machine Chest Press", 3, 12, 2, WorkoutType.Push));
            AddExercise(new Exercise("Machine Chest Fly", 3, 12, 3, WorkoutType.Push));
            AddExercise(new Exercise("Barbell Bench Press", 3, 8, 4, WorkoutType.Push));
            AddExercise(new Exercise("Assisted Dips", 3, 8, 4, WorkoutType.Push));

            AddExercise(new Exercise("Lat Pulldown", 3, 12, 5, WorkoutType.Pull));
            AddExercise(new Exercise("Seated Cable Row", 3, 12, 3, WorkoutType.Pull));
            AddExercise(new Exercise("Back Extension", 2, 10, 2, WorkoutType.Pull));

            AddExercise(new Exercise("Leg Press", 3, 12, 2, WorkoutType.Legs));
            AddExercise(new Exercise("Leg Curl", 3, 12, 3, WorkoutType.Legs));
            AddExercise(new Exercise("Calf Raise", 2, 10, 2, WorkoutType.Legs));

            // --- Workouts ---
            AddWorkout(new Workout("Push Day Gym", "Gym machines + barbell focus", 2, WorkoutType.Push));
            AddWorkout(new Workout("Pull Day", "Full pull routine", 1.5, WorkoutType.Pull));
            AddWorkout(new Workout("Leg Day", "Leg day with long rests", 1.75, WorkoutType.Legs));
        }

        private static void AddWorkout(Workout workout)
        {
            workout.Id = _workoutIdCounter++;
            workout.WorkoutExercises = new List<WorkoutExercise>();
            Workouts.Add(workout);
        }

        private static void AddExercise(Exercise exercise)
        {
            exercise.Id = _exerciseIdCounter++;
            exercise.WorkoutExercises = new List<WorkoutExercise>();
            Exercises.Add(exercise);
        }


        // ---------------------------------------------------------
        // BASIC CRUD — Sprint 1-3
        // ---------------------------------------------------------

        public Exercise ReadExercise(int id)
        {
            return Exercises.FirstOrDefault(e => e.Id == id);
        }

        public Workout ReadWorkout(int id)
        {
            return Workouts.FirstOrDefault(w => w.Id == id);
        }

        public IEnumerable<Exercise> ReadAllExercises()
        {
            return Exercises;
        }

        public IEnumerable<Workout> ReadAllWorkouts()
        {
            return Workouts;
        }

        public void CreateExercise(Exercise exercise)
        {
            exercise.Id = _exerciseIdCounter++;
            exercise.WorkoutExercises = new List<WorkoutExercise>();
            Exercises.Add(exercise);
        }

        public void CreateWorkout(Workout workout)
        {
            workout.Id = _workoutIdCounter++;
            workout.WorkoutExercises = new List<WorkoutExercise>();
            Workouts.Add(workout);
        }

        public IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType)
        {
            return Workouts.Where(w => w.WorkoutType == workoutType);
        }

        public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration)
        {
            IEnumerable<Workout> result = Workouts;

            if (!string.IsNullOrWhiteSpace(name))
                result = result.Where(w => w.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

            if (duration > 0)
                result = result.Where(w => w.Duration == duration);

            return result;
        }

        public IEnumerable<Exercise> ReadExerciseByRepetition(int repetition)
        {
            return Exercises.Where(e => e.Repetitions == repetition);
        }


        // ---------------------------------------------------------
        // SPRINT 4 — EAGER LOADING METHODS
        // ---------------------------------------------------------

        public IEnumerable<Workout> ReadAllWorkoutsWithExercises()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Exercise> ReadAllExercisesWithWorkouts()
        {
            throw new NotImplementedException();
        }


        // ---------------------------------------------------------
        // SPRINT 4 — RELATIONSHIP MANAGEMENT
        // ---------------------------------------------------------

        public void CreateWorkoutExercise(WorkoutExercise workoutExercise)
        {
            throw new NotImplementedException();
        }

        public void DeleteWorkoutExercise(int workoutId, int exerciseId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId)
        {
            throw new NotImplementedException();
        }
        
        public Workout ReadWorkoutWithExercises(int id)
        {
            return Workouts.FirstOrDefault(w => w.Id == id);
        }
        
        public IEnumerable<Trainer> ReadAllTrainers()
        {
            throw new NotImplementedException();
        }

        public void CreateTrainer(Trainer trainer)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId)
        {
            throw new NotImplementedException();
        }


    }
}
