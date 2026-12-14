using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class RouteStopConfiguration : IEntityTypeConfiguration<RouteStop>
{
    public void Configure(EntityTypeBuilder<RouteStop> builder)
    {
        // Aynı yönde iki durak aynı sıra numarasını alamaz.
        builder.HasIndex(rs => new { rs.RouteDirectionId, rs.SequenceNo })
            .IsUnique()
            .HasDatabaseName("uq_route_stop_seq");

        // Yön silinirse sıralaması da silinir.
        builder.HasOne(rs => rs.RouteDirection)
            .WithMany(d => d.Stops)
            .HasForeignKey(rs => rs.RouteDirectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Hatta kullanılan durak silinemez.
        builder.HasOne(rs => rs.Stop)
            .WithMany(s => s.RouteStops)
            .HasForeignKey(rs => rs.StopId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
