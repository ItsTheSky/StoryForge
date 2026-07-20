using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StoryForge.Domain.Entities;
using StoryForge.Infrastructure.Identity;

namespace StoryForge.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public DbSet<Project> Projects => Set<Project>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>(p =>
        {
            p.HasKey(e => e.Id);
            p.Property(e => e.Name).HasMaxLength(200).IsRequired();
            p.Property(e => e.Description).HasMaxLength(2000);
            p.HasIndex(e => e.OwnerId);
        });
    }
}