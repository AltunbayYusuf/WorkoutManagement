using System.ComponentModel.DataAnnotations;

namespace WorkoutManagement.BL.Domain;

public class Trainer
{
    public int Id { get; set; }

    [Required]
    [MinLength(2)]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public DateTime BirthDate { get; set; }

    [Range(0, 50)]
    public int ExperienceYears { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; }

    public string? PhoneNumber { get; set; }

    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();

    public Trainer(string name, string email, DateTime birthDate, int experienceYears, double rating)
    {
        Name = name;
        Email = email;
        BirthDate = birthDate;
        ExperienceYears = experienceYears;
        Rating = rating;
    }

    public override string ToString()
    {
        return $"{Name} ({Email}) – {ExperienceYears} years experience, Rating: {Rating}/5";
    }
}