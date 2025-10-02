namespace CA;

public class Exercise
{
    public string Title { get; set; }           // string
    public int Sets { get; set; }               // int
    public int Repetitions { get; set; }        // int
    public int? DifficultyLevel { get; set; }   // nullable int
    public WorkoutType Type { get; set; } // workout type
    
    public List<Workout> Workouts { get; set; }

    public Exercise(string title, int sets, int repetitions, int? difficultyLevel, WorkoutType type)
    {
        Title = title;
        Sets = sets;
        Repetitions = repetitions;
        DifficultyLevel = difficultyLevel;
        Type = type;
        Workouts = new List<Workout>();
    }
    // ToString methode
    public override string ToString()
    {
        string difficulty = DifficultyLevel.HasValue ? DifficultyLevel.ToString() : "N/A";
        return $"{Title} ({Type}) - Sets: {Sets}, Repetitions: {Repetitions}, Difficulty: {difficulty}";
    }
}