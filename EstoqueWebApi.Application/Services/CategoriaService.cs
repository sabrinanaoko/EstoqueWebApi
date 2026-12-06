using EstoqueWebApi.Application.DTOs;
using EstoqueWebApi.Domain.Entities;
using EstoqueWebApi.Domain.Exceptions;
using EstoqueWebApi.Domain.Repositories;

namespace EstoqueWebApi.Application.Services;

public sealed class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repositorio;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(ICategoriaRepository repositorio, IUnitOfWork unitOfWork)
    {
        _repositorio = repositorio;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CategoriaResponseDto>> ListarAsync() =>
        (await _repositorio.ListarAsync()).Select(ParaDto).ToList();

    public async Task<CategoriaResponseDto?> ObterAsync(int id)
    {
        var categoria = await _repositorio.ObterAsync(id);
        return categoria is null ? null : ParaDto(categoria);
    }

    public async Task<CategoriaResponseDto> CriarAsync(CategoriaRequestDto request)
    {
        Validar(request);
        var categoria = new Categoria
        {
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao.Trim(),
            Ativa = request.Ativa,
            LimiteDeProdutos = request.LimiteDeProdutos
        };
        await _repositorio.AdicionarAsync(categoria);
        await _unitOfWork.CommitAsync();
        return ParaDto(categoria);
    }

    public async Task<bool> AtualizarAsync(int id, CategoriaRequestDto request)
    {
        var categoria = await _repositorio.ObterAsync(id);
        if (categoria is null) return false;
        Validar(request);
        var totalDeProdutos = await _repositorio.ContarProdutosAsync(id);
        if (request.LimiteDeProdutos < totalDeProdutos)
            throw new RegraNegocioException("O limite não pode ser menor que o número de produtos cadastrados na categoria.");
        categoria.Nome = request.Nome.Trim();
        categoria.Descricao = request.Descricao.Trim();
        categoria.Ativa = request.Ativa;
        categoria.LimiteDeProdutos = request.LimiteDeProdutos;
        await _unitOfWork.CommitAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var categoria = await _repositorio.ObterAsync(id);
        if (categoria is null) return false;
        if (await _repositorio.TemProdutosAsync(id))
            throw new RegraNegocioException("Não é possível excluir uma categoria com produtos vinculados.");
        _repositorio.Excluir(categoria);
        await _unitOfWork.CommitAsync();
        return true;
    }

    private static void Validar(CategoriaRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new RegraNegocioException("Informe o nome da categoria.");
        if (request.Nome.Length > 100)
            throw new RegraNegocioException("O nome da categoria deve ter até 100 caracteres.");
        if ((request.Descricao ?? string.Empty).Length > 300)
            throw new RegraNegocioException("A descrição deve ter até 300 caracteres.");
        if (request.LimiteDeProdutos < 0)
            throw new RegraNegocioException("O limite de produtos não pode ser negativo.");
        request.Descricao ??= string.Empty;
    }

    private static CategoriaResponseDto ParaDto(Categoria categoria) =>
        new(categoria.Id, categoria.Nome, categoria.Descricao, categoria.Ativa, categoria.LimiteDeProdutos);
}
