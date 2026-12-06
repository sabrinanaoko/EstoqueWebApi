using EstoqueWebApi.Domain.Entities;
using EstoqueWebApi.Domain.Repositories;
using EstoqueWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EstoqueWebApi.Infrastructure.Repositories;

public sealed class CategoriaRepository : ICategoriaRepository
{
    private readonly EstoqueDbContext _db;

    public CategoriaRepository(EstoqueDbContext db) => _db = db;

    public Task<List<Categoria>> ListarAsync() =>
        _db.Categorias.AsNoTracking().OrderBy(x => x.Nome).ToListAsync();
    public Task<Categoria?> ObterAsync(int id) =>
        _db.Categorias.FirstOrDefaultAsync(x => x.Id == id);
    public Task<bool> TemProdutosAsync(int id) =>
        _db.Produtos.AnyAsync(x => x.CategoriaId == id);
    public Task<int> ContarProdutosAsync(int id) =>
        _db.Produtos.CountAsync(x => x.CategoriaId == id);
    public async Task AdicionarAsync(Categoria categoria)
    {
        await _db.Categorias.AddAsync(categoria);
    }
    public void Excluir(Categoria categoria)
    {
        _db.Categorias.Remove(categoria);
    }
}
