namespace WellnessTracer.Application.DTOs.User
{
    public class UserDto
    {
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty; // It is already exist in the identity.
    public DateTime? DateOfBirth { get; set; } = DateTime.UtcNow;
    public string? Gender { get; set; }
    public decimal? Height { get; set; }
    public decimal? Weight { get; set; }
    public decimal? BMI { get; set; }
    public int? Age { get; set; }
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    }
}