using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class RouteDirectionConfiguration : IEntityTypeConfiguration<RouteDirection>
{
    public void Configure(EntityTypeBuilder<RouteDirection> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint("ck_direction", "direction IN (0,1)"));

        builder.Property(d => d.Name).HasMaxLength(FieldLengths.Name).IsRequired();

        // Bir hattın aynı yönü iki kez tanımlanamaz.
        builder.HasIndex(d => new { d.RouteId, d.Direction })
            .IsUnique()
            .HasDatabaseName("uq_route_direction");

        // Hat silinirse yönleri de silinir.
        builder.HasOne(d => d.Route)
            .WithMany(r => r.Directions)
            .HasForeignKey(d => d.RouteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
