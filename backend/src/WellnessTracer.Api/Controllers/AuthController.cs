using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WellnessTracer.Application.DTOs.Auth;
using WellnessTracer.Application.DTOs.User;
using WellnessTracer.Application.Interfaces;
using WellnessTracer.Domain.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace WellnessTracer.Application.Controllers;

// Register and login and logout controllers are written here

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, IJwtService jwtService, ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _logger = logger;
    }

    // Register a new user
    [HttpPost("register")]
    [AllowAnonymous] 
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);  
            if (existingUser != null)
            {
                return BadRequest(new { message = "Kayıt yapmak istediğiniz mail adresi kullanılıyor." });
            }
            var existingUserName = await _userManager.FindByNameAsync(registerDto.Username);
            if (existingUserName != null)
            {
                return BadRequest(new { message = "Kayıt yapmak istediğiniz kullanıcı adı kullanılıyor." });
            }

            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.Username,
                DateOfBirth = registerDto.DateofBirth,
                Gender = registerDto.Gender,
                EmailConfirmed = false // Notification will be sent to user to confirm email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { message = "Kullanıcı oluşturulamadı.", errors });
            }
            // Token Creating
            var token = _jwtService.GenerateJwtToken(user);
            var expiration = _jwtService.GetTokenExpiration();


            // Create a response 
            var response = new AuthResponseDto
            {
                Token = token,
                Expiration = expiration,
                User = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    UserName = user.UserName,
                    DateOfBirth = user.DateOfBirth,
                    Gender = user.Gender,
                    Height = user.Height,
                    Weight = user.Weight,
                    BMI = user.BMI,
                    Age = user.Age,
                    CreatedAt = user.CreatedAt,
                },
                Message = "Kullanıcı başarıyla oluşturuldu."
            };
            _logger.LogInformation("Yeni kullanıcı kaydedildi: {Email}", user.Email);

            return Ok(response);
        }
            catch(Exception ex)
        {
            _logger.LogError(ex, "Register Error");
            return StatusCode(500, new { message = "An error has been caused when registering the user."});
        }
    }

[HttpPost("login")]
[AllowAnonymous]   
public async Task<IActionResult> Login ([FromBody]LoginDto loginDto)
    {
        try
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if(user == null)
            {
                return Unauthorized(new { message = "Geçersiz e-posta veya şifre." });
            }
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                loginDto.Password,
                lockoutOnFailure: true // After trying 5 times, the account will be locked
                );

            if (!result.Succeeded)
            {
                if(result.IsLockedOut)
                {
                    return StatusCode(423, new {message = "Çok fazla giriş denemesi yaptınız. Lütfen bekleyiniz."});
                }
                return Unauthorized(new { message = "Geçersiz e-posta veya şifre." });
            }
            var token = _jwtService.GenerateJwtToken(user);
            var expiration = _jwtService.GetTokenExpiration();

            var response = new AuthResponseDto
            {
                Token = token,
                Expiration = expiration,
                User = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = user.FirstName + " " + user.LastName,
                    Email = user.Email!,
                    UserName = user.UserName!,
                    DateOfBirth = user.DateOfBirth,
                    Gender = user.Gender,
                    Height = user.Height,
                    Weight = user.Weight,
                    BMI = user.BMI, 
                    Age = user.Age,
                    CreatedAt = user.CreatedAt,
                },
                Message = "Giriş başarılı."
            };
            _logger.LogInformation("Kullanıcı giriş yaptı : {Email}",user.Email);
            return Ok(response);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"Login Hatası");
            return StatusCode(500,new{message = "Giriş yapılırken bir hata oluştu."});
        }       
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            // get the user Id from the token
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if(string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı."});
            }
                // Bring user the from the database
                var user = await _userManager.FindByIdAsync(userId);
                if(user == null)
                    {
                        return NotFound(new {message = "Kullanici bulunamadi."});
                    } 
        
            var userDto = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FirstName + " " + user.LastName,
                Email = user.Email!,
                UserName = user.UserName!,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Height = user.Height,
                Weight = user.Weight,
                BMI = user.BMI,
                Age = user.Age,
                CreatedAt = user.CreatedAt    
                
            };
            return Ok(userDto);
        }   
        catch(Exception ex)
        {
            _logger.LogError(ex, "GetCurrentUser Hatası");
            return StatusCode(500, new { message = "Kullanıcı bilgileri alınırken bir hata oluştu." });
        }
    }
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("Kullanıcı çıkış yaptı: {UserId}", userId);
        return Ok(new { message = "Çıkış başarılı." });
    }  
}



