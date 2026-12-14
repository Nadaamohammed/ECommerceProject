using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ECommerce.Infrastructure.Persistence.Seeding.Data;

public static class JsonSeeder
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task SeedFromJsonAsync<TEntity, TModel>(
        DbSet<TEntity> dbset,
        string FileName,
        Func<TModel, TEntity> mapFunc,
        CancellationToken ct = default
        ) where TEntity : BaseEntity
    {
        if(await dbset.AnyAsync(ct))
        {
            return;
        }
        var filePath = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seeding", "Data", FileName);

        if(!File.Exists(filePath)) return;


        //c# => json : serialize
        //c# <= json : deserialize
        await using var stream = File.OpenRead(filePath);
        var models = await JsonSerializer.DeserializeAsync<IEnumerable<TModel>>(stream, _jsonSerializerOptions, ct);

        if(models is null || !models.Any()) return;

        var entities = models.Select(mapFunc);
        await dbset.AddRangeAsync(entities, ct);
    }

}
