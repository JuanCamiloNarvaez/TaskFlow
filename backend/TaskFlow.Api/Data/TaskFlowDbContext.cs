using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Data;

public class TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(120);
            e.Property(x => x.Email).IsRequired().HasMaxLength(255);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<TaskItem>(e =>
        {
            e.ToTable("Tasks");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.AdditionalDataJson).HasColumnType("nvarchar(max)");
            
            e.Property(x => x.Status)
             .HasConversion<string>()
             .IsRequired()
             .HasMaxLength(20);

            e.Property(x => x.CreatedAt).IsRequired();

            e.Property(x => x.AssignedUserId).IsRequired();

            e.HasOne<User>()
             .WithMany()
             .HasForeignKey(x => x.AssignedUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.AssignedUserId, x.CreatedAt });
        });
    }
}
