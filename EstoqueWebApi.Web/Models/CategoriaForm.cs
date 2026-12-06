using System.ComponentModel.DataAnnotations;
using EstoqueWebApi.Application.DTOs;

namespace EstoqueWebApi.Web.Models;

public sealed class CategoriaForm
{
    [Required(ErrorMessage = "Informe o identificador.")]
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string? Descricao { get; set; }
    [Required(ErrorMessage = "Informe se a categoria está ativa.")]
    public bool Ativa { get; set; } = true;

    public CategoriaRequestDto ParaDto() => new()
    {
        Nome = Nome, Descricao = Descricao ?? string.Empty, Ativa = Ativa
    };
    public static CategoriaForm DeDto(CategoriaResponseDto x) => new()
    {
        Id = x.Id, Nome = x.Nome, Descricao = x.Descricao, Ativa = x.Ativa
    };
}
