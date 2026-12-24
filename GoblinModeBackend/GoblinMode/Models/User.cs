using GoblinMode.Services;

namespace GoblinMode.Models;

public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public int Level { get; set; } = 1;
    public int TotalExperience { get; set; } = 0;
    public ICollection<Quest> Quests { get; set; } = [];
    public void AddExperience(int amount)
    {
        TotalExperience += amount;
        Level = Leveling.FromTotal(TotalExperience).Level;
    }
}
