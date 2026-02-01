using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WellnessTracer.Domain.Common;
using WellnessTracer.Domain.Enums;

namespace WellnessTracer.Domain.Entites
{
    public class MoodEntry : BaseEntity
    {
       public Guid UserId { get; set; }
       public MoodType Mood { get; set; }
       public DateTime RecordedAt { get; set; }
       public string? Notes { get; set; }   
       public int? EnergyLevel { get; set; } 
       public int? StressLevel { get; set; } 
       public string? Triggers => StressLevel.HasValue && StressLevel > 5 ? "High Stress" : "Low Stress";

       // ---------- Navigation Property ----------
       public User User { get; set; } = null!;
       public string MoodEmoji => Mood switch
       {
           MoodType.VeryBad => "😢",
           MoodType.Bad => "😞",
           MoodType.Neutral => "😐",
           MoodType.Good => "🙂",
           MoodType.VeryGood => "😊",
           _ => "❓"
       };

        public List<string> TriggerList
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Triggers)){
                   return new List<string>(); 
                }
                return Triggers
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToList();
            }
        }
        
        public double? WellnessScore
        {
            get
            {
                if (!EnergyLevel.HasValue || !StressLevel.HasValue)
                {
                    return null;
                }
                var moodScore = (int)Mood;
                var normalizedMood = moodScore * 2;
                var score = (normalizedMood + EnergyLevel.Value - (10 - StressLevel.Value)) / 3.0;
                return Math.Round(score, 1);
            }
        }

    }
}

