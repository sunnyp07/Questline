using GoblinMode.Data;
using GoblinMode.Models;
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
        var user = await context.Users
            .Include(u => u.Quests)
            .FirstOrDefaultAsync();

        if (user is null)
        {
            return NotFound();
        }

        return Ok(user);
    }
}
