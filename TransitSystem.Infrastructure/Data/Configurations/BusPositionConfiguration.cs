using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class BusPositionConfiguration : IEntityTypeConfiguration<BusPosition>
{
    public void Configure(EntityTypeBuilder<BusPosition> builder)
    {
        builder.Property(p => p.RecordedAt).HasDefaultValueSql("now()");

        // Otobüsün son konumunu hızlı bulmak için.
        builder.HasIndex(p => new { p.BusId, p.RecordedAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_bus_positions_bus_time");

        // Otobüs silinince konumları da silinir.
        builder.HasOne(p => p.Bus)
            .WithMany(b => b.Positions)
            .HasForeignKey(p => p.BusId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
