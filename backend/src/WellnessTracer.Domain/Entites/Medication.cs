using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using WellnessTracer.Domain.Common;

namespace WellnessTracer.Domain.Entites
{
    public class Medication : BaseEntity
    {
        
        public Guid UserId { get; set; } 

        public string Name { get; set; } = null!; // the name of the medication that is being taken.

        public string Dosage { get; set; } = string.Empty; // the dosage of the medication as mg or number.

        // how often the medication is taken.
        public string Frequency { get; set; } = string.Empty; // We navigate this property into Reminder.cs

        public TimeSpan? TimeOfDay { get; set; } // We navigate this property into Reminder.cs

        public DateTime StartDate { get; set; } // when the medication regimen started.
        public DateTime? EndDate { get; set; } 
        // to indicate if the medication is currently being taken.
        public bool IsActive { get; set; } 
        public bool IsPrescribed { get; set; } 
        public string? Purpose { get; set; } // the reason for taking the medication.
        public string? SideEffects { get; set; } // Optional We can describe.
        // Navigation Property
        public User User { get; set; } = null!; 

        public int DaysInUse
        {
            get
            {
                var endDate = EndDate ?? DateTime.UtcNow;
                return (endDate - StartDate).Days;
            }
        }
        public bool IsCurrentlyInUse => IsActive && (!EndDate.HasValue || EndDate > DateTime.UtcNow);
        // That means that If medication is active. this property will be returned as true or EndDate is much more than DateTiöe.UtcNow.
    }



}