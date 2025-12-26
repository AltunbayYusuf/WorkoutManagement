using System.ComponentModel.DataAnnotations;

namespace UI_MVC.Models.Dto;

public class CreateTrainerDto
{
    [Required] [MinLength(2)] public string Name { get; set; }

    [Required] [EmailAddress] public string Email { get; set; }

    [Required] public DateTime BirthDate { get; set; }

    [Range(0, 50)] public int ExperienceYears { get; set; }

    [Range(0, 5)] public double Rating { get; set; }
    
    public string? PhoneNumber { get; set; }
}