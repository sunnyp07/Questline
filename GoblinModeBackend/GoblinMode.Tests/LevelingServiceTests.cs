using GoblinMode.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GoblinMode.Tests;

[TestClass]
public class LevelingServiceTests
{
    [TestMethod]
    [DataRow(0, 1, 0, 100)]     // brand new player
    [DataRow(99, 1, 99, 100)]   // 1 XP short of level 2
    [DataRow(100, 2, 0, 110)]   // exactly level 2
    [DataRow(250, 3, 40, 120)]  // partway through level 3
    public void FromTotal_ReturnsLevelAndProgress(int totalXp, int level, int currentXp, int xpNeeded)
    {
        var progress = LevelingService.FromTotal(totalXp);

        Assert.AreEqual(level, progress.Level);
        Assert.AreEqual(currentXp, progress.CurrentXp);
        Assert.AreEqual(xpNeeded, progress.XpNeeded);
        Assert.IsFalse(progress.IsMaxLevel);
    }

    [TestMethod]
    public void FromTotal_StopsAtMaxLevel()
    {
        var progress = LevelingService.FromTotal(1_000_000);

        Assert.AreEqual(LevelingService.MaxLevel, progress.Level);
        Assert.IsTrue(progress.IsMaxLevel);
    }
}