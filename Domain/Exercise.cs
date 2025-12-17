using System.ComponentModel.DataAnnotations;


namespace WorkoutManagement.BL.Domain;

public class Exercise
{
    
    [Required]
    [MinLength(2)]
    public string Name { get; set; }          
    
    [Required]
    public int Sets { get; set; } // int
    
    [Required]
    public int Repetitions { get; set; }       
    
    [Range(1, 5)]
    public int? DifficultyLevel { get; set; }

    
    [Required]
    public WorkoutType WorkoutType { get; set; }
    
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
    
    public int Id { get; set; }

    public Exercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType workoutType)
    {
        Name = name;
        Sets = sets;
        Repetitions = repetitions;
        DifficultyLevel = difficultyLevel;
        WorkoutType = workoutType;

        WorkoutExercises = new List<WorkoutExercise>(); // NIEUW
    }

    public override string ToString()
    {
        string difficulty = DifficultyLevel.HasValue ? DifficultyLevel.ToString() : "N/A";
        return $"{Name} ({WorkoutType}) - Sets: {Sets}, Repetitions: {Repetitions}, Difficulty: {difficulty}";
    }
}