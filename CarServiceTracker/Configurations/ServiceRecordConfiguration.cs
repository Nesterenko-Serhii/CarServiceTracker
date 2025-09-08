using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarServiceTracker.Configurations;

public class ServiceRecordConfiguration : IEntityTypeConfiguration<ServiceRecordEntity>
{
    public void Configure(EntityTypeBuilder<ServiceRecordEntity> builder)
    {
        builder.HasKey(s => s.ServiceRecordId);

        builder.HasMany(s => s.RepairWorkNames)
            .WithOne(r => r.ServiceRecord)
            .HasForeignKey(r => r.ServiceRecordId);
        
        builder.HasMany(s => s.Materials)
            .WithOne(m => m.ServiceRecord)
            .HasForeignKey(m => m.ServiceRecordId);
    }
}