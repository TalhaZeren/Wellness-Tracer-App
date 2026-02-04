using WellnessTracer.Domain.Entites;
 namespace WellnessTracer.Application.Interfaces;
    public interface IJwtService
    {
        string GenerateJwtToken(User user); // pruduce a JWT token for the given user.
        DateTime GetTokenExpiration(); // Calculate the expiration time
    }