namespace EstoqueWebApi.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;
    public int LimiteDeProdutos { get; set; } = 10;
    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
