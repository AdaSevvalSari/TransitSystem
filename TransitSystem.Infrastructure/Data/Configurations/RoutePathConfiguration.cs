using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class RoutePathConfiguration : IEntityTypeConfiguration<RoutePath>
{
    public void Configure(EntityTypeBuilder<RoutePath> builder)
    {
        // Aynı yönde iki çizgi noktası aynı sıra numarasını alamaz.
        builder.HasIndex(p => new { p.RouteDirectionId, p.SequenceNo })
            .IsUnique()
            .HasDatabaseName("uq_route_path_seq");

        // Yön silinirse çizgi noktaları da silinir.
        builder.HasOne(p => p.RouteDirection)
            .WithMany(d => d.PathPoints)
            .HasForeignKey(p => p.RouteDirectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
