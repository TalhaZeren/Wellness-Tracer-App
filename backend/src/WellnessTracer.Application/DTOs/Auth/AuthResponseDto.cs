namespace WellnessTracer.Application.DTOs.User
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }

        public UserDto User { get; set; } = null!;

        public string Message { get; set; } = string.Empty; 
    }
}