namespace GoblinMode.Services;

public record LevelProgress(int Level, int CurrentXp, int XpNeeded, bool IsMaxLevel);

public static class LevelingService
{
    public const int MaxLevel = 100;

    public static int XpForNextLevel(int level) => 100 + (level - 1) * 10;

    public static LevelProgress FromTotal(int totalXp)
    {
        var level = 1;
        var xp = totalXp;

        while (level < MaxLevel && xp >= XpForNextLevel(level))
        {
            xp -= XpForNextLevel(level);
            level++;
        }

        var isMax = level == MaxLevel;
        return new LevelProgress(level, xp, isMax ? 0 : XpForNextLevel(level), isMax);
    }
}