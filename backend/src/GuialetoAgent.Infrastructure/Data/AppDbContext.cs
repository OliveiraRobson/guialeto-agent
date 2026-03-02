using GuialetoAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuialetoAgent.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Lead> Leads { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;
    public DbSet<SocialPost> SocialPosts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Lead>()
            .HasMany(l => l.Messages)
            .WithOne(m => m.Lead)
            .HasForeignKey(m => m.LeadId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
