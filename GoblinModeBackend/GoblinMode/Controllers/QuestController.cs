using GoblinMode.Data;
using GoblinMode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[ApiController]
[Route("api/quests")]
public class QuestController(AppDbContext context) : Controller
{
    [HttpGet("get-quests")]
    public async Task<ActionResult<List<Quest>>> GetQuests()
    {
        var result = await context.Quests.Include(q => q.User).ToListAsync();

        return Ok(result);
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetQuestById(int Id)
    {
        var result = await context.Quests.FindAsync(Id);

        return Ok(result);
    }

    [HttpPost("create-quest")]
    public async Task<IActionResult> CreateQuest(Quest incomingQuest)
    {
        var user = await context.Users.FirstOrDefaultAsync();

        var quest = new Quest()
        {
            UserId = user!.Id,
            Title = incomingQuest.Title,
            Description = incomingQuest.Description,
            ExperienceReward = incomingQuest.ExperienceReward,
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

    [HttpPost("complete-quest/{Id}")]
    public async Task<IActionResult> CompleteQuest(int Id)
    {
        var quest = await context.Quests.Include(q => q.User).Where(q => q.Id == Id).FirstOrDefaultAsync();

        if (quest == null)
        {
            return NotFound();
        }

        if (quest.Status == QuestStatus.Completed) return BadRequest("Quest is already completed.");

        quest.Status = QuestStatus.Completed;
        quest.CompletedAt = DateTime.UtcNow;

        quest.User!.TotalExperience += quest.ExperienceReward;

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
