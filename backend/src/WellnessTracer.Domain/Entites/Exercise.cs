using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WellnessTracer.Domain.Common;
using WellnessTracer.Domain.Enums;

namespace WellnessTracer.Domain.Entites
{
    public class Exercise : BaseEntity
    {
        // foreign key for User
        public Guid UserId { get; set; }
        public ExcerciseType Type{ get; set; }

        public string Title { get; set; } = string.Empty;

        public int DurationInMinutes { get; set; } // Duration of exercise in minutes

        public int? CaloriesBurned { get; set; } // Optional calories burned during the exercise

        public decimal DistanceInKilometers { get; set; } // Distance covered in kilometers (if applicable)

        public DateTime PerformAt { get; set; } // When the exercise was performed

        public int? IntensityLevel { get; set; } // Optional intensity level (e.g., 1-10 scale)


        // Navigation Propertiey

        public User User { get; set; } = null!; // Navigation property to the User entity

        // Bussinnes Logic to show to user or use for UI

        public void calculateCalories(decimal UserWeightKg)
        {
            
        if( !CaloriesBurned.HasValue )
            {
            // Simple formula to estimate calories burned based on MET values
            // MET values can vary based on exercise type and intensity
            var metValue = Type switch
            {
                ExcerciseType.Running => 9.8m,
                ExcerciseType.Cycling => 7.5m,
                ExcerciseType.Swimming => 8.0m,
                ExcerciseType.Walking => 3.5m,
                ExcerciseType.Yoga => 3.0m,
                ExcerciseType.Weightlifting => 6.0m,
                ExcerciseType.Pilates => 3.5m,
                _ => 4.0m
            };  
            // Calories burned formula: Calories = METs × weight in kg × duration in hours
            CaloriesBurned = (int)(metValue * UserWeightKg * (DurationInMinutes / 60m));
            }
        }
    }

    
}