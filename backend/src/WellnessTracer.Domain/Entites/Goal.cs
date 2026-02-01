using WellnessTracer.Domain.Common;


namespace WellnessTracer.Domain.Entites
{
    public class Goal : BaseEntity
    {
        public Guid UserId { get; set; } 
        public string Title { get; set; } = string.Empty; // title of Goal
        // Description of Goal.
        public string? Description { get; set; } 
        public string GoalType { get; set; } = string.Empty;
        public decimal TargetValue { get; set; }
        public string Unit { get; set; } = string.Empty; // how many times is being done.
        public decimal CurrentProgress { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime TargetDate { get; set; }
        public bool IsCompleted { get; set; }  // When related goal is completed, This property returns true.
        public DateTime? CompletedAt { get; set; } // Completion timestamp
        public bool IsActive { get; set; } // Indicates if the goal is active
        public User User { get; set; } = null!;

        public decimal ProgressPercentage
        {
            get
            {
                if(TargetValue == 0)
                {
                    return 0;
                }
                var percenteage = (CurrentProgress / TargetValue) * 100;
                return Math.Min(Math.Round(percenteage,1), 100);
            }
        }

    public int DaysRemaining
        {
            get
            {
                var days = (TargetDate.Date - DateTime.UtcNow.Date).Days;
                return Math.Max(days, 0);
            }
        }
    public bool Overdue => DateTime.UtcNow.Date > TargetDate.Date && !IsCompleted;
 
    public decimal DailyRequiredProgress
        {
            get
            {
                if(DaysRemaining == 0)
                {
                    return 0;
                }
                var remaining = TargetValue - CurrentProgress;
                return Math.Max(Math.Round(remaining / DaysRemaining, 2), 0);
            }

        }
        public void UpdateProgress(decimal newProgress)
        {
            CurrentProgress = newProgress;

            if(CurrentProgress >= TargetValue)
            {
                IsCompleted = true;
                CompletedAt = DateTime.UtcNow;
            }
        }
        public void MarkAsCompleted()
        {
            IsCompleted = true;
            CompletedAt = DateTime.UtcNow;
            CurrentProgress = TargetValue;
        }
    }
}