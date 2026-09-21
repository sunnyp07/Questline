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
    public async Task<ActionResult<User>> GetPlayer()
    {
        var result = await context.Users.FirstOrDefaultAsync();

        return Ok(result);
    }
}
