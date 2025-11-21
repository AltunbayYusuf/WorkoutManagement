using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.DAL;

public interface IRepository
{
    public Exercise ReadExercise(int id);
    
    public Workout ReadWorkout(int id);
    
    public IEnumerable<Exercise> ReadAllExercises();
    
    public IEnumerable<Workout> ReadAllWorkouts();
    
    public void CreateExercise(Exercise exercise);
    
    public void CreateWorkout(Workout workout);

    public IEnumerable<Workout> ReadWorkoutOfWorkoutType(WorkoutType workoutType);
    
    public IEnumerable<Workout> ReadAllWorkoutsByNameOrDuration(string name, double duration);
    
    public IEnumerable<Exercise> ReadExerciseByRepetition(int repetition);
}