using System.Text.Json.Serialization;

namespace GoblinMode.Models;

public class Quest
{
    public int Id { get; set; }
    public int AspNetUserId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public int ExperienceReward { get; set; }
    public QuestStatus Status { get; set; } = QuestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    [JsonIgnore]
    public AspNetUser? AspNetUser { get; set; }
}
