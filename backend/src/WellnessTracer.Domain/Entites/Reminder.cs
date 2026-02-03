using System.Reflection.Metadata.Ecma335;
using WellnessTracer.Domain.Common; 
using WellnessTracer.Domain.Enums;

namespace WellnessTracer.Domain.Entites
{
    public class Reminder : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string ReminderType { get; set; }  = string.Empty;
        public TimeSpan Time { get; set; }
        public ReminderFrequency Frequency { get; set; }
        public string? WeekDays { get; set; } // Days will be stored as comma seperated values for weekly frequency.
        public bool IsActive { get; set; } // enable us to understand this is active or not.

        // To track when the last notification was sent. Thus users are able to understand when they were last notified.
        public DateTime LastNotifiedAt { get; set; } 
        public DateTime NextNotificationAt { get; set; }
        public Guid? MedicationId { get; set; } // For foreign key relationship with Medication entity.

        public bool IsPlaySound { get; set; } // to understand whether sound is enabled for this reminder or not.
        public bool IsVibrate { get; set; } // to understand whether vibration is enabled for this reminder or not.

        // Navigation Property ( Relationships)

        public User User { get; set; } = null!;      
        public Medication? Medication { get; set; } // Frequency, TimeofDay etc. that we can extend.

        // Return the days of week
        public List<DayOfWeek> WeekDaysList
        {
            get
            {
               if (string.IsNullOrWhiteSpace(WeekDays)){
                   return new List<DayOfWeek>(); 
               }
                return WeekDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(day => Enum.Parse<DayOfWeek>(day.Trim()))
                .ToList();

            }
        }

        public bool ShouldNotifyToday
        {
            get
        {
            if (!IsActive) return false;

            return Frequency switch
            {
                ReminderFrequency.Daily => true,
                ReminderFrequency.Weekly => WeekDaysList.Contains(DateTime.UtcNow.DayOfWeek),
                ReminderFrequency.Once => NextNotificationAt.Date == DateTime.UtcNow.Date,
                _ => false
            };
        }
        }
        // Functions 
       
        // If the time that activity need to be done, we calculate the next notification time.
        public void CalculateNextNotification()
        {
            var now = DateTime.UtcNow;
            var today = now.Date;
            var notificationTime = today.Add(Time);

             if (notificationTime <= now)
            {
                notificationTime = notificationTime.AddDays(1);

            } 
            NextNotificationAt = Frequency switch
            {
                ReminderFrequency.Once => notificationTime,
                ReminderFrequency.Daily => notificationTime,
                ReminderFrequency.Weekly => GetNextWeeklyNotification(notificationTime),
                ReminderFrequency.Monthly => notificationTime.AddMonths(1),
                _=> notificationTime,
            };
        }
        public DateTime GetNextWeeklyNotification(DateTime baseTime)
        {
            var weekDays = WeekDaysList;
            if(!weekDays.Any())
            {
                return baseTime;
            }
        var current = baseTime;
        
        for(int i =0; i < 7; i++)
            {
                if (weekDays.Contains(current.DayOfWeek))
                {
                    return current;
                }
                current = current.AddDays(1);

            }
            return baseTime;
        }
        public void MarkedAsNotified()
        {
         LastNotifiedAt = DateTime.UtcNow;
          // We need to check if this notificaiton is once type.
         if(Frequency == ReminderFrequency.Once)
        {
            IsActive = false;
        }
        else
        {
            CalculateNextNotification(); // Or We try to find the the next notification time.
        }
        }
    }
}