using EstoqueWebApi.Domain.Entities;

namespace EstoqueWebApi.Domain.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObterAsync(int id);
    Task<bool> TemProdutosAsync(int id);
    Task<int> ContarProdutosAsync(int id);
    Task AdicionarAsync(Categoria categoria);
    void Excluir(Categoria categoria);
}
