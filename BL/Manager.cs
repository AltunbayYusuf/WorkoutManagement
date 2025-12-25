using System.ComponentModel.DataAnnotations;
using WorkoutManagement.BL.Domain;
using WorkoutManagement.DAL;

namespace WorkoutManagement.BL
{
    public class Manager : IManager
    {
        private readonly IRepository _repository;

        public Manager(IRepository repository)
        {
            _repository = repository;
        }
        
        public IEnumerable<Exercise> GetAllExercises()
        {
            return _repository.ReadAllExercises();
        }

        public IEnumerable<Workout> GetAllWorkouts()
        {
            return _repository.ReadAllWorkouts();
        }

        public IEnumerable<Trainer> GetAllTrainers()
        {
            return _repository.ReadAllTrainers();
        }
        

        public Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType type)
        {
            var exercise = new Exercise(name, sets, repetitions, difficultyLevel, type);

            var context = new ValidationContext(exercise);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(exercise, context, results, true))
                throw new ValidationException(string.Join("\n", results.Select(r => r.ErrorMessage)));

            _repository.CreateExercise(exercise);
            return exercise;
        }

        public Workout AddWorkout(string name, string description, double duration, WorkoutType type)
        {
            var workout = new Workout(name, description, duration, type);

            var context = new ValidationContext(workout);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(workout, context, results, true))
                throw new ValidationException(string.Join("\n", results.Select(r => r.ErrorMessage)));

            _repository.CreateWorkout(workout);
            return workout;
        }

        public Trainer AddTrainer(string name, string email, DateTime birthDate, int experienceYears, double rating)
        {
            var trainer = new Trainer(name, email, birthDate, experienceYears, rating);

            var context = new ValidationContext(trainer);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(trainer, context, results, true))
                throw new ValidationException(string.Join("\n", results.Select(r => r.ErrorMessage)));

            _repository.CreateTrainer(trainer);
            return trainer;
        }
        
        

        public IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double duration)
        {
            return _repository.ReadAllWorkoutsByNameOrDuration(name, duration);
        }

        
        

        public IEnumerable<Workout> GetAllWorkoutsWithExercises()
        {
            return _repository.ReadAllWorkoutsWithExercises();
        }

        public Workout GetWorkoutWithExercises(int id)
        {
            return _repository.ReadWorkoutWithExercises(id);
        }

        public IEnumerable<Workout> GetWorkoutsOfExercise(int exerciseId)
        {
            return _repository.ReadWorkoutsOfExercise(exerciseId);
        }
        

        public void AddExerciseToWorkout(int workoutId, int exerciseId, int order = 1)
        {
            var workoutExercises = _repository
                .ReadWorkoutExercisesOfWorkout(workoutId)
                .ToList();

            if (workoutExercises.Any(we => we.ExerciseId == exerciseId))
            {
                throw new InvalidOperationException(
                    "This exercise is already part of the selected workout."
                );
            }

            if (order < 1)
                order = 1;

            if (order > workoutExercises.Count + 1)
                order = workoutExercises.Count + 1;

            foreach (var we in workoutExercises.Where(we => we.Order >= order))
            {
                we.Order++;
            }

            var newWorkoutExercise = new WorkoutExercise
            {
                WorkoutId = workoutId,
                ExerciseId = exerciseId,
                Order = order
            };

            _repository.CreateWorkoutExercise(newWorkoutExercise);
        }




        public void RemoveExerciseFromWorkout(int workoutId, int exerciseId)
        {
            _repository.DeleteWorkoutExercise(workoutId, exerciseId);
        }

        public IEnumerable<Exercise> GetExercisesOfWorkout(int workoutId)
        {
            return _repository.ReadExercisesOfWorkout(workoutId);
        }
        public Exercise GetExerciseWithWorkouts(int id)
        {
            return _repository.ReadExerciseWithWorkouts(id);
        }

    }
}
