using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WorkoutManagement.BL.Domain;

public class Exercise
{
    
    [Required]
    [MinLength(2)]
    public string Name { get; set; }           // string
    
    [Required]
    public int Sets { get; set; } // int
    
    [Required]
    public int Repetitions { get; set; }        // int
    
    [Required]
    public int? DifficultyLevel { get; set; }   // nullable int
    
    [Required]
    public WorkoutType WorkoutType { get; set; } // workout type
    
    [NotMapped]
    public List<Workout> Workouts { get; set; }
    
    public int Id { get; set; }

    public Exercise(string name, int sets, int repetitions, int? difficultyLevel, WorkoutType workoutType)
    {
        Name = name;
        Sets = sets;
        Repetitions = repetitions;
        DifficultyLevel = difficultyLevel;
        WorkoutType = workoutType;
        Workouts = new List<Workout>();
    }
    // ToString methode
    public override string ToString()
    {
        string difficulty = DifficultyLevel.HasValue ? DifficultyLevel.ToString() : "N/A";
        return $"{Name} ({WorkoutType}) - Sets: {Sets}, Repetitions: {Repetitions}, Difficulty: {difficulty}";
    }
}