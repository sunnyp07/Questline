namespace GoblinMode.DTOs.Quests;

public class CreateQuestRequest
{
    public int UserId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ExperienceReward { get; set; }
}
