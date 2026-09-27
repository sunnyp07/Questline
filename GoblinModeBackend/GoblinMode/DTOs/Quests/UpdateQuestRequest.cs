namespace GoblinMode.DTOs.Quests;

public class UpdateQuestRequest
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ExperienceReward { get; set; }
}
