No C#, **namespaces** (espaços de nomes) são uma forma de **organizar classes, interfaces, structs, enums, delegates e até outros namespaces** em grupos lógicos e hierárquicos.

Eles resolvem dois problemas principais em projetos de software:
1. **Organização de código:** Agrupam tipos relacionados (por exemplo, tudo relacionado a autenticação ou acesso a dados), facilitando encontrar e manter classes.
2. **Evitar conflitos de nomes (ambiguidade):** Duas classes podem ter o mesmo nome — como `Logger` ou `User` — desde que estejam em namespaces diferentes (ex.: `MinhaApp.Logica.User` e `MinhaApp.Api.User`).
### Como declarar e usar um namespace

Na prática, um namespace funciona como uma "pasta lógica" (embora não exija exatamente a mesma estrutura de pastas no disco, seguir esse padrão é uma excelente convenção).


#### 1. Declaração tradicional (com chaves)
```cs
namespace LojaVirtual.Servicos
{
    public class CalculadoraFrete
    {
        public decimal Calcular(double pesoKm) => (decimal)pesoKm * 0.5m;
    }
}
```

#### 2. File-scoped namespace (C# 10+)

Muito usado no C# moderno por economizar indentação e deixar o arquivo mais limpo quando todo o arquivo pertence ao mesmo namespace:

```cs
namespace LojaVirtual.Servicos;

public class CalculadoraFrete
{
    public decimal Calcular(double pesoKm) => (decimal)pesoKm * 0.5m;
}
```

#### 3. Importando com `using`

Para usar os tipos de um namespace em outro arquivo sem precisar digitar o caminho completo toda vez, você usa a diretiva `using`:

```cs
using System;
using LojaVirtual.Servicos;

var calc = new CalculadoraFrete();
Console.WriteLine(calc.Calcular(120));
```

### Recursos úteis com `using` e namespaces

- **Resolver conflitos de nome com alias:** Se dois namespaces tiverem uma classe chamada `Cliente`, você pode criar um apelido para uma delas:

```cs
using VendasCliente = MinhaLoja.Vendas.Cliente;
using SuporteCliente = MinhaLoja.Suporte.Cliente;
```

- **`global using` (C# 10+):** Permite importar um namespace uma única vez para o projeto inteiro (muito comum em um arquivo `GlobalUsings.cs`), evitando repetir `using System.Text.Json;` em dezenas de arquivos.
- **Namespaces aninhados:** Você pode criar hierarquias como `Empresa.Projeto.Modulo.Modelos` (ou aninhar um bloco `namespace` dentro de outro).
### Resumo rápido

|**Conceito**|**Papel no C#**|
|---|---|
|**`namespace`**|Define o grupo lógico onde classes e outros tipos vivem.|
|**`using`**|Traz os tipos de um namespace para o escopo do arquivo atual.|
|**Nome totalmente qualificado**|O caminho completo do tipo (ex.: `System.IO.File`), útil para evitar ambiguidade pontual.|