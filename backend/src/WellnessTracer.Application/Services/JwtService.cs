using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WellnessTracer.Application.Interfaces;
using WellnessTracer.Domain.Entites;


namespace WellnessTracer.Application.Services
{
    // The service of Producing JWT tokens for authenticated users. 
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expirationMinutes;
        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration; 

            // Get the JWT settings from configuration
            _secretKey = _configuration["Jwt:Key"] ?? 
                throw new InvalidOperationException("JWT Key is not found.");
            _issuer = _configuration["Jwt:Issuer"] ??
                throw new InvalidOperationException("JWT Issuer is not found.");
            _audience = _configuration["Jwt:Audience"] ??
                throw new InvalidOperationException("JWT Audience is not found.");
            _expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60"); // Default to 60 minutes if not specified
        }

        public string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
               new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
               new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
               new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
               new Claim(ClaimTypes.GivenName, user.FirstName),
               new Claim(ClaimTypes.Surname, user.LastName),
               new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Token ID
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            
            // Token Creating.
            var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
            signingCredentials: credentials
        );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public DateTime GetTokenExpiration()
        {
          return DateTime.UtcNow.AddMinutes(_expirationMinutes);
        }
       
    }
}