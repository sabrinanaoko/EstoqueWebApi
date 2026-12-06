using EstoqueWebApi.Domain.Entities;

namespace EstoqueWebApi.Domain.Repositories;

public interface IProdutoRepository
{
    Task<List<Produto>> ListarAsync();
    Task<Produto?> ObterAsync(int id);
    Task AdicionarAsync(Produto produto);
    void Excluir(Produto produto);
}
