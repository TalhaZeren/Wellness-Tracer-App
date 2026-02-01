using WellnessTracer.Domain.Common;

namespace WellnessTracer.Domain.Entites
{
    public class Sleep : BaseEntity
    {
        // foreign key for User
        public Guid UserId { get; set; }

        public DateTime BedTime { get; set; } // When the sleep started

        public DateTime WakeUpTime { get; set; } // When the sleep ended

        public int? QualityRating { get; set; } // Optional description of sleep quality
        public string? Notes { get; set; } // Optional notes about the sleep
        // Navigation Property
        public User User { get; set; } = null!; // Navigation property to the User entity

        // Business Logic Properties to show to user or use for UI

        public double TotalSleepHours
        {
            get
            {
                var duration = WakeUpTime - BedTime;

                if(duration.TotalHours < 0)
                {
                    duration = duration.Add(TimeSpan.FromDays(1));
                }
               return Math.Round(duration.TotalHours, 2);
            }

        }

        public string? QualityDescription => QualityRating switch
        {
            1 => "Very Bad",
            2 => "Bad",
            3 => "Average",             
            4 => "Good",
            5 => "Excellent",
            _ => "Unknown"
        };

        public bool IsHealtySleepDuration => TotalSleepHours >= 7 && TotalSleepHours <= 9;

    }
}