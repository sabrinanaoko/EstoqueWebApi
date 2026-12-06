using EstoqueWebApi.Domain.Repositories;
using EstoqueWebApi.Infrastructure.Data;
using EstoqueWebApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstoqueWebApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString, bool demonstracao = false)
    {
        services.AddDbContext<EstoqueDbContext>(options =>
        {
            if (demonstracao)
                options.UseSqlite(connectionString);
            else
                options.UseNpgsql(connectionString);
        });
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
