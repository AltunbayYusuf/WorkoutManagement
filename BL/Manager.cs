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

        public Exercise GetExercise(int id)
        {
            return _repository.ReadExercise(id);
        }

        public Workout GetWorkout(int id)
        {
            return _repository.ReadWorkout(id);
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
        
        public IEnumerable<Workout> GetWorkoutOfWorkoutType(WorkoutType workoutType)
        {
            return _repository.ReadWorkoutOfWorkoutType(workoutType);
        }

        public IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double duration)
        {
            return _repository.ReadAllWorkoutsByNameOrDuration(name, duration);
        }

        public IEnumerable<Exercise> GetExerciseByRepetition(int repetition)
        {
            return _repository.ReadExerciseByRepetition(repetition);
        }
        

        public IEnumerable<Workout> GetAllWorkoutsWithExercises()
        {
            return _repository.ReadAllWorkoutsWithExercises();
        }

        public IEnumerable<Exercise> GetAllExercisesWithWorkouts()
        {
            return _repository.ReadAllExercisesWithWorkouts();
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
            // 1. Haal alle WorkoutExercises van deze workout op
            var workoutExercises =
                _repository.ReadWorkoutExercisesOfWorkout(workoutId)
                    .OrderBy(we => we.Order)
                    .ToList();

            // 2. Zorg dat order binnen bereik valt
            if (order < 1)
                order = 1;

            if (order > workoutExercises.Count + 1)
                order = workoutExercises.Count + 1;

            // 3. Schuif alles met order >= opgegeven order
            foreach (var we in workoutExercises.Where(we => we.Order >= order))
            {
                we.Order++;
            }

            // 4. Voeg nieuwe koppeling toe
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
    }
}
