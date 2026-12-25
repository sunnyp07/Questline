using GoblinMode.DTOs.Quests;
using GoblinMode.Extensions;
using GoblinMode.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoblinMode.Controllers;

[Authorize]
[ApiController]
[Route("api/quests")]
public class QuestController(QuestService questService) : ControllerBase
{
    [HttpGet("get-quests")]
    public async Task<IActionResult> GetQuests() =>
        Ok(await questService.GetQuestsAsync(User.GetAspNetUserId()));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetQuest(int id)
    {
        var quest = await questService.GetQuestAsync(id, User.GetAspNetUserId());

        return quest is null ? NotFound() : Ok(quest);
    }

    [HttpPost("create-quest")]
    public async Task<IActionResult> CreateQuest(CreateQuestRequest request) =>
        Ok(await questService.CreateQuestAsync(request, User.GetAspNetUserId()));

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuest(int id, UpdateQuestRequest request)
    {
        var result = await questService.UpdateQuestAsync(id, request, User.GetAspNetUserId());

        return ToResponse(result, "Completed quests cannot be edited.");
    }

    [HttpPost("complete-quest/{id}")]
    public async Task<IActionResult> CompleteQuest(int id)
    {
        var result = await questService.CompleteQuestAsync(id, User.GetAspNetUserId());

        return ToResponse(result, "Quest is already completed.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuest(int id)
    {
        var deleted = await questService.DeleteQuestAsync(id, User.GetAspNetUserId());

        return deleted ? Ok() : NotFound();
    }

    private IActionResult ToResponse(QuestResult result, string alreadyCompletedMessage) =>
        result.Outcome switch
        {
            QuestOutcome.NotFound => NotFound(),
            QuestOutcome.AlreadyCompleted => BadRequest(alreadyCompletedMessage),
            _ => Ok(result.Quest)
        };
}