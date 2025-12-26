namespace UI_MVC.Models.Dto;

public class TrainerDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTime BirthDate { get; set; }
    public string? PhoneNumber { get; set; }
    public int ExperienceYears { get; set; }
    public double Rating { get; set; }
}
