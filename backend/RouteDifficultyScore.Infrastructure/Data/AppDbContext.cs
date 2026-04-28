using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Models;

namespace RouteDifficultyScore.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<ActivityStream> ActivityStreams => Set<ActivityStream>();
    public DbSet<RouteMetrics> RouteMetrics => Set<RouteMetrics>();
    public DbSet<WeatherSnapshot> WeatherSnapshots => Set<WeatherSnapshot>();
    public DbSet<DifficultyScore> DifficultyScores => Set<DifficultyScore>();
    public DbSet<UserBaseline> UserBaselines => Set<UserBaseline>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StravaAthleteId).IsUnique();
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StravaActivityId).IsUnique();
            entity.HasOne(e => e.User).WithMany(u => u.Activities).HasForeignKey(e => e.UserId);
        });

        modelBuilder.Entity<ActivityStream>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Activity).WithMany(a => a.Streams).HasForeignKey(e => e.ActivityId);
        });

        modelBuilder.Entity<RouteMetrics>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Activity).WithOne(a => a.RouteMetrics).HasForeignKey<RouteMetrics>(e => e.ActivityId);
        });

        modelBuilder.Entity<WeatherSnapshot>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Activity).WithOne(a => a.WeatherSnapshot).HasForeignKey<WeatherSnapshot>(e => e.ActivityId);
        });

        modelBuilder.Entity<DifficultyScore>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Activity).WithOne(a => a.DifficultyScore).HasForeignKey<DifficultyScore>(e => e.ActivityId);
        });

        modelBuilder.Entity<UserBaseline>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User).WithMany(u => u.Baselines).HasForeignKey(e => e.UserId);
        });
    }
}
