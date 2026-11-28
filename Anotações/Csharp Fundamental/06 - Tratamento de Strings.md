No C#, strings são objetos da classe `System.String` (imutáveis por padrão) e contam com uma vasta biblioteca de métodos e propriedades no tipo `string`. Abaixo estão os principais comandos/métodos divididos por categoria.

### 1. Busca e Verificação

- **`Contains(valor)`**: Verifica se a string contém uma substring ou caractere (`bool`).
- **`StartsWith(valor)` / `EndsWith(valor)`**: Verifica o início ou o fim da string (`bool`).
- **`IndexOf(valor)` / `LastIndexOf(valor)`**: Retorna o índice da primeira ou última ocorrência (ou `-1` se não encontrar).
- **`string.IsNullOrEmpty(str)`**: Retorna `true` se for `null` ou `""`.
- **`string.IsNullOrWhiteSpace(str)`**: Retorna `true` se for `null`, `""` ou contiver apenas espaços em branco.
    
```cs
string texto = "  Olá, Mundo C#  ";
bool temMundo = texto.Contains("Mundo"); // true
int pos = texto.IndexOf("C#"); // 13
bool vazio = string.IsNullOrWhiteSpace("   "); // true
```

### 2. Extração, Fatiamento e Substituição

- **`Substring(inicio, tamanho)`**: Extrai uma parte da string a partir de um índice.
- **`Replace(antigo, novo)`**: Substitui todas as ocorrências de um texto ou caractere por outro.
- **`Trim()` / `TrimStart()` / `TrimEnd()`**: Remove espaços em branco (ou caracteres especificados) das extremidades.
- **`PadLeft(total, char)` / `PadRight(total, char)`**: Preenche à esquerda ou à direita até atingir um tamanho total.

```cs
string limpo = texto.Trim(); // "Olá, Mundo C#"
string trocado = limpo.Replace("Mundo", "Brasil"); // "Olá, Brasil C#"
string parte = limpo.Substring(0, 3); // "Olá"
string codigo = "42".PadLeft(5, '0'); // "00042"
```

### 3. Divisão e Junção

- **`Split(separador)`**: Divide a string em um array (`string[]`) com base em delimitadores.
- **`string.Join(separador, colecao)`**: Concatena elementos de uma coleção/array usando um separador.
- **`string.Concat(...)`**: Junta várias strings sem separador.

```cs
string csv = "maçã,banana,uva";
string[] frutas = csv.Split(','); // ["maçã", "banana", "uva"]
string unida = string.Join(" | ", frutas); // "maçã | banana | uva"
```

### 4. Formatação e Interpolação

- **Interpolação (`$"..."`)**: Forma mais limpa e moderna de inserir variáveis e expressões.
- **`string.Format(...)`**: Formata strings usando marcadores (`{0}`, `{1}`...).
- **`ToUpper()` / `ToLower()`**: Converte para maiúsculas ou minúsculas (considere `ToUpperInvariant()` / `ToLowerInvariant()` para comparações independentes de idioma/cultura).

```cs
string nome = "Ana";
double preco = 49.9;
string msg = $"{nome} pagou {preco:C2}"; // ex.: "Ana pagou R$ 49,90" (depende da cultura)
```

### 5. Inserção, Remoção e Manipulação

- **`Insert(indice, valor)`**: Insere uma substring em uma posição específica.
- **`Remove(indice, contagem)`**: Remove caracteres a partir de um índice.

```cs
string s = "CSharp";
string inserido = s.Insert(1, "-"); // "C-Sharp"
string removido = s.Remove(1, 1); // "Sharp"
```

### 6. Comparação e Performance

- **`string.Equals(a, b, StringComparison.OrdinalIgnoreCase)`**: Comparação segura, ideal para ignorar maiúsculas/minúsculas sem problemas de cultura.
- **`StringBuilder` (`System.Text`)**: Use quando fizer **muitas concatenações ou alterações dentro de loops**, pois `string` é imutável e cada alteração cria um novo objeto na memória.

```cs
using System.Text;

var sb = new StringBuilder();
for (int i = 0; i < 1000; i++)
{
    sb.Append(i).Append(", ");
}
string resultado = sb.ToString();
```

### Dica Extra: `Span<T>` / `ReadOnlySpan<T>` e `string.Create`

Em cenários de **alta performance** (APIs, parsers, processamento de grandes volumes), métodos como `.Substring()` ou `.Split()` alocam novas strings na memória. Usar `ReadOnlySpan<char>` ou `AsSpan()` permite fatiar e inspecionar trechos sem alocações extras no _heap_.