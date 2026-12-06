using EstoqueWebApi.Application.Services;
using EstoqueWebApi.Domain.Entities;
using EstoqueWebApi.Infrastructure;
using EstoqueWebApi.Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    var mensagens = options.ModelBindingMessageProvider;
    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
    mensagens.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetValueMustBeANumberAccessor(campo => $"Informe um número válido para {campo}.");
    mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetValueMustNotBeNullAccessor(campo => $"Informe {campo}.");
});
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        foreach (var campo in context.ModelState)
        {
            if (campo.Value is null) continue;
            var mensagensTraduzidas = campo.Value.Errors.Select(erro =>
                erro.Exception is JsonException || erro.ErrorMessage.StartsWith("The JSON value", StringComparison.Ordinal)
                    ? "O valor informado não corresponde ao tipo esperado."
                    : erro.ErrorMessage == "A non-empty request body is required."
                        ? "Envie os dados da solicitação."
                        : erro.ErrorMessage.StartsWith("The ", StringComparison.Ordinal) &&
                          erro.ErrorMessage.EndsWith(" field is required.", StringComparison.Ordinal)
                            ? "Envie os dados obrigatórios."
                        : erro.ErrorMessage).ToList();
            campo.Value.Errors.Clear();
            foreach (var mensagem in mensagensTraduzidas)
                campo.Value.Errors.Add(mensagem);
        }

        return new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState)
        {
            Title = "Há erros de validação nos dados enviados."
        });
    };
});

// A demonstração usa um banco local para abrir o sistema sem instalar o PostgreSQL.
var demonstracao = builder.Configuration.GetValue<bool>("EstoqueDemo");
string connectionString;
if (demonstracao)
{
    var pastaDemo = Path.Combine(builder.Environment.ContentRootPath, ".demo");
    Directory.CreateDirectory(pastaDemo);
    connectionString = $"Data Source={Path.Combine(pastaDemo, "estoque.db")}";
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(pastaDemo, "keys")));
}
else
{
    connectionString = builder.Configuration.GetConnectionString("Estoque")
        ?? throw new InvalidOperationException("Configure a conexão Estoque.");
}

builder.Services.AddInfrastructure(connectionString, demonstracao);
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

var app = builder.Build();
if (demonstracao)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EstoqueDbContext>();
    db.Database.EnsureCreated();
    // Atualiza o banco de demonstração já criado sem apagar os dados existentes.
    var conexaoDemo = db.Database.GetDbConnection();
    conexaoDemo.Open();
    using (var comando = conexaoDemo.CreateCommand())
    {
        comando.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Categorias') WHERE name = 'LimiteDeProdutos'";
        if (Convert.ToInt32(comando.ExecuteScalar()) == 0)
        {
            comando.CommandText = "ALTER TABLE Categorias ADD COLUMN LimiteDeProdutos INTEGER NOT NULL DEFAULT 10";
            comando.ExecuteNonQuery();
        }
    }
    conexaoDemo.Close();
    if (!db.Categorias.Any())
    {
        var informatica = new Categoria { Nome = "Informática", Descricao = "Acessórios e periféricos", Ativa = true };
        var escritorio = new Categoria { Nome = "Escritório", Descricao = "Materiais de escritório", Ativa = true };
        db.Categorias.AddRange(informatica, escritorio);
        db.Produtos.AddRange(
            new Produto { Nome = "Teclado mecânico", Preco = 199.90m, Quantidade = 12, Categoria = informatica },
            new Produto { Nome = "Mouse sem fio", Preco = 89.90m, Quantidade = 18, Categoria = informatica },
            new Produto { Nome = "Caderno", Preco = 24.50m, Quantidade = 30, Categoria = escritorio });
        db.SaveChanges();
    }
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures("pt-BR")
    .AddSupportedUICultures("pt-BR"));
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Categorias}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();
