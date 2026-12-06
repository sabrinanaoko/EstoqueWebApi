using EstoqueWebApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstoqueWebApi.Infrastructure.Data.Mappings;

public sealed class ProdutoMap : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> entity)
    {
        entity.ToTable("Produtos");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Preco).HasPrecision(12, 2);
        entity.HasOne(x => x.Categoria)
            .WithMany(x => x.Produtos)
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
