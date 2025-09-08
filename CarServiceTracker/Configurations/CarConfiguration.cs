using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarServiceTracker.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<CarEntity>
{
    public void Configure(EntityTypeBuilder<CarEntity> builder)
    {
        builder.HasKey(c => c.CarId);

        builder.HasMany(c => c.ServiceRecords)
            .WithOne(s => s.Car)
            .HasForeignKey(c => c.CarId);
    }
}