using WellnessTracer.Domain.Common;

namespace WellnessTracer.Domain.Entites
{
    public class WaterIntake : BaseEntity
    {
        // foregin key for User
       public Guid UserId { get; set; }

       public int AmountInMilliliters { get; set; }

        // It shows when the water was consumed
        public DateTime ConsumedAt { get; set; } = DateTime.UtcNow;

        public string? Note { get; set; }

        public User User { get; set; } = null!;

        // Bussiness Logic Properties to show to user or use for UI

        public decimal AmountInLiters => AmountInMilliliters / 1000m;   
        public decimal glassesOfWater => AmountInMilliliters / 250m; // assuming one glass is 250 ml to show 
                                                                    // how many glasses of water consumed

    }
}