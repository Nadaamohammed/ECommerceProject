using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence.DbContext;

namespace ECommerce.Infrastructure.Repositories;

public sealed class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public IRepository<T> Repository<T>() where T : BaseEntity
    {
        var type = typeof(T);

        if (!_repositories.TryGetValue(type, out var repository)) return (IRepository<T>)repository;
        
        var NewRepository = new Repository<T>(dbContext);
        _repositories.TryAdd(type, NewRepository);
        return NewRepository;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return dbContext.SaveChangesAsync(ct);
    }

    //public void Dispose()
    //{
    //    dbContext.Dispose();
    //}
}
