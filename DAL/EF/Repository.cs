using Microsoft.EntityFrameworkCore;
using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL.EF
{
    public class Repository : IRepository
    {
        private readonly WorkoutDbContext _context;

        public Repository(WorkoutDbContext context)
        {
            _context = context;
        }

        public void CreateExercise(Exercise exercise)
        {
            _context.Exercises.Add(exercise);
            _context.SaveChanges();
        }

        public void CreateWorkout(Workout workout)
        {
            _context.Workouts.Add(workout);
            _context.SaveChanges();
        }

        public Exercise ReadExercise(int id)
        {
            return _context.Exercises
                .AsNoTracking()
                .FirstOrDefault(e => e.Id == id);
        }

        public Workout ReadWorkout(int id)
        {
            return _context.Workouts
                .AsNoTracking()
                .FirstOrDefault(w => w.Id == id);
        }

        public IEnumerable<Exercise> ReadAllExercises()
        {
            return _context.Exercises
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<Workout> ReadAllWorkouts()
        {
            return _context.Workouts
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType)
        {
            return _context.Workouts
                .AsNoTracking()
                .Where(w => w.WorkoutType == workoutType)
                .ToList();
        }

        public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration)
        {
            IQueryable<Workout> q = _context.Workouts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                string n = name.Trim().ToLower();
                q = q.Where(w => w.Name.ToLower().Contains(n));
            }

            if (duration > 0)
            {
                q = q.Where(w => w.Duration == duration);
            }

            return q.ToList();
        }




        public IEnumerable<Exercise> ReadExerciseByRepetition(int repetition)
        {
            return _context.Exercises
                .AsNoTracking()
                .Where(e => e.Repetitions == repetition)
                .ToList();
        }
        

        public IEnumerable<Workout> ReadAllWorkoutsWithExercises()
        {
            return _context.Workouts
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .AsNoTracking()
                .ToList();
        }

        public IEnumerable<Exercise> ReadAllExercisesWithWorkouts()
        {
            return _context.Exercises
                .Include(e => e.WorkoutExercises)
                    .ThenInclude(we => we.Workout)
                .AsNoTracking()
                .ToList();
        }
        

        public void CreateWorkoutExercise(WorkoutExercise workoutExercise)
        {
            _context.WorkoutExercises.Add(workoutExercise);
            _context.SaveChanges();
        }

        public void DeleteWorkoutExercise(int workoutId, int exerciseId)
        {
            var link = _context.WorkoutExercises
                .FirstOrDefault(we => we.WorkoutId == workoutId && we.ExerciseId == exerciseId);

            if (link != null)
            {
                _context.WorkoutExercises.Remove(link);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Exercise> ReadExercisesOfWorkout(int workoutId)
        {
            return _context.WorkoutExercises
                .Where(we => we.WorkoutId == workoutId)
                .Include(we => we.Exercise)
                .Select(we => we.Exercise)
                .AsNoTracking()
                .ToList();
        }
        public Workout ReadWorkoutWithExercises(int id)
        {
            return _context.Workouts
                .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
                .AsNoTracking()
                .FirstOrDefault(w => w.Id == id);
        }
        
        public IEnumerable<Workout> ReadWorkoutsOfExercise(int exerciseId)
        {
            return _context.WorkoutExercises
                .Where(we => we.ExerciseId == exerciseId)
                .Include(we => we.Workout)
                .Select(we => we.Workout)
                .AsNoTracking()
                .ToList();
        }
        
        public IEnumerable<Trainer> ReadAllTrainers()
        {
            return _context.Trainers.AsNoTracking().ToList();
        }

        public void CreateTrainer(Trainer trainer)
        {
            _context.Trainers.Add(trainer);
            _context.SaveChanges();
        }
        public IEnumerable<WorkoutExercise> ReadWorkoutExercisesOfWorkout(int workoutId)
        {
            return _context.WorkoutExercises
                .Where(we => we.WorkoutId == workoutId)
                .ToList();
        }
        
        public Exercise ReadExerciseWithWorkouts(int id)
        {
            return _context.Exercises
                .Include(e => e.WorkoutExercises)
                .ThenInclude(we => we.Workout)
                .AsNoTracking()
                .FirstOrDefault(e => e.Id == id);
        }




    }
}
