Na estrutura de um projeto **ASP.NET Core**, a pasta **`Data`** (às vezes também chamada de `Persistence`, `Infrastructure` ou `Database`) é onde fica a **camada de acesso a dados** — o ponto de contato entre os seus _Models_ em C# e o **banco de dados** (como PostgreSQL, SQL Server ou SQLite).

Enquanto a pasta `Models` define _o que_ é um `Produto`, a pasta `Data` define _como_ esse `Produto` é salvo, consultado, atualizado ou removido no banco.
### O que normalmente fica dentro da pasta `Data`?

1. **`DbContext` (ex.: `AppDbContext.cs`):** é a classe central do **Entity Framework Core**. Ela representa uma sessão com o banco e expõe as tabelas por meio de `DbSet<T>` (por exemplo, `public DbSet<Produto> Produtos => Set<Produto>();`).

2. **Configurações de mapeamento (_Configurations_ / _Fluent API_):** classes como `ProdutoConfiguration.cs` (implementando `IEntityTypeConfiguration<Produto>`) para definir nomes de tabelas, colunas, tamanhos máximos, índices, chaves estrangeiras e tipos de coluna sem poluir o _Model_.
    
3. **Migrações (_Migrations_):** arquivos gerados pelo EF Core (`dotnet ef migrations add ...`) que versionam a evolução do esquema do banco ao longo do tempo.
    
4. **Seed / Dados iniciais:** classes ou métodos para popular dados iniciais obrigatórios (ex.: perfis padrão, categorias base ou um usuário/ambiente de desenvolvimento).
    
5. **Repositórios ou consultas específicas (opcional):** quando você usa o padrão _Repository_ ou separa consultas mais pesadas/complexas (como SQL com Dapper ou consultas LINQ específicas).
    

### Como construir e usar na prática (com `Produto` e PostgreSQL)

#### 1. Crie o `AppDbContext`

```cs
using Microsoft.EntityFrameworkCore;
using MinhaApi.Models;

namespace MinhaApi.Data;

public class AppDbContext : DbContext
	{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}
	
	public DbSet<Produto> Produtos => Set<Produto>();
	
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
	// Aplica todas as configurações de entidades do assembly automaticamente
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	}
	}
```


#### 2. Separe a configuração da tabela (`Configurations/ProdutoConfiguration.cs`)

Isso mantém o `Produto` limpo e centraliza detalhes de banco em `Data`:

```cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaApi.Models;

namespace MinhaApi.Data.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .HasColumnName("nome")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(p => p.Descricao)
            .HasColumnName("descricao")
            .HasMaxLength(500);

        builder.Property(p => p.Preco)
            .HasColumnName("preco")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Estoque)
            .HasColumnName("estoque")
            .IsRequired();

        builder.Property(p => p.Ativo)
            .HasColumnName("ativo")
            .IsRequired();

        builder.Property(p => p.CriadoEm)
            .HasColumnName("criado_em")
            .IsRequired();

        builder.HasIndex(p => p.Nome);
    }
}
```

#### 3. Registre o `DbContext` no `Program.cs`

No ASP.NET Core, o `DbContext` é registrado na Injeção de Dependência normalmente com ciclo **`Scoped`** (um contexto por requisição HTTP):

```cs
using Microsoft.EntityFrameworkCore;
using MinhaApi.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)); // Exemplo usando PostgreSQL (Npgsql)

var app = builder.Build();
app.Run();
```

E no `appsettings.json` (ou em variáveis de ambiente):


```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=minha_api_dev;Username=postgres;Password=sua_senha"
  }
}
```

#### 4. Gere e aplique a migração

Com o EF Core CLI (`dotnet ef`):

```sh
dotnet ef migrations add InitialCreate
dotnet ef database update
```
### O que NÃO deve ficar na pasta `Data`

- **Regras de negócio complexas:** decidir se um pedido pode ser cancelado após X horas ou calcular desconto promocional pertence à camada de domínio/serviço, não à camada de dados.
    
- **Lógica HTTP:** nada de `HttpContext`, status code ou leitura direta de _headers_/rotas dentro de `Data`.
    
- **Senhas ou _connection strings_ hardcoded:** credenciais ficam no `appsettings.Development.json` local, _User Secrets_ ou variáveis de ambiente — nunca fixas no código versionado.