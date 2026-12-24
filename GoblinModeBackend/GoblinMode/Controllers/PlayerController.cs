using GoblinMode.Data;
using GoblinMode.Extensions;
using GoblinMode.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[Authorize]
[ApiController]
[Route("api/player")]
public class PlayerController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPlayer()
    {
        var aspNetUseruserId = User.GetAspNetUserId();
        var aspNetUser = await context.Users.FirstOrDefaultAsync(u => u.Id == aspNetUseruserId);

        if (aspNetUser is null) return NotFound();

        var progress = Leveling.FromTotal(aspNetUser.TotalExperience);

        return Ok(new
        {
            aspNetUser.Id,
            Username = aspNetUser.UserName,
            aspNetUser.TotalExperience,
            progress.Level,
            progress.CurrentXp,
            progress.XpNeeded,
            progress.IsMaxLevel
        });
    }
}