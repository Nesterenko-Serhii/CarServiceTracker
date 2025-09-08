using System.Reflection;
using CarServiceTracker.Configurations;
using CarServiceTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CarServiceTracker;

public sealed class CarServiceTrackerDbContext : IdentityDbContext<UserEntity, IdentityRole<Guid>, Guid>
{
    public CarServiceTrackerDbContext(DbContextOptions<CarServiceTrackerDbContext> options)
    : base(options)
    {
        Database.Migrate();
    }
    public DbSet<UserEntity?> Users { get; set; }
    public DbSet<CarEntity> Cars { get; set; }
    public DbSet<ServiceRecordEntity> ServiceRecords { get; set; }
    public DbSet<RepairWorkTypeEntity> RepairWorkTypes { get; set; }
    public DbSet<MaterialEntity> Materials { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}