# Sistema de Estoque

Projeto da disciplina de Desenvolvimento em C# e .NET Core. O sistema permite cadastrar categorias e controlar os produtos de cada categoria.

## Identificação

- Integrante: Sabrina Naoko Ishii
- Domínio: controle de estoque
- Entidades: Categoria (1) e Produto (N)

## Estrutura

- `EstoqueWebApi.Domain`: entidades, contratos de repositório e Unit of Work, exceção de negócio.
- `EstoqueWebApi.Infrastructure`: EF Core, PostgreSQL, mapeamentos Fluent API, repositórios, Unit of Work e migration inicial.
- `EstoqueWebApi.Application`: DTOs, interfaces de serviço, validações e regras de negócio.
- `EstoqueWebApi.Web`: ViewModels, interface ASP.NET Core MVC (Razor) e API REST.

Os Controllers recebem as requisições, os serviços aplicam as regras, os repositórios acessam o banco e o Unit of Work salva as alterações. Usei DTOs para os dados exibidos nas telas e retornados pela API.

Uma categoria pode ter vários produtos. A exclusão da categoria é bloqueada se houver produtos vinculados. Produtos devem ter preço maior que zero, quantidade não negativa e uma categoria existente.

## Executar sem PostgreSQL

É necessário ter o SDK .NET 10 instalado.

Para abrir o sistema sem instalar PostgreSQL, execute na raiz do projeto:

```powershell
dotnet run --launch-profile demo --project EstoqueWebApi.Web
```

Acesse `http://localhost:5125`. Esse perfil usa SQLite e cria categorias e produtos de exemplo. Os dados ficam em `EstoqueWebApi.Web/.demo`, pasta ignorada pelo Git. Não execute a migration do PostgreSQL nesse modo.

Para encerrar a aplicação, pressione `Ctrl+C` no terminal em que ela está rodando. Encerre a aplicação antes de compilar novamente, pois uma execução aberta pode manter as DLLs em uso.

## Pré-requisitos adicionais para PostgreSQL

- PostgreSQL em execução em `localhost:5432`
- Banco `trabalho_dotnet` (ou usuário com permissão para criá-lo)

## Execução com PostgreSQL

Use esta sequência na raiz do projeto. O exemplo considera a senha `postgres`:

```powershell
dotnet restore EstoqueWebApi.sln -p:RestoreUseStaticGraphEvaluation=true
dotnet tool restore
$env:EstoqueDemo = "false"
$env:ConnectionStrings__Estoque = "Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres"
dotnet tool run dotnet-ef database update --project EstoqueWebApi.Infrastructure --startup-project EstoqueWebApi.Web
dotnet run --no-launch-profile --project EstoqueWebApi.Web --urls http://localhost:5123
```

Se a senha do seu PostgreSQL for diferente, troque somente o valor de `Password` no comando acima. Esse comando altera a conexão apenas no terminal atual; não coloque sua senha real no arquivo versionado. A migration `Inicial` fica em `EstoqueWebApi.Infrastructure/Migrations`.

Se aparecer `Failed to connect to 127.0.0.1:5432`, o PostgreSQL não está disponível nessa porta. Inicie o serviço e repita a migration. O modo `demo` permite testar as telas enquanto o PostgreSQL não estiver disponível; para a entrega do trabalho, use PostgreSQL.

Acesse `http://localhost:5123`. A página inicial mostra as categorias; use o menu para acessar os produtos. Crie uma categoria antes de cadastrar produtos.

## API REST

Base: `/api/produtos`

| Método | Rota | Resultado |
| --- | --- | --- |
| GET | `/api/produtos` | Lista de produtos (200) |
| GET | `/api/produtos/{id}` | Produto (200) ou não encontrado (404) |
| POST | `/api/produtos` | Criação (201) ou dados inválidos (400) |
| PUT | `/api/produtos/{id}` | Atualização (204), dados inválidos (400) ou não encontrado (404) |
| DELETE | `/api/produtos/{id}` | Exclusão (204) ou não encontrado (404) |

O `CategoriaId` deve indicar uma categoria já cadastrada pela interface MVC.

### Exemplo de POST

```json
{
  "nome": "Teclado mecânico",
  "preco": 199.90,
  "quantidade": 12,
  "categoriaId": 1
}
```

### Exemplo de PUT

Envie para `PUT /api/produtos/1`:

```json
{
  "nome": "Teclado mecânico compacto",
  "preco": 179.90,
  "quantidade": 10,
  "categoriaId": 1
}
```

Os exemplos podem ser usados no Postman ou no arquivo `EstoqueWebApi.http` na raiz do repositório. Envie o cabeçalho `Content-Type: application/json` em POST e PUT.
