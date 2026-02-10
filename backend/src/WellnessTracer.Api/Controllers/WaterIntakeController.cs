using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.VisualBasic;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using WellnessTracer.Application.DTOs.WaterIntake;
using WellnessTracer.Domain.Entites;
using WellnessTracer.Infrastructure.Persistence;

namespace WellnessTracer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WaterIntakeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<WaterIntakeController> _logger;
    public WaterIntakeController (AppDbContext context,ILogger<WaterIntakeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Take the user who currently use.
    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }

    // Get All the water record that the user has.
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetWaterIntakes()
    {
        try
        {
            var userId = GetCurrentUserId();

            var waters  = await _context.WaterIntakes
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.ConsumedAt)
            .Select(w => new WaterIntakeDto
            {
                Id = w.Id,
                UserId = w.UserId,
                AmountInMililiters = w.AmountInMilliliters,
                AmountInLiters = w.AmountInLiters,
                Glasses = w.glassesOfWater,
                ConsumedAt = w.ConsumedAt,
                Note = w.Note,
                CreatedAt = w.CreatedAt

            })
            .ToListAsync();
            return Ok(waters);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetWaterIntakes fonksiyonunda bir hata oluştu.");
            return StatusCode(500, new { message = "Su kayıtları alınırken bir hata oluştu. (GetMyWaterIntake())" });
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetWaterIntakeById(Guid id)
    {
        var userId = GetCurrentUserId();
        var water = await _context.WaterIntakes
        .Where(w=> w.Id == id && w.UserId == userId)
        .Select(w => new WaterIntakeDto
        {
            
            Id = w.Id,
            UserId = w.UserId,
            AmountInMililiters = w.AmountInMilliliters,
            AmountInLiters = w.AmountInLiters,
            Glasses = w.glassesOfWater,
            ConsumedAt = w.ConsumedAt,
            Note = w.Note,
            CreatedAt = w.CreatedAt
        })
        .FirstOrDefaultAsync();
        if(water == null) 
            {
                return NotFound(new { message = "Su kaydı bulunamadı."});
            }
            return Ok(water);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWaterIntake([FromBody] CreateWaterIntakeDto createWaterIntakeDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userId = GetCurrentUserId();
            var water = new WaterIntake       
            {
                UserId = userId,
                AmountInMilliliters = createWaterIntakeDto.AmountInMililiters,
                ConsumedAt = createWaterIntakeDto.ConsumedAt,
                Note = createWaterIntakeDto.Note   
                
            };
            _context.WaterIntakes.Add(water);
            await _context.SaveChangesAsync();
            

            var waterDto = new WaterIntakeDto
            {
                Id = water.Id,
                UserId = water.UserId,
                AmountInMililiters = water.AmountInMilliliters,
                AmountInLiters = water.AmountInLiters,
                Glasses = water.glassesOfWater,
                ConsumedAt = water.ConsumedAt,
                Note = water.Note,
                CreatedAt = water.CreatedAt
            };

            _logger.LogInformation("Yeni su kaydı oluşturuldu. {Id}", water.Id);
            return CreatedAtAction(
                nameof(GetWaterIntakes),
                new { id = water.Id },
                waterDto
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateWaterIntake fonksiyonunda bir hata oluştu.");
            return StatusCode(500, new { message = "Su kaydı oluşturulurken bir hata oluştu. (CreateWaterIntake())" });
        }
    }
    

    [HttpPut("{id}")]
    
    public async Task<IActionResult> UpdateWaterIntake(Guid id, [FromBody] UpdateWaterIntakeDto updateWaterIntakeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetCurrentUserId();
                var water = await _context.WaterIntakes.FirstOrDefaultAsync
                (w => w.Id == id && w.UserId == userId);
                if (water == null)
                {
                    return NotFound(new { message = "Su kaydı bulunamadı." });
                }
                if (updateWaterIntakeDto.AmountInMililiters != null)
                {
                    water.AmountInMilliliters = updateWaterIntakeDto.AmountInMililiters.Value;
                }
                if (updateWaterIntakeDto.ConsumedAt != null)
                {
                    water.ConsumedAt = updateWaterIntakeDto.ConsumedAt.Value;
                }
                if(updateWaterIntakeDto.Note != null)
                {
                    water.Note = updateWaterIntakeDto.Note;
                }

                await _context.SaveChangesAsync();

                var vaterDto = new WaterIntakeDto
                {
                    Id = water.Id,
                    UserId = water.UserId,
                    AmountInMililiters = water.AmountInMilliliters,
                    AmountInLiters = water.AmountInLiters,
                    Glasses = water.glassesOfWater,
                    ConsumedAt = water.ConsumedAt,
                    Note = water.Note,
                    CreatedAt = water.CreatedAt
                };

                _logger.LogInformation("Su kaydı güncellendi. {Id}", water.Id);
                return Ok(vaterDto);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateWaterIntake fonksiyonunda bir hata oluştu.");
                return StatusCode(500, new { message = "Su kaydı güncellenirken bir hata oluştu. (UpdateWaterIntake())" });
        }
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWaterIntake(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var water = await _context.WaterIntakes.FirstOrDefaultAsync
            (w => w.Id == id && w.UserId == userId);
            if (water == null)
            {
                return NotFound(new { message = "Su kaydı bulunamadı." });
            }
            _context.WaterIntakes.Remove(water);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Su kaydı silindi. {Id}", water.Id);
            return Ok(new { message = "Su kaydı başarıyla silindi." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteWaterIntake fonksiyonunda bir hata oluştu.");
            return StatusCode(500, new { message = "Su kaydı silinirken bir hata oluştu. (DeleteWaterIntake())" });
        }

    }

    [HttpGet("today")]
    [Authorize]
    public async Task<IActionResult> GetTodayWaterIntake()
    {

    try {
       var userId = GetCurrentUserId();
       var today = DateTime.UtcNow.Date; // Get the water intake records for today

       var waters = await _context.WaterIntakes
       .Where(w=> w.UserId == userId && w.ConsumedAt.Date == today)
       .OrderByDescending(w => w.ConsumedAt)
       .Select(w => new WaterIntakeDto
       {
           
              Id = w.Id,
              UserId = w.UserId,
              AmountInMililiters = w.AmountInMilliliters,
              AmountInLiters = w.AmountInLiters,
              Glasses = w.glassesOfWater,
              ConsumedAt = w.ConsumedAt,
              Note = w.Note,
              CreatedAt = w.CreatedAt
        })
        .ToListAsync();
        var totalMl = waters.Sum(w => w.AmountInMililiters);
        var totalLiters = totalMl / 1000m;

        return Ok(new
        {
            date = today,
            totalMl,
            totalLiters,
            totalGlasses = totalMl / 250m,
            count = waters.Count,
            records = waters
        });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetTodayWaterIntake fonksiyonunda bir hata oluştu.");
            return StatusCode(500, new { message = "Bugünün su kayıtları alınırken bir hata oluştu. (GetTodayWaterIntake())" });
        }
    }
}
