using GoblinMode.Data;
using GoblinMode.DTOs.Quests;
using GoblinMode.Models;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Services;

public enum QuestOutcome { Success, NotFound, AlreadyCompleted }

public record QuestResult(QuestOutcome Outcome, Quest? Quest = null);

public class QuestService(AppDbContext context)
{
    public Task<List<Quest>> GetQuestsAsync(int aspNetUserId) =>
        context.Quests.Where(q => q.AspNetUserId == aspNetUserId).ToListAsync();

    // Only finds the quest if it belongs to this user
    public Task<Quest?> GetQuestAsync(int questId, int aspNetUserId) =>
        context.Quests.FirstOrDefaultAsync(q => q.Id == questId && q.AspNetUserId == aspNetUserId);

    public async Task<Quest> CreateQuestAsync(CreateQuestRequest request, int aspNetUserId)
    {
        var quest = new Quest
        {
            AspNetUserId = aspNetUserId,
            Title = request.Title,
            Description = request.Description,
            ExperienceReward = request.ExperienceReward
        };

        context.Quests.Add(quest);
        await context.SaveChangesAsync();

        return quest;
    }

    public async Task<QuestResult> UpdateQuestAsync(int questId, UpdateQuestRequest request, int aspNetUserId)
    {
        var quest = await GetQuestAsync(questId, aspNetUserId);

        if (quest is null)
            return new(QuestOutcome.NotFound);

        if (quest.Status == QuestStatus.Completed)
            return new(QuestOutcome.AlreadyCompleted);

        quest.Title = request.Title;
        quest.Description = request.Description;
        quest.ExperienceReward = request.ExperienceReward;

        await context.SaveChangesAsync();

        return new(QuestOutcome.Success, quest);
    }

    public async Task<QuestResult> CompleteQuestAsync(int questId, int aspNetUserId)
    {
        var quest = await context.Quests
            .Include(q => q.AspNetUser)
            .FirstOrDefaultAsync(q => q.Id == questId && q.AspNetUserId == aspNetUserId);

        if (quest is null)
            return new(QuestOutcome.NotFound);

        if (quest.Status == QuestStatus.Completed)
            return new(QuestOutcome.AlreadyCompleted);

        quest.Status = QuestStatus.Completed;
        quest.CompletedAt = DateTime.UtcNow;
        quest.AspNetUser!.AddExperience(quest.ExperienceReward);

        await context.SaveChangesAsync();

        return new(QuestOutcome.Success, quest);
    }

    public async Task<bool> DeleteQuestAsync(int questId, int aspNetUserId)
    {
        var quest = await GetQuestAsync(questId, aspNetUserId);

        if (quest is null) return false;

        context.Quests.Remove(quest);
        await context.SaveChangesAsync();

        return true;
    }
}