using WorkoutManagement.BL.Domain;

namespace WorkoutManagement.BL;

public interface IManager
{
    public Exercise GetExercise(int id);
    
    public Workout GetWorkout(int id);
    
    public IEnumerable<Exercise> GetAllExercises();

    public IEnumerable<Workout> GetAllWorkouts();
    
    public Exercise AddExercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType workoutType);
    
    public Workout AddWorkout(string name, string description, double duration, WorkoutType workoutType);
    
    public IEnumerable<Workout> GetWorkoutOfWorkoutType(WorkoutType workoutType);
    
    public IEnumerable<Workout> GetAllWorkoutsByNameOrDuration(string name, double duration);
    
    public IEnumerable<Exercise> GetExerciseByRepetition(int repetition);


}