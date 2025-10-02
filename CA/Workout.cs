namespace CA;

public class Workout
{
    public string Title { get; set; }
    public string Description { get; set; }
    public double Duration { get; set; }
    public WorkoutType Type { get; set; }
    
    public List<Exercise> Exercises { get; set; }
    
    public Workout(string title, string description, double duration, WorkoutType type)
    {
        Title = title;
        Description = description;
        Duration = duration;
        Type = type;
        Exercises = new List<Exercise>();
    }

    public override string ToString()
    {
        return $"{Title} [{Type}] - {Description} ({Duration}h)\n   Exercises:\n      {string.Join("\n      ", Exercises.Select(e => e.Title))}";
    }


 
}