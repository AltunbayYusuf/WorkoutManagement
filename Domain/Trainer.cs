    namespace WorkoutManagement.BL.Domain;

    public class Trainer
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }         // datum
        public int ExperienceYears { get; set; }       // geheel getal
        public double Rating { get; set; } // kommagetal
        
        public string? PhoneNumber { get; set; }       // nullable string

        public int Id { get; set; }
        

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
            return $"{Name} (born {BirthDate:yyyy-MMM-dd}), " +
                   $"Experience: {ExperienceYears} years, " +
                   $"Rating: {Rating:F1}/5.0";
        }

    }