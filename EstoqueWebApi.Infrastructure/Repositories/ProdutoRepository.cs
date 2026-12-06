using EstoqueWebApi.Domain.Entities;
using EstoqueWebApi.Domain.Repositories;
using EstoqueWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EstoqueWebApi.Infrastructure.Repositories;

public sealed class ProdutoRepository : IProdutoRepository
{
    private readonly EstoqueDbContext _db;

    public ProdutoRepository(EstoqueDbContext db) => _db = db;

    public Task<List<Produto>> ListarAsync() =>
        _db.Produtos.AsNoTracking().Include(x => x.Categoria).OrderBy(x => x.Nome).ToListAsync();
    public Task<Produto?> ObterAsync(int id) =>
        _db.Produtos.Include(x => x.Categoria).FirstOrDefaultAsync(x => x.Id == id);
    public async Task AdicionarAsync(Produto produto)
    {
        await _db.Produtos.AddAsync(produto);
    }
    public void Excluir(Produto produto)
    {
        _db.Produtos.Remove(produto);
    }
}
