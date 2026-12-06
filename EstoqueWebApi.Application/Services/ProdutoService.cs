using EstoqueWebApi.Application.DTOs;
using EstoqueWebApi.Domain.Entities;
using EstoqueWebApi.Domain.Exceptions;
using EstoqueWebApi.Domain.Repositories;

namespace EstoqueWebApi.Application.Services;

public sealed class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtos;
    private readonly ICategoriaRepository _categorias;
    private readonly IUnitOfWork _unitOfWork;

    public ProdutoService(
        IProdutoRepository produtos,
        ICategoriaRepository categorias,
        IUnitOfWork unitOfWork)
    {
        _produtos = produtos;
        _categorias = categorias;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProdutoResponseDto>> ListarAsync() =>
        (await _produtos.ListarAsync()).Select(ParaDto).ToList();

    public async Task<ProdutoResponseDto?> ObterAsync(int id)
    {
        var produto = await _produtos.ObterAsync(id);
        return produto is null ? null : ParaDto(produto);
    }

    public async Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto request)
    {
        var categoria = await ValidarAsync(request);
        await ValidarLimiteAsync(categoria);
        var produto = new Produto
        {
            Nome = request.Nome.Trim(),
            Preco = request.Preco,
            Quantidade = request.Quantidade,
            CategoriaId = request.CategoriaId
        };
        await _produtos.AdicionarAsync(produto);
        await _unitOfWork.CommitAsync();
        return new ProdutoResponseDto(
            produto.Id, produto.Nome, produto.Preco, produto.Quantidade,
            produto.CategoriaId, categoria.Nome);
    }

    public async Task<bool> AtualizarAsync(int id, ProdutoRequestDto request)
    {
        var produto = await _produtos.ObterAsync(id);
        if (produto is null) return false;
        var categoria = await ValidarAsync(request);
        if (produto.CategoriaId != request.CategoriaId)
            await ValidarLimiteAsync(categoria);
        produto.Nome = request.Nome.Trim();
        produto.Preco = request.Preco;
        produto.Quantidade = request.Quantidade;
        produto.CategoriaId = request.CategoriaId;
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var produto = await _produtos.ObterAsync(id);
        if (produto is null) return false;
        _produtos.Excluir(produto);
        await _unitOfWork.CommitAsync();
        return true;
    }

    private async Task<Categoria> ValidarAsync(ProdutoRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new RegraNegocioException("Informe o nome do produto.");
        if (request.Nome.Length > 100)
            throw new RegraNegocioException("O nome do produto deve ter até 100 caracteres.");
        if (request.Preco <= 0)
            throw new RegraNegocioException("O preço deve ser maior que zero.");
        if (request.Quantidade < 0)
            throw new RegraNegocioException("A quantidade não pode ser negativa.");
        var categoria = await _categorias.ObterAsync(request.CategoriaId);
        return categoria ?? throw new RegraNegocioException("Selecione uma categoria existente.");
    }

    private async Task ValidarLimiteAsync(Categoria categoria)
    {
        var totalDeProdutos = await _categorias.ContarProdutosAsync(categoria.Id);
        if (totalDeProdutos >= categoria.LimiteDeProdutos)
            throw new RegraNegocioException("A categoria atingiu o limite de produtos cadastrados.");
    }

    private static ProdutoResponseDto ParaDto(Produto produto) =>
        new(produto.Id, produto.Nome, produto.Preco, produto.Quantidade,
            produto.CategoriaId, produto.Categoria.Nome);
}
