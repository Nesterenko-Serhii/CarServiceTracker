using CarServiceTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarServiceTracker.Configurations;

public class RepairWorkTypeConfiguration : IEntityTypeConfiguration<RepairWorkTypeEntity>
{
    public void Configure(EntityTypeBuilder<RepairWorkTypeEntity> builder)
    {
        builder.HasKey(r => r.RepairWorkTypeId);
    }
}