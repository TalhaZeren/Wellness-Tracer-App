namespace WellnessTracer.Application.DTOs.WaterIntake
{
    // Water Comsuming will be recoreded with this DTO
    public class WaterIntakeDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }    
        public int AmountInMililiters { get; set; }
        public decimal AmountInLiters { get; set; }
        public decimal Glasses { get; set; }
        public DateTime ConsumedAt { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}