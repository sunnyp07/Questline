namespace Questline.DTOs.Quests;

public class CreateQuestRequest
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ExperienceReward { get; set; }
}
