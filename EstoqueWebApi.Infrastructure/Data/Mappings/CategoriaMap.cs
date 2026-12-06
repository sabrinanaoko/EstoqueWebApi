using EstoqueWebApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstoqueWebApi.Infrastructure.Data.Mappings;

public sealed class CategoriaMap : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> entity)
    {
        entity.ToTable("Categorias");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Descricao).HasMaxLength(300).IsRequired();
        entity.Property(x => x.LimiteDeProdutos).IsRequired();
    }
}
