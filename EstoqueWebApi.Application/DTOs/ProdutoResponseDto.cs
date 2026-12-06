namespace EstoqueWebApi.Application.DTOs;

public class ProdutoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public int CategoriaId { get; set; }
    public string Categoria { get; set; } = string.Empty;

    public ProdutoResponseDto(
        int id, string nome, decimal preco, int quantidade, int categoriaId, string categoria)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
        CategoriaId = categoriaId;
        Categoria = categoria;
    }
}
