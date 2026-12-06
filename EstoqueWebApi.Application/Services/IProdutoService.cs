using EstoqueWebApi.Application.DTOs;

namespace EstoqueWebApi.Application.Services;

public interface IProdutoService
{
    Task<IReadOnlyList<ProdutoResponseDto>> ListarAsync();
    Task<ProdutoResponseDto?> ObterAsync(int id);
    Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto request);
    Task<bool> AtualizarAsync(int id, ProdutoRequestDto request);
    Task<bool> ExcluirAsync(int id);
}
