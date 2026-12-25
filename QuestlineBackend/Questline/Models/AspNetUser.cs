using Questline.Services;
using Microsoft.AspNetCore.Identity;

namespace Questline.Models;

public class AspNetUser : IdentityUser<int>
{
    public int Level { get; private set; } = 1;
    public int TotalExperience { get; private set; } = 0;
    public ICollection<Quest> Quests { get; set; } = [];
    public void AddExperience(int amount)
    {
        TotalExperience += amount;
        Level = LevelingService.FromTotal(TotalExperience).Level;
    }
}
