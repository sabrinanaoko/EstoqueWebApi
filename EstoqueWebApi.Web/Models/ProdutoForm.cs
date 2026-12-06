using System.ComponentModel.DataAnnotations;
using EstoqueWebApi.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueWebApi.Web.Models;

public sealed class ProdutoForm
{
    [Required(ErrorMessage = "Informe o identificador.")]
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe o preço.")]
    [Range(0.01, 9999999999.99, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }
    [Required(ErrorMessage = "Informe a quantidade.")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int Quantidade { get; set; }
    [Required(ErrorMessage = "Selecione uma categoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    public int CategoriaId { get; set; }
    public IEnumerable<SelectListItem> Categorias { get; set; } = new List<SelectListItem>();

    public ProdutoRequestDto ParaDto() => new()
    {
        Nome = Nome, Preco = Preco, Quantidade = Quantidade,
        CategoriaId = CategoriaId
    };
    public static ProdutoForm DeDto(ProdutoResponseDto x) => new()
    {
        Id = x.Id, Nome = x.Nome, Preco = x.Preco,
        Quantidade = x.Quantidade, CategoriaId = x.CategoriaId
    };
}
