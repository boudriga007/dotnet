using Microsoft.EntityFrameworkCore;
using DashboardData.Models;

namespace DashboardData.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<SensorData> Sensors { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Tag> Tags { get; set; }
    
    public DbSet<SensorValueHistory> SensorValueHistory { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<SensorValueHistory>()
            .HasOne(sh => sh.Sensor)      // ← "Sensor" correspond à la propriété dans SensorValueHistory
            .WithMany(s => s.Values)
            .HasForeignKey(sh => sh.SensorDataId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
}