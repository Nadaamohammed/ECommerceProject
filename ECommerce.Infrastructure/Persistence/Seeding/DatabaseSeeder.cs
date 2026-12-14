using ECommerce.Infrastructure.Data.Seeding;
using ECommerce.Infrastructure.Persistence.DbContext;

namespace ECommerce.Infrastructure.Persistence.Seeding;

public sealed class DatabaseSeeder(
    StoreDbContext context, 
    IEnumerable<IDataSeeder> seeders) 
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        foreach (var seeder in seeders.OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }


    }
}
