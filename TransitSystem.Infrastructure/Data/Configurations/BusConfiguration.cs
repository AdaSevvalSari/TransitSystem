using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class BusConfiguration : IEntityTypeConfiguration<Bus>
{
    public void Configure(EntityTypeBuilder<Bus> builder)
    {
        builder.Property(b => b.Plate).HasMaxLength(FieldLengths.Plate).IsRequired();
        builder.HasIndex(b => b.Plate).IsUnique();

        builder.Property(b => b.Direction).HasDefaultValue(Direction.Outbound).ValueGeneratedNever();
        builder.Property(b => b.IsActive).HasDefaultValue(true).ValueGeneratedNever();

        // Cascade yok: otobüsü olan hat silinemez.
        builder.HasOne(b => b.Route)
            .WithMany()
            .HasForeignKey(b => b.RouteId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
