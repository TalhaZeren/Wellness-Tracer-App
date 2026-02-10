using Microsoft.AspNetCore.Identity;

namespace WellnessTracer.Domain.Entites
{
    public class User : IdentityUser<Guid>
    {
        /// <summary>
        /// Note : IdentityUser already contains properties for Id, UserName, Email, PasswordHash, etc. 
        /// So We don't need to redefine them here.
        /// </summary>
        /// 
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; } = DateTime.UtcNow; // Default value is set to the current date and time
        public string? Gender { get; set; }
        public decimal? Height { get; set; } // Height in centimeters
        public decimal? Weight { get; set; } // Weight in kilograms
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow; // Creation timestamp
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow; // Last updated timestamp
        public bool IsActive { get; set; } = true; // Indicates if the user is active

    
        // Navagation Properties(Relations will be write.).
        // All lists that Users use.
        public ICollection<WaterIntake> WaterIntakes { get; set; } = new List<WaterIntake>();
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public ICollection<Sleep> SleepRecords { get; set; } = new List<Sleep>();
        public ICollection<MoodEntry> MoodEntries { get; set; } = new List<MoodEntry>();
        public ICollection<Medication> Medications { get; set; } = new List<Medication>();
        public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();


        public decimal? BMI // there is a possbility that Height or Weight is null.
        {
            get
            {
                if(Height.HasValue && Weight.HasValue && Height.Value > 0)
                {
                    var HeightInMeters = Height.Value / 100;
                    return Math.Round(Weight.Value / (HeightInMeters * HeightInMeters), 2);
                }
                return null;
            }
        }

        public int? Age
        {
            get
            {
                if(!DateOfBirth.HasValue)
                {
                    return null;
                }
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Value.Year;
                
                if(DateOfBirth.Value.Date > today.AddYears(-age)) 
                {
                    age--;
                }
                return age;
            }
        }

        public User()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

    }

}