No ASP.NET Core, um **Model** (ou modelo/entidade) é uma classe (ou `record`) em C# que **representa os dados** com os quais a sua aplicação trabalha — seja para salvar no banco de dados, trafegar na API ou trafegar entre camadas.

Na prática, em vez de deixar o model fazer _tudo_, é muito comum separá-los conforme a função:

- **Entity / Domain Model:** representa o conceito do negócio e a tabela/entidade de dados (ex.: `Tarefa`, `Produto`).
    
- **DTO (Data Transfer Object) / Request & Response Model:** representa o formato exato do JSON que entra (`POST`/`PUT`) ou sai (`GET`) da API, sem expor campos internos ou sensíveis (como senha ou estado interno).
    

### Como construir um Model na prática (passo a passo)

Vamos construir um model `Produto` pensando em uma API REST.
#### 1. Defina as propriedades e tipos

Use _nullable reference types_ (`string?`) quando um campo puder ser nulo e inicialize coleções/valores padrão quando fizer sentido.


```cs
namespace MinhaApi.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
```

> **Dica prática:** para dinheiro em C#, use `decimal` (nunca `float` ou `double`, por causa de imprecisão de ponto flutuante), e para datas em APIs, prefira `DateTime` em UTC (`DateTime.UtcNow`) ou `DateTimeOffset`.


#### 2. Adicione validações (quando receber dados da requisição)

Em models de entrada (ou DTOs), você pode colocar regras simples com _Data Annotations_ para que o ASP.NET Core rejeite dados inválidos antes mesmo de chegar na regra de negócio.


```cs
using System.ComponentModel.DataAnnotations;

namespace MinhaApi.Contracts.Produtos;

public record CriarProdutoRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")]
    string Nome,

    [StringLength(500)]
    string? Descricao,

    [Range(0.01, 1_000_000, ErrorMessage = "O preço deve ser maior que zero.")]
    decimal Preco,

    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    int Estoque
);
```

#### 3. Crie um Model de saída (Response DTO)

Assim você controla exatamente o que o cliente da API enxerga:

```cs
namespace MinhaApi.Contracts.Produtos;

public record ProdutoResponse(
    int Id,
    string Nome,
    string? Descricao,
    decimal Preco,
    int Estoque,
    bool Ativo
);
```

### Como o model entra em ação em uma API (exemplo com Minimal API)

Veja como o `CriarProdutoRequest`, o `Produto` e o `ProdutoResponse` se conectam em um endpoint:

```cs
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Contracts.Produtos;
using MinhaApi.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var produtos = new List<Produto>();
var proximoId = 1;

app.MapPost("/api/produtos", ([FromBody] CriarProdutoRequest request) =>
{
    // Se usar Controllers com [ApiController], validações de DataAnnotations já retornam 400 automaticamente.
    // Em Minimal APIs, você pode validar manualmente ou usar bibliotecas como MiniValidator / FluentValidation.
    if (string.IsNullOrWhiteSpace(request.Nome) || request.Preco <= 0)
    {
        return Results.BadRequest(new { mensagem = "Dados do produto inválidos." });
    }

    var produto = new Produto
    {
        Id = proximoId++,
        Nome = request.Nome.Trim(),
        Descricao = request.Descricao?.Trim(),
        Preco = request.Preco,
        Estoque = request.Estoque
    };

    produtos.Add(produto);

    var response = new ProdutoResponse(
        produto.Id,
        produto.Nome,
        produto.Descricao,
        produto.Preco,
        produto.Estoque,
        produto.Ativo
    );

    return Results.Created($"/api/produtos/{response.Id}", response);
});

app.Run();
```
