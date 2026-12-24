using GoblinMode.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityUserContext<AspNetUser, int>(options)
{
    public DbSet<AspNetUser> Users { get; set; }
    public DbSet<Quest> Quests { get; set; }
}
