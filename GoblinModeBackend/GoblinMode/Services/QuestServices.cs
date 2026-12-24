using GoblinMode.Data;
using GoblinMode.Models;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Services;

public enum CompleteQuestOutcome { Completed, NotFound, AlreadyCompleted }

public record CompleteQuestResult(CompleteQuestOutcome Outcome, Quest? Quest = null);

public class QuestService(AppDbContext context)
{
    public async Task<CompleteQuestResult> CompleteQuestAsync(int questId, int userId)
    {
        var quest = await context.Quests
            .Include(q => q.User)
            .FirstOrDefaultAsync(q => q.Id == questId && q.UserId == userId);

        if (quest is null)
            return new(CompleteQuestOutcome.NotFound);

        if (quest.Status == QuestStatus.Completed)
            return new(CompleteQuestOutcome.AlreadyCompleted);

        quest.Status = QuestStatus.Completed;
        quest.CompletedAt = DateTime.UtcNow;
        quest.User!.AddExperience(quest.ExperienceReward);

        await context.SaveChangesAsync();

        return new(CompleteQuestOutcome.Completed, quest);
    }
}