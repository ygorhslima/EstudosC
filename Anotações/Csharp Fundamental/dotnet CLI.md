O **dotnet CLI** é a interface de linha de comando principal do ecossistema .NET para criar, restaurar, compilar, testar, publicar e gerenciar projetos, pacotes e ferramentas. Abaixo estão os principais comandos organizados por categoria.
### 1. Ambiente, SDK e Ajuda

- `dotnet--version` — Exibe a versão ativa do SDK do .NET. 
- `dotnet --info` — Mostra detalhes completos do ambiente (SDKs, runtimes, SO, arquitetura e variáveis).
- `dotnet --list-sdks` — Lista todos os SDKs instalados.
- `dotnet --list-runtimes` — Lista todos os runtimes instalados
- `dotnet sdk check` — Verifica o status/atualização dos SDKs e runtimes instalados.
- `dotnet help` / `dotnet <comando> --help` — Abre ou exibe ajuda e documentação de um comando específico.
### 2. Criação, Compilação e Execução

- `dotnet new <template>` — Cria um projeto, solução ou arquivo a partir de um template (ex.: `console`, `webapi`, `mvc`, `blazor`, `classlib`, `xunit`, `sln`).
- `dotnet new list` — Lista os templates.
- `dotnet restore` — Restaura dependências e ferramentas definidas no projeto via NuGet.
- `dotnet clean` — Remove artefatos de compilação anteriores (como pastas `bin` e `obj`).
- `dotnet build` — Compila o projeto e suas dependências (`-c Release` para modo Release).
- `dotnet run` — Compila (se necessário) e executa a aplicação a partir do código-fonte.
- `dotnet exec <arquivo.dll>` — Executa diretamente um assembly `.dll` compilado de aplicação .NET.
- `dotnet publish` — Empacota a aplicação e suas dependências para implantação.
- `dotnet pack` — Gera um pacote NuGet a partir do projeto.  
- `dotnet store` — Armazena assemblies no _runtime package store_.
- `dotnet msbuild` — Invoca diretamente o motor MSBuild com argumentos customizados.
- `dotnet build-server` — Gerencia/interage com servidores persistentes iniciados por builds (ex.: VB/C# compiler server, Razor server).
- `dotnet watch` — Observa alterações nos arquivos e recompila/reinicia/aplica hot reload automaticamente (ex.: `dotnet watch run`).
- `dotnet format` — Verifica e aplica formatação de código e analisadores.

### 3. Testes

- `dotnet test` — Executa testes automatizados usando o runner configurado (suporta `--filter`, `--blame`, etc.).
### 4. Soluções e Referências de Projeto

- `dotnet sln` — Gerencia projetos dentro de um arquivo de solução (`.sln` / `.slnx`):
    - `dotnet sln add <projeto.csproj>` — Adiciona projeto(s) à solução.
    - `dotnet sln remove <projeto.csproj>` — Remove projeto(s) da solução.
    - `dotnet sln list` — Lista os projetos presentes na solução.

- `dotnet reference` — Gerencia referências projeto-a-projeto:
    
    - `dotnet reference add <outro-projeto.csproj>` — Adiciona referência a outro projeto.
    - `dotnet reference list` — Lista referências de projeto.
    - `dotnet reference remove <outro-projeto.csproj>` — Remove referência de projeto.

### 5. Pacotes e Fontes NuGet

- **Gerenciamento no projeto (`dotnet package`):**
    - `dotnet package add <Pacote>` (também comum via `dotnet add package <Pacote>`) — Adiciona um pacote NuGet.
    - `dotnet package list` — Lista pacotes NuGet do projeto.
    - `dotnet package remove <Pacote>` — Remove um pacote NuGet.
    - `dotnet package search <termo>` — Busca pacotes NuGet.

- **Administração NuGet (`dotnet nuget`):**
    - `dotnet nuget push <arquivo.nupkg>` — Publica um pacote em um servidor/feed NuGet.
    - `dotnet nuget delete` — Remove ou deslista um pacote de um servidor.
    - `dotnet nuget locals <cache|temp|global-packages|http-cache|all> --clear|--list` — Lista ou limpa caches locais do NuGet.
    - `dotnet nuget add source` / `list source` / `remove source` / `enable source` / `disable source` / `update source` — Gerencia fontes/feeds NuGet.
    - `dotnet nuget add client-cert` / `list client-cert` / `remove client-cert` / `update client-cert` — Gerencia certificados de cliente NuGet.

### 6. Ferramentas (.NET Tools) e Workloads

- **Ferramentas (`dotnet tool`):**
    - `dotnet tool install` (use `-g` para global ou manifesto local) — Instala uma ferramenta .NET.
    - `dotnet tool list` — Lista ferramentas instaladas.
    - `dotnet tool update` — Atualiza uma ferramenta instalada.
    - `dotnet tool uninstall` — Remove uma ferramenta instalada.
    - `dotnet tool search <termo>` — Pesquisa ferramentas no NuGet.org.

- **Workloads (`dotnet workload`):**
    
    - `dotnet workload install <workload>` — Instala workloads opcionais (ex.: MAUI, WASM, Android/iOS).
    - `dotnet workload list` — Lista workloads instalados.
    - `dotnet workload search` — Lista/busca workloads disponíveis.
    - `dotnet workload update` — Atualiza workloads instalados.
    - `dotnet workload repair` — Repara workloads instalados.
    - `dotnet workload restore` — Restaura workloads exigidos pelo projeto.
    - `dotnet workload uninstall <workload>` — Remove um workload.
    - `dotnet workload clean` / `config` / `history` — Limpeza de componentes órfãos, configuração de modo de atualização e histórico de ações.

- `dotnet user-secrets` — Gerencia segredos locais de desenvolvimento (`init`, `set`, `list`, `remove`, `clear`).
- `dotnet dev-certs` — Gerencia e confia em certificados HTTPS de desenvolvimento (`dotnet dev-certs https --trust`).


# dotnet-ef

O **`dotnet ef`** é a ferramenta de linha de comando do **Entity Framework Core** para tarefas de tempo de design (migrações, atualização de banco, engenharia reversa/scaffolding e inspeção de `DbContext`).  

Para usá-lo, normalmente você instala a ferramenta `dotnet-ef` (global ou local) e adiciona o pacote `Microsoft.EntityFrameworkCore.Design` no projeto de inicialização.
### 1. Comandos Principais (`dotnet ef`)

- `dotnet ef` — Exibe o _banner_ e informações básicas da ferramenta.
- `dotnet ef --version` — Mostra a versão do `dotnet-ef`.
- `dotnet ef --help` / `dotnet ef <comando> --help` — Lista comandos ou exibe ajuda detalhada de um comando específico.

### 2. Migrações (`dotnet ef migrations`)

- `dotnet ef migrations add <Nome>` — Cria uma nova migração comparando o modelo atual com o _snapshot_ anterior.
- `dotnet ef migrations list` — Lista as migrações existentes e indica se já foram aplicadas ao banco.
- `dotnet ef migrations remove` — Remove a última migração (e reverte arquivos/snapshot correspondentes, se ainda não aplicada ao banco).
- `dotnet ef migrations script [<Origem>] [<Destino>]` — Gera um script SQL a partir das migrações (ex.: `--idempotent` para script seguro em múltiplos ambientes).
- `dotnet ef migrations bundle` — Gera um executável/bundle autônomo de migrações para implantação em servidores/CI/CD sem precisar do SDK no destino.
- `dotnet ef migrations has-pending-model-changes` — Verifica se há alterações no modelo C# que ainda não viraram migração.
### 3. Banco de Dados (`dotnet ef database`)

- `dotnet ef database update [<Migração>]` — Aplica migrações pendentes (ou vai até uma migração específica; use `0` para reverter todas). _(Em versões recentes, também suporta `--add` para criar e aplicar em um passo)._
- `dotnet ef database drop` — Remove o banco de dados (suporta `-f`/`--force` para não pedir confirmação e `--dry-run` para simular).

### 4. Contexto e Modelo (`dotnet ef dbcontext`)

- `dotnet ef dbcontext list` — Lista as classes `DbContext` disponíveis no projeto.
- `dotnet ef dbcontext info` — Exibe informações detalhadas sobre um `DbContext` (provedor, string de conexão, etc.).
- `dotnet ef dbcontext scaffold <ConnectionString> <Provider>` — Faz engenharia reversa de um banco existente gerando entidades e `DbContext` (_Database First_).
    
- `dotnet ef dbcontext optimize` — Gera modelos compilados para melhorar o tempo de inicialização do `DbContext` (e suporta opções como `--nativeaot` / `--precompile-queries`).
    

### 5. Opções Comuns da Maioria dos Comandos

Essas flags podem ser combinadas com quase todos os comandos `dotnet ef`:

  

| **Opção**                          | **Atalho** | **Função**                                                                |
| ---------------------------------- | ---------- | ------------------------------------------------------------------------- |
| `--project <caminho>`              | `-p`       | Pasta do projeto onde está o `DbContext`/migrações (padrão: pasta atual)  |
| `--startup-project <caminho>`      | `-s`       | Pasta do projeto de inicialização (ex.: Web API/Console com `Program.cs`) |
| `--context <NomeContexto>`         | `-c`       | Especifica qual `DbContext` usar quando há mais de um                     |
| `--configuration <Debug\|Release>` | —          | Configuração de build                                                     |
| `--framework <TFM>`                | —          | Target framework quando há múltiplos (ex.: `net9.0` ou `net10.0`)         |
| `--no-build`                       | —          | Evita recompilar o projeto se o build já estiver atualizado               |
| `--verbose`                        | `-v`       | Exibe saída detalhada de diagnóstico                                      |

> **Dica de arquitetura em soluções com múltiplas camadas:** quando o `DbContext` fica em um projeto `Infrastructure` e a API em `Api`, é comum rodar da raiz da solução algo como:
> 
> `dotnet ef migrations add InitialCreate -p src/Infrastructure -s src/Api`
> 
>   

Se quiser, posso mostrar exemplos práticos de _migrations_ em projetos separados, _scaffolding_ de banco existente ou geração de _SQL scripts_ / _bundles_.