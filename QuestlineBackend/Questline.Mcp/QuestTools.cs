using System.ComponentModel;
using Questline.Data;
using Questline.DTOs.Quests;
using Questline.Models;
using Questline.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Questline.Mcp;

public record PlayerInfo(string Username, int Level, int CurrentXp, int XpNeeded, int TotalXp);

public record QuestInfo(int Id, string Title, string? Description, int Xp, string Status);

[McpServerToolType]
public class QuestTools(AppDbContext context, QuestService questService, IConfiguration configuration)
{
    [McpServerTool(Name = "get_player", ReadOnly = true)]
    [Description("Gets the player's level and XP.")]
    public async Task<PlayerInfo> GetPlayer() => ToInfo(await GetUserAsync());

    [McpServerTool(Name = "list_quests", ReadOnly = true)]
    [Description("Lists the player's quests. Use this to find a quest's ID before completing it.")]
    public async Task<List<QuestInfo>> ListQuests(
        [Description("Set to true to include quests that are already completed.")] bool includeCompleted = false)
    {
        var user = await GetUserAsync();
        var quests = await questService.GetQuestsAsync(user.Id);

        return quests
            .Where(q => includeCompleted || q.Status == QuestStatus.Pending)
            .Select(ToInfo)
            .ToList();
    }

    [McpServerTool(Name = "create_quest")]
    [Description("Creates a new quest. It does not complete the quest or award XP.")]
    public async Task<QuestInfo> CreateQuest(
        [Description("Short name for the quest, like 'Go to the gym'.")] string title,
        [Description("XP reward from 1 to 500. A normal daily task is about 50.")] int xp,
        [Description("Optional extra details.")] string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new McpException("The quest needs a title.");
        if (xp is < 1 or > 500) throw new McpException("XP must be from 1 to 500.");

        var user = await GetUserAsync();

        var quest = await questService.CreateQuestAsync(
            new CreateQuestRequest { Title = title, Description = description, ExperienceReward = xp },
            user.Id);

        return ToInfo(quest);
    }

    [McpServerTool(Name = "complete_quest")]
    [Description("Completes a quest and awards its XP. Only use this when the player says they did it. Cannot be undone.")]
    public async Task<PlayerInfo> CompleteQuest(
        [Description("The quest's ID from list_quests.")] int questId)
    {
        var user = await GetUserAsync();
        var result = await questService.CompleteQuestAsync(questId, user.Id);

        return result.Outcome switch
        {
            QuestOutcome.NotFound => throw new McpException($"There is no quest with ID {questId}."),
            QuestOutcome.AlreadyCompleted => throw new McpException("That quest is already completed."),
            _ => ToInfo(result.Quest!.AspNetUser!)
        };
    }

    private async Task<AspNetUser> GetUserAsync()
    {
        var username = configuration["QUESTLINE_USERNAME"]?.ToUpperInvariant()
            ?? throw new McpException("QUESTLINE_USERNAME is not set.");

        return await context.Users.FirstOrDefaultAsync(u => u.NormalizedUserName == username)
            ?? throw new McpException("No account exists with that QUESTLINE_USERNAME.");
    }

    private static PlayerInfo ToInfo(AspNetUser user)
    {
        var progress = LevelingService.FromTotal(user.TotalExperience);

        return new(user.UserName!, progress.Level, progress.CurrentXp, progress.XpNeeded, user.TotalExperience);
    }

    private static QuestInfo ToInfo(Quest quest) =>
        new(quest.Id, quest.Title, quest.Description, quest.ExperienceReward, quest.Status.ToString());
}