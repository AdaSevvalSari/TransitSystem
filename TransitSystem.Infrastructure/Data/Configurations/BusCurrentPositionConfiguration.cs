using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class BusCurrentPositionConfiguration : IEntityTypeConfiguration<BusCurrentPosition>
{
    public void Configure(EntityTypeBuilder<BusCurrentPosition> builder)
    {
        builder.HasKey(c => c.BusId);
        builder.Property(c => c.BusId).ValueGeneratedNever();

        builder.Property(c => c.RecordedAt).HasDefaultValueSql("now()");

        builder.HasOne(c => c.Bus)
            .WithOne()
            .HasForeignKey<BusCurrentPosition>(c => c.BusId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
