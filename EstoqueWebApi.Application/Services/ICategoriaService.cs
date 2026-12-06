using EstoqueWebApi.Application.DTOs;

namespace EstoqueWebApi.Application.Services;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaResponseDto>> ListarAsync();
    Task<CategoriaResponseDto?> ObterAsync(int id);
    Task<CategoriaResponseDto> CriarAsync(CategoriaRequestDto request);
    Task<bool> AtualizarAsync(int id, CategoriaRequestDto request);
    Task<bool> ExcluirAsync(int id);
}
