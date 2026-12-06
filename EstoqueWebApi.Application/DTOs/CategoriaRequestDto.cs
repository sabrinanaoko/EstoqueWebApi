using System.ComponentModel.DataAnnotations;

namespace EstoqueWebApi.Application.DTOs;

public sealed class CategoriaRequestDto
{
    [Required(ErrorMessage = "Informe o nome da categoria.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe se a categoria está ativa.")]
    public bool Ativa { get; set; } = true;
}
