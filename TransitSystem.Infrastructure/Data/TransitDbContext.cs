using Microsoft.EntityFrameworkCore;

namespace TransitSystem.Infrastructure.Data;

/// <summary>
/// Uygulamanın veritabanı bağlamı. Entity'ler (DbSet'ler) Gün 2'de veri modeli onaylandıktan sonra eklenecek.
/// </summary>
public class TransitDbContext : DbContext
{
    public TransitDbContext(DbContextOptions<TransitDbContext> options)
        : base(options)
    {
    }
}
