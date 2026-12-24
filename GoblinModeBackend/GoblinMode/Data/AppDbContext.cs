using GoblinMode.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GoblinMode.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityUserContext<User, int>(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Quest> Quests { get; set; }
}
