namespace EstoqueWebApi.Domain.Repositories;

public interface IUnitOfWork
{
    Task CommitAsync();
}
