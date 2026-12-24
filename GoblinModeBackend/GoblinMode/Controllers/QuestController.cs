using GoblinMode.Data;
using GoblinMode.DTOs.Quests;
using GoblinMode.Models;
using GoblinMode.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[ApiController]
[Route("api/quests")]
public class QuestController(AppDbContext context, QuestService questService) : Controller
{
    [HttpGet("get-quests")]
    public async Task<ActionResult<List<Quest>>> GetQuests()
    {
        var result = await context.Quests.Include(q => q.User).ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetQuest(int id)
    {
        var quest = await context.Quests.FindAsync(id);

        if (quest == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            quest.Id,
            quest.UserId,
            quest.Title,
            quest.Description,
            quest.ExperienceReward,
            quest.Status,
            quest.CreatedAt,
            quest.CompletedAt
        });
    }

    [HttpPost("create-quest")]
    public async Task<IActionResult> CreateQuest(CreateQuestRequest incomingQuest)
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

        return Ok(quest);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuest(
        int id,
        UpdateQuestRequest incomingQuest)
    {
        var quest = await context.Quests.FindAsync(id);

        if (quest == null)
        {
            return NotFound();
        }

        if (quest.Status == QuestStatus.Completed)
        {
            return BadRequest("Completed quests cannot be edited.");
        }

        quest.Title = incomingQuest.Title;
        quest.Description = incomingQuest.Description;
        quest.ExperienceReward = incomingQuest.ExperienceReward;

        await context.SaveChangesAsync();

        return Ok(new
        {
            quest.Id,
            quest.UserId,
            quest.Title,
            quest.Description,
            quest.ExperienceReward,
            quest.Status,
            quest.CreatedAt,
            quest.CompletedAt
        });
    }

    [HttpPost("complete-quest/{id}")]
    public async Task<IActionResult> CompleteQuest(int id)
    {
        var result = await questService.CompleteQuestAsync(id);

        return result.Outcome switch
        {
            CompleteQuestOutcome.NotFound => NotFound(),
            CompleteQuestOutcome.AlreadyCompleted => BadRequest("Quest is already completed."),
            _ => Ok(result.Quest)
        };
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
