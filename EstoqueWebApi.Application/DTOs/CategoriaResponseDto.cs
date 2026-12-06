namespace EstoqueWebApi.Application.DTOs;

public class CategoriaResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativa { get; set; }
    public int LimiteDeProdutos { get; set; }

    public CategoriaResponseDto(int id, string nome, string descricao, bool ativa, int limiteDeProdutos)
    {
        Id = id;
        Nome = nome;
        Descricao = descricao;
        Ativa = ativa;
        LimiteDeProdutos = limiteDeProdutos;
    }
}
