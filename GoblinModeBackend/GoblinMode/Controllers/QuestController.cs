using GoblinMode.Data;
using GoblinMode.DTOs.Quests;
using GoblinMode.Extensions;
using GoblinMode.Models;
using GoblinMode.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Controllers;

[Authorize]
[ApiController]
[Route("api/quests")]
public class QuestController(AppDbContext context, QuestService questService) : ControllerBase
{
    [HttpGet("get-quests")]
    public async Task<IActionResult> GetQuests()
    {
        var aspNetUserId = User.GetAspNetUserId();

        return Ok(await context.Quests.Where(q => q.AspNetUserId == aspNetUserId).ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetQuest(int id)
    {
        var quest = await FindMyQuestAsync(id);

        return quest is null ? NotFound() : Ok(quest);
    }

    [HttpPost("create-quest")]
    public async Task<IActionResult> CreateQuest(CreateQuestRequest incomingQuest)
    {
        var quest = new Quest
        {
            AspNetUserId = User.GetAspNetUserId(),
            Title = incomingQuest.Title,
            Description = incomingQuest.Description,
            ExperienceReward = incomingQuest.ExperienceReward
        };

        context.Quests.Add(quest);
        await context.SaveChangesAsync();

        return Ok(quest);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuest(int id, UpdateQuestRequest incomingQuest)
    {
        var quest = await FindMyQuestAsync(id);

        if (quest is null) return NotFound();

        if (quest.Status == QuestStatus.Completed)
        {
            return BadRequest("Completed quests cannot be edited.");
        }

        quest.Title = incomingQuest.Title;
        quest.Description = incomingQuest.Description;
        quest.ExperienceReward = incomingQuest.ExperienceReward;

        await context.SaveChangesAsync();

        return Ok(quest);
    }

    [HttpPost("complete-quest/{id}")]
    public async Task<IActionResult> CompleteQuest(int id)
    {
        var result = await questService.CompleteQuestAsync(id, User.GetAspNetUserId());

        return result.Outcome switch
        {
            CompleteQuestOutcome.NotFound => NotFound(),
            CompleteQuestOutcome.AlreadyCompleted => BadRequest("Quest is already completed."),
            _ => Ok(result.Quest)
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuest(int id)
    {
        var quest = await FindMyQuestAsync(id);

        if (quest is null) return NotFound();

        context.Quests.Remove(quest);
        await context.SaveChangesAsync();

        return Ok();
    }

    private Task<Quest?> FindMyQuestAsync(int id)
    {
        var aspNetUserId = User.GetAspNetUserId();

        return context.Quests.FirstOrDefaultAsync(q => q.Id == id && q.AspNetUserId == aspNetUserId);
    }
}