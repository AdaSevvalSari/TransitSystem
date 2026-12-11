using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data.Configurations;

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.Property(r => r.Code).HasMaxLength(10).IsRequired();
        builder.HasIndex(r => r.Code).IsUnique();

        builder.Property(r => r.Name).HasMaxLength(150).IsRequired();

        builder.Property(r => r.Color).HasMaxLength(7).HasDefaultValue("#1976d2");

        // Veritabanında varsayılan true; EF her zaman koddaki değeri gönderir (false da kaydedilebilsin diye).
        builder.Property(r => r.IsActive).HasDefaultValue(true).ValueGeneratedNever();

        builder.Property(r => r.CreatedAt).HasDefaultValueSql("now()");
    }
}
