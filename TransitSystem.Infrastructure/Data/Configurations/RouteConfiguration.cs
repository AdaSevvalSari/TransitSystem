using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.Property(r => r.Code).HasMaxLength(FieldLengths.RouteCode).IsRequired();
        builder.HasIndex(r => r.Code).IsUnique();

        builder.Property(r => r.Name).HasMaxLength(FieldLengths.Name).IsRequired();

        builder.Property(r => r.Color).HasMaxLength(FieldLengths.Color).HasDefaultValue(Route.DefaultColor);

        // false da kaydedilebilsin diye.
        builder.Property(r => r.IsActive).HasDefaultValue(true).ValueGeneratedNever();

        builder.Property(r => r.CreatedAt).HasDefaultValueSql("now()");
    }
}
