using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data.Seeding;
using ECommerce.Infrastructure.Persistence.DbContext;
using ECommerce.Infrastructure.Persistence.Seeding.Data;
using ECommerce.Infrastructure.Persistence.Seeding.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Seeding;

public class ProductTypeSeeder(StoreDbContext dbContext) : IDataSeeder
{
    public int Order => 1;

    public async Task SeedAsync(CancellationToken ct = default)

    => await JsonSeeder.SeedFromJsonAsync<ProductType, ProductTypeSeedModel>(dbContext.Types, "types.json", t => ProductType.Create(t.Id, t.Name), ct);
}
