using GoblinMode.Data;
using GoblinMode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[ApiController]
[Route("api/quests")]
public class QuestController(AppDbContext context) : Controller
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetQuestById(int Id)
    {
        var result = await context.Quests.FindAsync(Id);

        return Ok(result);
    }

    [HttpGet("get-quests")]
    public async Task<ActionResult<List<Quest>>> GetQuests()
    {
        var result = await context.Quests.ToListAsync();

        return Ok(result);
    }

    [HttpPost("create-test-user")]
    public async Task<IActionResult> CreateTestUser()
    {
        var user = new User()
        {
            Username = "TestUser",
        };

        await context.AddAsync(user);

        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("create-test-quest")]
    public async Task<IActionResult> CreateTestQuest()
    {
        var quest = new Quest()
        { 
            Id = 1,
            UserId = 1,
            Title = "Test Quest",
            Description = "This is a test quest.",
            ExperienceReward = 100,
            Status = QuestStatus.Pending,
            CreatedAt = DateTime.UtcNow,
        };

        await context.AddAsync(quest);

        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateQuest(int Id, Quest incomingQuest)
    {

        var result = await context.Quests.FindAsync(Id);

        if (result == null)
        {
            return NotFound();
        }

        result.Title = incomingQuest.Title;
        result.Description = incomingQuest.Description;
        result.ExperienceReward = incomingQuest.ExperienceReward;
        result.Status = incomingQuest.Status;
        result.CompletedAt = incomingQuest.CompletedAt;

        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteQuest(int Id)
    {
        var result = await context.Quests.FindAsync(Id);

        if (result == null)
        {
            return NotFound();
        }

        context.Quests.Remove(result);

        await context.SaveChangesAsync();

        return Ok();
    }
}
