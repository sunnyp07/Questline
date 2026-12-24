using GoblinMode.Data;
using GoblinMode.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[ApiController]
[Route("api/player")]
public class PlayerController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetPlayer()
    {
        var user = await context.Users.FirstOrDefaultAsync();

        if (user is null) return NotFound();

        var progress = Leveling.FromTotal(user.TotalExperience);

        return Ok(new
        {
            user.Id,
            user.Username,
            user.TotalExperience,
            progress.Level,
            progress.CurrentXp,
            progress.XpNeeded,
            progress.IsMaxLevel
        });
    }
}