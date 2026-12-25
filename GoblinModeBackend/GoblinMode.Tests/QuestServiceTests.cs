using GoblinMode.Data;
using GoblinMode.DTOs.Quests;
using GoblinMode.Models;
using GoblinMode.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GoblinMode.Tests;

[TestClass]
public class QuestServiceTests
{
    private AppDbContext _context = null!;
    private QuestService _service = null!;

    // Runs before every test, so each one starts with an empty database
    [TestInitialize]
    public void Setup()
    {
        _context = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        _service = new QuestService(_context);
    }

    [TestCleanup]
    public void Cleanup() => _context.Dispose();

    [TestMethod]
    public async Task CompleteQuest_AwardsXpAndLevelsUp()
    {
        var user = await AddUserAsync("bob");
        var quest = await AddQuestAsync(user, xp: 150);

        var result = await _service.CompleteQuestAsync(quest.Id, user.Id);

        Assert.AreEqual(QuestOutcome.Success, result.Outcome);
        Assert.AreEqual(QuestStatus.Completed, quest.Status);
        Assert.AreEqual(150, user.TotalExperience);
        Assert.AreEqual(2, user.Level);
    }

    [TestMethod]
    public async Task CompleteQuest_Twice_OnlyAwardsXpOnce()
    {
        var user = await AddUserAsync("bob");
        var quest = await AddQuestAsync(user, xp: 50);

        await _service.CompleteQuestAsync(quest.Id, user.Id);
        var second = await _service.CompleteQuestAsync(quest.Id, user.Id);

        Assert.AreEqual(QuestOutcome.AlreadyCompleted, second.Outcome);
        Assert.AreEqual(50, user.TotalExperience);
    }

    [TestMethod]
    public async Task CompleteQuest_BelongingToSomeoneElse_IsNotFound()
    {
        var bob = await AddUserAsync("bob");
        var alice = await AddUserAsync("alice");
        var bobsQuest = await AddQuestAsync(bob, xp: 50);

        var result = await _service.CompleteQuestAsync(bobsQuest.Id, alice.Id);

        Assert.AreEqual(QuestOutcome.NotFound, result.Outcome);
        Assert.AreEqual(QuestStatus.Pending, bobsQuest.Status);
        Assert.AreEqual(0, alice.TotalExperience);
    }

    [TestMethod]
    public async Task GetQuests_OnlyReturnsYourOwn()
    {
        var bob = await AddUserAsync("bob");
        var alice = await AddUserAsync("alice");
        var bobsQuest = await AddQuestAsync(bob, xp: 50);
        await AddQuestAsync(alice, xp: 50);

        var quests = await _service.GetQuestsAsync(bob.Id);

        Assert.HasCount(1, quests);
        Assert.AreEqual(bobsQuest.Id, quests[0].Id);
    }

    [TestMethod]
    public async Task UpdateQuest_AfterCompleting_IsRejected()
    {
        var user = await AddUserAsync("bob");
        var quest = await AddQuestAsync(user, xp: 50);
        await _service.CompleteQuestAsync(quest.Id, user.Id);

        var result = await _service.UpdateQuestAsync(
            quest.Id,
            new UpdateQuestRequest { Title = "Changed", ExperienceReward = 500 },
            user.Id);

        Assert.AreEqual(QuestOutcome.AlreadyCompleted, result.Outcome);
        Assert.AreEqual(50, quest.ExperienceReward);
    }

    private async Task<AspNetUser> AddUserAsync(string username)
    {
        var user = new AspNetUser { UserName = username };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    private Task<Quest> AddQuestAsync(AspNetUser user, int xp) =>
        _service.CreateQuestAsync(
            new CreateQuestRequest { Title = "Test quest", ExperienceReward = xp },
            user.Id);
}