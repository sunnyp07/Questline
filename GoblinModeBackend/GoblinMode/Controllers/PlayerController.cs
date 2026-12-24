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
        var userId = User.GetUserId();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return NotFound();

        var progress = Leveling.FromTotal(user.TotalExperience);

        return Ok(new
        {
            user.Id,
            Username = user.UserName,
            user.TotalExperience,
            progress.Level,
            progress.CurrentXp,
            progress.XpNeeded,
            progress.IsMaxLevel
        });
    }
}