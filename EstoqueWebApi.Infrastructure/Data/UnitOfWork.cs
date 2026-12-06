using EstoqueWebApi.Domain.Repositories;

namespace EstoqueWebApi.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly EstoqueDbContext _db;

    public UnitOfWork(EstoqueDbContext db) => _db = db;

    public async Task CommitAsync() => await _db.SaveChangesAsync();
}
