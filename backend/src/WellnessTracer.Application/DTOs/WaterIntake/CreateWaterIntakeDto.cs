using System.ComponentModel.DataAnnotations;

namespace WellnessTracer.Application.DTOs.WaterIntake
{
    public class CreateWaterIntakeDto
    {   
        [Required(ErrorMessage ="Miktar zorunludur.")]
        [Range(1,10000,ErrorMessage ="Miktar 1 ile 10000 mililitre arasında olmalıdır.")]
        public int AmountInMililiters { get; set; } 

        public DateTime ConsumedAt { get; set; }   

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir")]
        public string? Note { get; set; }   
        
    }
}