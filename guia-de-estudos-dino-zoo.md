# Guia de consulta do Dino Zoo

Este guia acompanha as fases 1 a 3. Cada seção explica uma decisão do projeto e aponta onde encontrar o código. Os exemplos são recortes didáticos. Alguns mostram alternativas ainda em estudo.

| Quero consultar | Onde procurar |
|---|---|
| Como uma requisição chega ao SQL Server? | [1. Caminho da requisição](#1-caminho-da-requisição) |
| O que significam `int?`, `readonly`, `record` e `<T>`? | [2. Tipos e variáveis](#2-tipos-e-variáveis) |
| Quando usar `await`, `Action` e `Func`? | [3. Métodos e assincronismo](#3-métodos-e-assincronismo) |
| Como escolher entre `Any`, `First`, `Single` e `Count`? | [4. Consultas](#4-consultas) |
| Quem salva os dados e protege os relacionamentos? | [5. Persistência](#5-persistência) |
| Como evitar duplicatas no catálogo? | [6. Coleções e desempenho](#6-coleções-e-desempenho) |
| Como validar entradas e comunicar falhas? | [7. Validação e resultados](#7-validação-e-resultados) |
| Como configurar, compilar e versionar? | [8. Ferramentas](#8-ferramentas) |
| Quando extrair código repetido? | [9. DRY e refatoração](#9-dry-e-refatoração) |
| Como sortear peso e tamanho? | [10. Sorteio e arredondamento](#10-sorteio-e-arredondamento) |

## 1. Caminho da requisição

Ao consultar `GET /catalogo/especies`, o jogador precisa das características de cada espécie. Uma forma de acompanhar o fluxo é abrir estes arquivos na ordem indicada.

1. [Program.cs](DinoZoo.Api/Program.cs) registra os serviços e conecta as rotas dos controllers à aplicação.
2. [CatalogoController](DinoZoo.Api/Controllers/CatalogoController.cs) recebe a requisição HTTP e solicita a lista ao serviço.
3. [ICatalogoService](DinoZoo.Api/Services/ICatalogoService.cs) define o contrato. [CatalogoService](DinoZoo.Api/Services/CatalogoService.cs) implementa a consulta.
4. [DinoZooContext](DinoZoo.Api/Data/DinoZooContext.cs) fornece o acesso às entidades que o EF Core mapeia para o SQL Server.
5. [EspecieRespostaDto](DinoZoo.Api/DTOs/EspecieRespostaDto.cs) define os campos da resposta. As faixas de peso e tamanho aparecem no catálogo. A lista de dinossauros dos jogadores fica de fora.

### Vocabulário do ASP.NET Core

| Recurso | Para que serve |
|---|---|
| `WebApplication.CreateBuilder(args)` | Prepara a aplicação, a configuração e o registro de dependências. É semelhante ao builder usado no MAUI. |
| `builder.Services` e `builder.Build()` | Os registros de serviços entram antes de construir a aplicação. Depois do `Build()`, a coleção fica somente leitura. |
| `AddControllers()` e `MapControllers()` | O primeiro registra os serviços de controllers. O segundo disponibiliza as rotas configuradas. |
| `[ApiController]` | Habilita comportamentos de API, como devolver 400 automaticamente em caso de modelo inválido. |
| `[Route("catalogo")]` e `[HttpGet("especies")]` | Combinam a rota base com o caminho da ação e o verbo HTTP. |
| `ControllerBase`, `IActionResult` e `Ok(dados)` | A classe base oferece métodos para criar respostas. A ação pode devolver diferentes resultados HTTP, como 200 com dados. |
| `JsonStringEnumConverter` | Permite representar enums por nome no JSON. Por exemplo, o valor 2 de `TipoAlimentacao` aparece como `"Carnivoro"`. |
| `AddOpenApi()` e `MapOpenApi()` | Configuram a geração e a rota do documento que descreve a API. A interface interativa Swagger UI é uma configuração separada. |

### Injeção de dependência

```csharp
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
```

Quando um construtor pede `ICatalogoService`, o contêiner fornece `CatalogoService` e resolve o `DinoZooContext` exigido por ele. Pedir diretamente a classe concreta exigiria um registro que permitisse resolvê-la.

| Registro | Duração | Exemplo ou cuidado |
|---|---|---|
| `AddSingleton` | Uma instância por contêiner | Evitar guardar um contexto de requisição nessa instância. |
| `AddScoped` | Uma instância por escopo | Em uma requisição HTTP, os serviços compartilham o mesmo contexto registrado por `AddDbContext`. |
| `AddTransient` | Uma instância por resolução | Pode receber uma dependência scoped quando resolvido dentro de um escopo válido. |

**SOLID no projeto.** A responsabilidade única (S) orienta separar HTTP, regras de negócio e persistência. A inversão de dependência (D) permite que o controller dependa de uma interface. O princípio aberto/fechado (O) aparece quando outra implementação atende ao mesmo contrato sem exigir alterações nos consumidores.

## 2. Tipos e variáveis

### Pastas, namespaces e using

A pasta organiza os arquivos no disco. O `namespace` organiza os tipos no código. No DinoZoo, seguimos a convenção de alinhar os dois. Por exemplo, `Entities/Dinossauro.cs` declara `namespace DinoZoo.Api.Entities`. Mover o arquivo por si só não altera essa declaração.

O `DinossauroService` importa `DinoZoo.Api.Entities` e `DinoZoo.Api.Enums` com `using` para escrever `Dinossauro` e `SexoDino` sem repetir os nomes completos. Já o `DinossauroRespostaDto` usa apenas o enum e só precisa importar `DinoZoo.Api.Enums`.

| Sintaxe | Leitura prática |
|---|---|
| `var zooId = 7` | O compilador deduz o tipo `int`. A variável continua tendo um tipo definido. |
| `int`, `double`, `decimal` | No projeto, IDs são inteiros e medidas usam ponto flutuante. Para dinheiro, prefira `decimal` com precisão e escala definidas no banco. |
| `int?` ou `Nullable<int>` | Permite representar um inteiro ausente. `RecintoZooId = null` indica um dinossauro sem recinto. |
| `.HasValue` e `.Value` | Verificam a presença e recuperam o valor de um tipo anulável. Acessar `.Value` quando está vazio lança exceção. |
| `string?` e `null!` | O primeiro sinaliza que a referência pode ser nula. O segundo suprime um aviso do compilador, sem criar um objeto. |
| `a ?? b` | Usa `b` se `a` for nulo. Em `Program.cs`, o lado direito lança uma exceção se faltar a conexão. |
| `(int?)z.Id` | Conversão explícita para inteiro anulável. Permite distinguir ausência de resultado de um ID igual a zero. |
| `enum` | Conjunto de valores nomeados. [TipoAmbiente](DinoZoo.Api/TipoAmbiente.cs) é compartilhado entre habitat e terreno. Fixar os números evita trocar seus significados ao reordenar os nomes. |
| `new()` | Cria uma instância quando o compilador conhece o tipo esperado. Inicializar uma coleção vazia não carrega o banco. |
| `new { r.Id, r.ZooId }` | Cria um tipo anônimo. Na Fluent API, a expressão identifica as colunas de uma chave composta. |
| `$"{nome} ({capacidade} vagas)"` | Interpolação de strings. Insere os valores na descrição do recinto. |

### Campo, propriedade e identidade

- `private readonly DinoZooContext _context` é um campo. O construtor pode atribuir a referência. O serviço pode chamar métodos do contexto e modificar seu estado.
- `public string Nome { get; set; }` é uma propriedade com leitura e escrita. Com `init`, a atribuição fica restrita à inicialização. Com `required`, quem cria o objeto deve fornecer o membro, mas uma string vazia ainda pode passar.
- `const` define um valor constante conhecido na compilação. `static` indica que um membro pertence ao tipo e pode ser usado sem uma instância.
- Uma `class` comum compara referências por padrão. Para comparar a identidade de duas entidades persistidas, considere suas chaves. Um `record` compara os valores dos membros conforme as regras de igualdade de cada um.
- Um `record` posicional gera construtor e propriedades públicas. Em `record class`, elas têm `init` por padrão. O serializador padrão inclui propriedades públicas e ignora campos públicos por padrão.
- `with` cria uma cópia superficial de um record. Uma lista interna pode continuar compartilhada.

**Atenção à ordem.** Em [RecintoRespostaDto](DinoZoo.Api/DTOs/RecintoRespostaDto.cs), capacidade e ocupação são dois inteiros consecutivos. Inverter os valores pode compilar e ainda produzir uma resposta incorreta.

## 3. Métodos e assincronismo

### Lendo uma assinatura de dentro para fora

```csharp
Task<Resultado<RecintoRespostaDto>> AdquirirRecintoAsync(
    int zooId, AdquirirRecintoDto dto);
```

- `RecintoRespostaDto` descreve o recinto recebido em caso de sucesso.
- `Resultado<T>` usa um parâmetro genérico para representar sucesso com dados ou falha com mensagem.
- `Task<T>` representa uma operação que pode produzir esse resultado. `Task` sem tipo representa uma operação sem valor de retorno.
- `zooId` vem do servidor. O DTO de entrada só aceita a escolha do tipo de recinto.

### Onde aguardar a tarefa

```csharp
var tarefa = _catalogo.ListarEspeciesAsync(); // Task<List<EspecieRespostaDto>>
var especies = await tarefa;                 // List<EspecieRespostaDto>
return Ok(especies);                         // Corpo HTTP com a lista
```

Esse é o padrão recomendado para o controller. Um serviço que promete uma `Task<List<T>>` pode repassar a tarefa de `ToListAsync()` diretamente. Já `Ok(tarefa)` recebe a tarefa como objeto de resposta. Para entregar a lista, aguarde a operação antes de chamar `Ok`.

`async` permite usar `await` no método. Durante uma espera assíncrona por dados, a thread pode atender outro trabalho. Isso ajuda a manter o MAUI responsivo e a API disponível para outras requisições. Não execute consultas simultâneas na mesma instância de `DbContext`.

### Funções como argumentos

| Termo | Exemplo e significado |
|---|---|
| `delegate` | Tipo que define a assinatura de um método que pode ser recebido ou armazenado. |
| `Action<DbContext, bool>` | Recebe dois argumentos e não devolve valor. É a assinatura usada em `UseSeeding`. |
| `Func<Dinossauro, RecintoZoo, bool>` | Recebe dois objetos e devolve um booleano. O último tipo é o retorno. |
| `e => e.Nome` | Lambda que seleciona o nome. Em um `IQueryable`, o provedor pode analisar a árvore de expressão e traduzi-la para SQL. |
| `(context, _)` | Mantém os dois parâmetros esperados pela função. O sublinhado sinaliza que o segundo não será usado. |
| Sobrecarga | Métodos com o mesmo nome e assinaturas diferentes. Por exemplo, uma versão de `Enumerable.Where` recebe também o índice do elemento na lambda. |
| Parâmetro opcional | Tem um valor padrão usado quando o argumento é omitido. |

**Herança no contexto.** `DinoZooContext : DbContext` herda o comportamento do EF Core. `base(options)` encaminha as opções ao construtor pai. `protected` permite acesso em classes derivadas, `virtual` permite sobrescrita e `override` fornece a implementação de `OnModelCreating` executada pelo framework. Esse despacho conforme o tipo do objeto é uma forma de polimorfismo.

## 4. Consultas

**LINQ** permite expressar filtros, projeções e agrupamentos em C#. `IEnumerable<T>` representa uma sequência percorrível, inclusive de forma adiada. `IQueryable<T>` também guarda uma expressão que um provedor pode traduzir. No EF Core, aplicar filtros antes de `ToListAsync()` permite que o SQL Server filtre os registros antes da transferência.

| Operação | Como usar | Analogia em SQL |
|---|---|---|
| `Where(r => r.ZooId == zooId)` | Restringir aos recintos do jogador | `WHERE` |
| `Select(r => r.Id)` | Projetar só o identificador | `SELECT Id` |
| `OrderBy(e => e.Nome)` | Definir uma ordem de apresentação | `ORDER BY` |
| `AnyAsync(...)` | Verificar existência quando só interessa sim ou não | `EXISTS` |
| `CountAsync(...)` | Pedir ao banco a quantidade de registros | `COUNT(*)` |
| `ToList()` e `ToListAsync()` | Executar a consulta e materializar uma lista, de forma síncrona ou assíncrona | Ler as linhas do resultado |
| `ToQueryString()` | Inspecionar o SQL de uma consulta antes de executá-la | Examinar o comando gerado |
| `FindAsync(id)` | Buscar pela chave primária, consultando primeiro as entidades rastreadas | Pode evitar uma ida ao banco |

### First ou Single?

| Método | Zero registros | Um registro | Dois ou mais |
|---|---|---|---|
| `FirstAsync()` | Exceção | Retorna o registro | Retorna o primeiro |
| `FirstOrDefaultAsync()` | Padrão do tipo | Retorna o registro | Retorna o primeiro |
| `SingleAsync()` | Exceção | Retorna o registro | Exceção |
| `SingleOrDefaultAsync()` | Padrão do tipo | Retorna o registro | Exceção |

**Exemplo do projeto.** O [serviço de desenvolvimento](DinoZoo.Api/Services/ZooAtualDevService.cs) busca o ID pelo nome. Com `Select(z => z.Id)`, o padrão é `0`. A projeção para `int?` permite identificar a ausência de um registro pelo valor `null`.

```csharp
var zooId = await _context.Zoos
    .Where(z => z.Nome == zooNome)
    .Select(z => (int?)z.Id)
    .SingleOrDefaultAsync();

if (zooId == null)
    throw new InvalidOperationException("Zoo não existe");

return zooId.Value;
```

O `if` interrompe a execução quando falta o ID. A variável continua sendo `int?`, e `.Value` extrai o `int` exigido pelo contrato `Task<int>`. Uma forma equivalente é `return zooId ?? throw new InvalidOperationException("Zoo não existe");`.

Sem `OrderBy`, o primeiro registro não tem ordem garantida. `SingleOrDefaultAsync` detecta duplicidade durante a leitura. Uma restrição de unicidade no banco impediria as duplicatas na gravação.

### A contagem acontece onde?

No [RecintoService](DinoZoo.Api/Services/RecintoService.cs), esta projeção ilustra o uso de navegações dentro da consulta.

```csharp
var consulta = _context.RecintosZoo
    .Where(r => r.ZooId == zooId)
    .Select(r => new
    {
        r.Id,
        r.TipoRecinto.Nome,
        Ocupacao = r.Dinossauros.Count
    });
```

O EF Core pode traduzir a navegação para uma junção e a contagem para uma subconsulta. Um recinto vazio deve aparecer com ocupação zero. Em SQL escrito à mão com `LEFT JOIN`, `COUNT(d.Id)` ignora o ID nulo da linha sem dinossauro. Já `COUNT(*)` contaria essa linha.

Depois de materializar o recinto, `recinto.Dinossauros.Count` conta os objetos da coleção em memória. Ela pode estar incompleta. Use `Include` quando precisar carregar entidades relacionadas. Para responder com poucos campos, prefira projetar diretamente no DTO.

### Navegação opcional e operador ternário

Na projeção de dinossauros, `d.RecintoZoo != null ? d.RecintoZoo.TipoRecinto.Nome : null` verifica o recinto antes de acessar seu tipo. Testar apenas o nome exigia passar por `RecintoZoo` antes de saber se ele existia, gerando o aviso `CS8602`.

Nos testes de `GET /dinossauros/{id}` com e sem recinto, a troca da condição eliminou o aviso e manteve o mesmo SQL. Os dois `LEFT JOIN` preservam o dinossauro sem recinto. Nesse caso, a coluna `[t].[Nome]` já retorna `NULL`, e o EF Core pôde selecioná-la diretamente, sem `CASE WHEN`.

### Any dentro de uma projeção

Ao consultar o recinto de destino, filtre por ID do recinto e do zoo antes de montar o tipo anônimo. Dentro do `Select`, a propriedade `PossuiOutraEspecie = r.Dinossauros.Any(d => d.EspecieId != dino.EspecieId)` indica se algum ocupante tem espécie diferente da do animal em movimento. Em um recinto vazio, o resultado é `false`.

O `Any()` faz parte da expressão que o EF Core pode traduzir para `EXISTS`. O `FirstOrDefaultAsync()` executa a consulta inteira de forma assíncrona. Já `AnyAsync()` serve quando a própria resposta final da consulta é um booleano, como na verificação da existência do zoo.

## 5. Persistência

### using, IDisposable e IAsyncDisposable

Em `using DinoZoo.Api.Data;`, o `using` importa um namespace. Em `using var leitor = File.OpenText(caminho);`, o compilador garante a chamada a `Dispose()` ao sair do escopo. A interface `IDisposable` define esse método síncrono. A interface `IAsyncDisposable` define `ValueTask DisposeAsync()`, que permite aguardar a liberação do recurso com `await using`.

Em `await using var transacao = await _context.Database.BeginTransactionAsync();`, o `await` da direita aguarda a abertura. O da esquerda aguarda o descarte ao sair do escopo, inclusive por retorno antecipado ou exceção. Pense em um `try/finally` com `await transacao.DisposeAsync()` no `finally`.

No SQL Server, descartar uma transação ativa sem confirmação desfaz as alterações pendentes. No caminho de sucesso, chame `CommitAsync()` depois de `SaveChangesAsync()`. O serviço descarta a transação que abriu. A injeção de dependência gerencia o ciclo de vida do contexto recebido pelo construtor.

### FromSql e FormattableString

O tipo esperado pelo C# muda o resultado da interpolação. Com `int id = 4;`, a expressão `var texto = $"WHERE Id = {id}";` produz a string pronta `WHERE Id = 4`. Com `FormattableString filtro = $"WHERE Id = {id}";`, `filtro.Format` contém `WHERE Id = {0}` e `filtro.GetArgument(0)` contém o inteiro 4.

O [FromSql do EF Core](https://learn.microsoft.com/pt-br/ef/core/querying/sql-queries) recebe `FormattableString`, preservando a separação entre SQL e valores. Passe a interpolação diretamente ou declare a variável como `FormattableString`. Use parâmetros para valores e mantenha os nomes de tabelas e colunas fixos no SQL.

### Bloqueio do recinto de destino no SQL Server

O `MoverDinossauroAsync` inicia uma transação e consulta o recinto por `dto.RecintoZooId` e `zooId` com `UPDLOCK, ROWLOCK`. O parâmetro `id` identifica o dinossauro. Usá-lo no bloqueio fazia dois animais disputando a mesma vaga bloquearem registros diferentes. Se o destino existe, o serviço verifica a ocupação e as espécies antes de salvar e confirmar a transação.

Nos dois testes simultâneos no LocalDB, a segunda consulta aguardou a primeira transação mesmo com `AsNoTracking()`. Na disputa pela última vaga, o recinto terminou com três animais em três vagas. Na disputa por um recinto vazio, entrou uma única espécie. Todas as operações que adicionam animais precisam seguir o mesmo protocolo.

`ROWLOCK` solicita granularidade de linha. O SQL Server pode bloquear uma chave de índice, e outros bloqueios ainda podem ocorrer. Consulte a [documentação de dicas de tabela](https://learn.microsoft.com/pt-br/sql/t-sql/queries/hints-transact-sql-table).

### Validações simultâneas na movimentação

No teste com transação explícita e sem bloqueio do destino, o retorno antecipado por recinto inexistente deixou `Database.CurrentTransaction` nulo. As duas disputas simultâneas ainda violaram as regras. Encerrar a transação corretamente e coordenar o acesso ao destino são problemas distintos.

Uma transação começa com `BEGIN TRANSACTION`. O `COMMIT` confirma as alterações e o `ROLLBACK` as desfaz. No DinoZoo, a **atomicidade** garante que as gravações da movimentação sejam confirmadas ou desfeitas em conjunto. O **isolamento** determina como as operações simultâneas podem interferir nas leituras e gravações umas das outras.

Com `READ COMMITTED`, duas transações podem ler a mesma ocupação já confirmada antes de qualquer uma gravar. Iniciar a transação antes da contagem é parte da solução quando usamos o isolamento para proteger a leitura. Também precisamos escolher como coordenar o acesso ao recinto.

Em `MoverDinossauroAsync`, o EF Core envia `COUNT(*)` e `EXISTS` na mesma consulta de destino, correlacionados pelo ID do recinto e do zoo. A gravação acontece depois. No LocalDB, duas operações leram a ocupação de 2/3 antes de salvar e ambas foram aceitas, chegando a 4/3. Em outro teste, duas espécies entraram no mesmo recinto vazio.

A verificação `Quantidade >= Capacidade` vale para o estado lido. Para preservar a regra sob concorrência, é preciso coordenar a leitura e a gravação entre operações que disputam o mesmo destino. A transação automática de `SaveChangesAsync()` não inclui a consulta anterior.

**ORM** é o mapeamento entre objetos e dados relacionais. No modelo Code First, as classes e configurações orientam o esquema. Uma migration descreve a evolução desse esquema.

### Como ler a Fluent API

| Método | Papel no Dino Zoo |
|---|---|
| `Entity<T>()`, `Property()`, `HasMaxLength(50)` | Escolhem uma entidade, apontam uma propriedade e limitam o tamanho do nome. |
| `HasOne()` e `WithMany()` | Ligam a referência ao recinto com a coleção de dinossauros do recinto. |
| `HasForeignKey()` | Indica as colunas que apontam para outro registro. |
| `HasPrincipalKey()` | Seleciona a chave de destino. É importante quando a referência usa uma chave alternativa. |
| `OnDelete(DeleteBehavior.NoAction)` | Evita a exclusão em cascata no banco. A aplicação ainda precisa tratar os vínculos ao desativar registros. |

A FK composta liga `Dinossauros (RecintoZooId, ZooId)` a `RecintosZoo (Id, ZooId)`. Se o animal pertence ao zoo 1 e o recinto 10 pertence ao zoo 2, o par (10, 1) é inválido. Com `RecintoZooId` nulo, o animal continua pertencendo ao zoo sem ocupar recinto.

### Da memória ao INSERT

```csharp
var recinto = new RecintoZoo { ZooId = zooId, TipoRecintoId = tipoRecinto.Id };
_context.RecintosZoo.Add(recinto);
await _context.SaveChangesAsync();
var idGerado = recinto.Id;
```

1. `DbSet<T>` é a entrada para consultas e operações sobre entidades do contexto.
2. `Add` marca a entidade como `Added` no **Change Tracker**. O retorno é uma entrada de rastreamento, não o ID.
3. `SaveChangesAsync` persiste as alterações pendentes. Depois do sucesso, o objeto recebe o ID gerado pelo SQL Server.
4. O serviço usa o ID ao montar a resposta. Um recinto recém-criado tem ocupação zero.

**Rastreamento.** `AsNoTracking()` é útil ao ler uma entidade que não será alterada. Em consultas rastreadas, a resolução de identidade permite reutilizar a instância de uma chave. O EF Core também conecta navegações entre objetos já rastreados, comportamento conhecido como *relationship fixup*.

**Histórico.** Uma exclusão física usa `DELETE`. A exclusão lógica altera um campo por `UPDATE`. A venda de um dinossauro foi discutida como uma futura mudança de estado, com registro financeiro separado.

## 6. Coleções e desempenho

| Estrutura | Escolha quando precisar de… | Exemplo |
|---|---|---|
| `List<T>` | Sequência ordenada por posição e acesso por índice | Lista de DTOs de resposta |
| `HashSet<T>` | Elementos únicos e verificações frequentes de existência | Nomes já cadastrados |
| `Dictionary<TKey, TValue>` | Um valor por chave | ID da espécie → lista de animais |
| `ToLookup` | Vários valores por chave | Agrupar por espécie e receber uma sequência vazia quando a chave faltar |

`Contains` procura um valor. `TryGetValue` indica se uma chave existe e devolve seu valor via `out`. `GroupBy` cria grupos, e `ToDictionary` pode indexá-los por chave.

### Por que o seed usa dois métodos chamados Add?

No [CatalogoSeed](DinoZoo.Api/Data/CatalogoSeed.cs), o primeiro `Add` testa um nome e o segundo registra um objeto.

```csharp
if (nomesExistentes.Add(especie.Nome))
{
    context.Especies.Add(especie);
}
```

- `Select` busca só os nomes. `ToHashSet(StringComparer.OrdinalIgnoreCase)` cria um conjunto que ignora diferenças de maiúsculas e minúsculas.
- `HashSet.Add` retorna `true` para um nome novo e `false` para um nome já visto, inclusive na mesma execução.
- `DbSet.Add` agenda a inserção. `AddRange` registra várias entidades. O seed chama `SaveChanges()` depois de preparar os catálogos.
- `UseSeeding` registra a rotina síncrona. Executar `database update` duas vezes manteve 13 espécies e 6 tipos de recinto no teste do projeto. Essa repetibilidade é um exemplo de **idempotência**.
- O nome do recinto inclui a capacidade. Mudar a grafia pode gerar outro cadastro. O conjunto em memória não garante unicidade entre processos concorrentes.

**Big O** descreve como o custo cresce. Para comparar n nomes do catálogo com m nomes do banco, buscar em uma lista para cada nome pode custar O(n × m). Construir o conjunto e consultá-lo custa O(n + m) em média para nomes de tamanho limitado, com memória adicional. A busca no conjunto custa O(1) em média. Dois loops aninhados também podem ser lineares quando cada item pertence a um único grupo visitado uma vez.

## 7. Validação e resultados

### Alvo de um atributo em records posicionais

No [MoverDinossauroDto](DinoZoo.Api/DTOs/MoverDinossauroDto.cs), o compilador cria um parâmetro do construtor e uma propriedade pública com o mesmo nome. O prefixo `property:` direciona o atributo à propriedade gerada. Sem prefixo, o atributo nessa posição vai para o parâmetro, como se escrevêssemos `param:`.

- `[property: JsonRequired]` permite que o System.Text.Json exija a presença do campo no JSON. Assim, `{}` falha na desserialização.
- `int?` permite receber `{"recintoZooId": null}` para retirar o animal do recinto.
- `[Range(1, int.MaxValue)]` fica no parâmetro, onde o MVC procura a validação do record posicional. Aceita `null` e rejeita zero e negativos.

O alvo do atributo independe da ordem das linhas. `property:` também não define o nome da chave JSON. Na configuração web do projeto, a propriedade C# `RecintoZooId` corresponde a `recintoZooId` no JSON.

| Situação | Onde tratar | Recurso |
|---|---|---|
| O cliente envia um ID negativo | [DTO de entrada](DinoZoo.Api/DTOs/AdquirirRecintoDto.cs) | `[Range(1, int.MaxValue)]` restringe o intervalo de entrada. |
| O ID é positivo, mas o tipo de recinto não existe | Serviço | `Resultado<T>.Falha(mensagem, TipoErro.Validacao)` identifica uma falha prevista. |
| O recinto foi salvo | Serviço | `Resultado<T>.Ok(dto)` devolve os dados para o controller. |
| A configuração de desenvolvimento está vazia | Serviço de identificação | `string.IsNullOrWhiteSpace` identifica nulo, vazio ou espaços. A exceção indica um problema de configuração. |

[Resultado<T>](DinoZoo.Api/Common/Resultado.cs) usa um construtor privado e métodos fábrica estáticos. `where T : class` restringe os dados a tipos por referência. `ThrowIfNull` protege o sucesso sem dados e `ThrowIfNullOrWhiteSpace` impede uma falha sem mensagem. Uma verificação que interrompe cedo um fluxo inválido é uma *guard clause*.

O controller traduz os resultados para HTTP. A convenção planejada usa **200** para consulta, **201** com `Location` para criação, **400** para entrada inválida, **401** para ausência de autenticação válida, **403** para falta de permissão, **404** para recurso não encontrado e **409** para conflito com o estado atual.

### Por que a categoria do erro é anulável?

Em um sucesso, `Erro` e `TipoErro` ficam nulos. Em uma falha, `Dados` fica nulo e a assinatura `Falha(string erro, TipoErro tipo)` exige uma categoria. O [enum TipoErro](DinoZoo.Api/Common/TipoErro.cs) permite ao controller escolher o status HTTP sem comparar textos. O mapeamento planejado é `Validacao` → 400, `NaoEncontrado` → 404 e `Conflito` → 409.

Ao adicionar um argumento obrigatório, as chamadas antigas passam a gerar o erro de compilação `CS7036`. Cada chamada precisa informar qual categoria descreve aquela falha.

### Duas formas de escolher a resposta HTTP

O [RecintosController](DinoZoo.Api/Controllers/RecintosController.cs) usa o `switch` tradicional. Cada `case` executa instruções e pode ter seu próprio `return`. A expressão `switch` produz um valor, que pode ser devolvido com um único `return`. Exemplo equivalente para as falhas:

```csharp
return resultado.TipoErro switch
{
    TipoErro.Validacao => BadRequest(resultado.Erro),
    TipoErro.NaoEncontrado => NotFound(resultado.Erro),
    TipoErro.Conflito => Conflict(resultado.Erro),
    _ => StatusCode(500)
};
```

Aqui, `_` cobre qualquer valor restante, inclusive `null`. O código 500 indica uma falha inesperada no mapeamento.

### Como ligar a criação à consulta individual

O [RecintosController](DinoZoo.Api/Controllers/RecintosController.cs) usa `CreatedAtAction(nameof(ObterRecinto), new { id = resultado.Dados!.Id }, resultado.Dados)`. O primeiro argumento identifica a ação de consulta, o segundo preenche o parâmetro da rota e o terceiro fornece o corpo da resposta 201.

**Como conferir o fluxo em desenvolvimento**

1. Consulte `GET /recintos` e anote o total. Escolha um tipo em `GET /catalogo/recintos`.
2. Envie `POST /recintos` com o JSON `{"tipoRecintoId": 2}` se o tipo 2 existir. Cada POST válido cria um novo recinto.
3. Confira o status 201 e siga o endereço do cabeçalho `Location` com GET. A resposta deve ser 200 com os mesmos dados da criação, se o recinto ainda não mudou.
4. Consulte a lista de novo. Ela deve ter um item a mais, com o ID adquirido e ocupação zero.

No teste local, o tipo 2 gerou o recinto 1. Por isso o endereço terminou em `/recintos/1`. Os IDs podem variar entre bancos.

O parâmetro `id` vem da rota. O `zooId` vem do serviço que identifica o jogador. Filtrar pelos dois na mesma consulta permite devolver 404 tanto para um recinto inexistente quanto para um recinto de outro zoo.

## 8. Ferramentas

### Configuração local

`IConfiguration` reúne valores de arquivos, User Secrets, variáveis de ambiente e outras fontes. `Desenvolvimento:NomeZoo` percorre dois níveis do JSON. O nome da seção sozinho não seleciona o ambiente. O registro de `ZooAtualDevService` é condicionado por `builder.Environment.IsDevelopment()`.

| Recurso | Uso |
|---|---|
| `GetValue<int?>("Chave")` | Lê um inteiro e permite distinguir chave ausente de zero. |
| `GetSection("Desenvolvimento")` | Acessa um grupo de configurações. |
| `GetConnectionString("DefaultConnection")` | Lê `ConnectionStrings:DefaultConnection`. As credenciais locais ficam fora do Git, em User Secrets. |
| Visual Studio | F12 abre a definição. Ctrl + Shift + Espaço mostra assinaturas e sobrecargas. |
| SQL Server Management Studio (SSMS) | Permite inspecionar tabelas, índices e restrições e conferir as contagens do seed. |

### Como o zoológico de desenvolvimento será escolhido

1. **Ao iniciar a API**, os perfis locais `http` e `https` de [launchSettings.json](DinoZoo.Api/Properties/launchSettings.json) definem `ASPNETCORE_ENVIRONMENT` como `Development`. O builder lê [appsettings.json](DinoZoo.Api/appsettings.json) e sobrepõe as chaves presentes em [appsettings.Development.json](DinoZoo.Api/appsettings.Development.json). A chave `Desenvolvimento:NomeZoo` fica no arquivo específico de desenvolvimento.
2. **Ao registrar os serviços**, `IsDevelopment()` permite associar `IZooAtualService` a `ZooAtualDevService`. O registro não consulta o banco.
3. **Na preparação do banco**, o [ZooDesenvolvimentoSeed](DinoZoo.Api/Data/ZooDesenvolvimentoSeed.cs) valida o nome e usa `if (context.Zoos.Any(z => z.Nome == nomeZoo)) return;`. Esse retorno antecipado (*early return*) encerra o método quando o zoo já existe. Assim, só chega a `Add` e `SaveChanges` quando precisa cadastrar o zoo. O `UseSeeding` chama esse método apenas quando `builder.Environment.IsDevelopment()` é verdadeiro. A carga do catálogo é independente.
4. **Durante uma requisição**, o catálogo é comum a todos. Para listar recintos adquiridos, o futuro controller pedirá `IZooAtualService` ao contêiner e chamará `ObterZooIdAsync()`. Só essa chamada fará a busca do ID pelo nome. Os perfis de inicialização da API não garantem o ambiente de comandos externos.

Fora de Development, o serviço de teste fica sem registro. A implementação que identificará o jogador autenticado está prevista para a Fase 5.

**Teste de idempotência no SQL Server.** Com a conexão local configurada, execute duas vezes `dotnet ef database update --project DinoZoo.Api -- --environment Development`. Confira antes e depois de cada execução:

```sql
SELECT Id, Nome FROM dbo.Zoos WHERE Nome = N'Zoo Desenvolvimento';
```

No teste do projeto, a tabela começou vazia. A primeira execução criou um zoológico e a segunda manteve o mesmo ID. O log do EF Core mostrou como o `Any()` foi traduzido em `EXISTS`. Ao encontrar o nome na segunda execução, o seed retornou sem executar outro `INSERT`. O valor numérico do ID pode variar entre bancos.

### Terminal na raiz da solução

| Comando | Efeito |
|---|---|
| `dotnet tool restore` | Restaura as ferramentas locais de [dotnet-tools.json](dotnet-tools.json). |
| `dotnet build DinoZoo.Api` | Compila a API. Uma compilação válida ainda precisa de testes de comportamento. |
| `dotnet run --project DinoZoo.Api` | Inicia a API no ambiente configurado. |
| `dotnet ef migrations add NomeDaMudanca --project DinoZoo.Api` | Compara o modelo atual com o snapshot e gera uma migration. |
| `dotnet ef migrations script --project DinoZoo.Api` | Produz SQL para revisão sem aplicá-lo. |
| `dotnet ef migrations remove --project DinoZoo.Api` | Remove a última migration local ainda não aplicada e atualiza o snapshot. Evite reescrever migrations compartilhadas. |
| `dotnet ef database update --project DinoZoo.Api` | Aplica migrations pendentes ao banco configurado e executa o seed. Confira o destino antes de executar. |

Na [migration inicial](DinoZoo.Api/Migrations/20261217201033_InitialCreate.cs), `Up` descreve o avanço do esquema e `Down` descreve a reversão. A reversão pode apagar dados. O [snapshot](DinoZoo.Api/Migrations/DinoZooContextModelSnapshot.cs) registra o modelo no código. A tabela `__EFMigrationsHistory` registra as migrations aplicadas em cada banco.

### Git

| Comando | Pergunta que responde ou ação que realiza |
|---|---|
| `git status -sb` | Qual é a branch e quais arquivos mudaram? |
| `git diff` | O que mudou fora da seleção para o commit? |
| `git add -- caminho` | Seleciona a versão atual do arquivo. |
| `git diff --cached` | O que entrará no próximo commit? |
| `git commit -m "Mensagem"` | Grava a seleção no histórico local. |
| `git push origin main` | Envia os commits da branch main ao remoto origin. |
| `git log -1 --oneline` | Qual é o último commit local? |

## 9. DRY e refatoração

**DRY (Don't Repeat Yourself)** recomenda manter cada regra em um lugar de referência. Uma pergunta ajuda a decidir quando extrair um trecho comum. Se a regra mudar, seria um erro atualizar apenas uma das cópias?

| Caso no Dino Zoo | O que compartilhar | O que manter separado |
|---|---|---|
| [RecintosController](DinoZoo.Api/Controllers/RecintosController.cs) | Conversão de cada `TipoErro` em resposta HTTP | O GET retorna 200. O POST retorna 201 com `Location`. |
| [RecintoService](DinoZoo.Api/Services/RecintoService.cs) | Projeção dos oito campos do DTO, incluindo o cálculo da ocupação | A listagem devolve vários itens. A consulta individual filtra também pelo ID e trata a ausência. |

**Refatorar** é mudar a organização interna preservando o comportamento observável. No controller, um método privado pode concentrar o `switch`. No serviço, uma opção é receber uma consulta já filtrada e devolver um `IQueryable<RecintoRespostaDto>` com o `Select`. Assim cada operação escolhe quando executar a consulta. Preserve o filtro por zoo nas duas consultas e verifique o SQL gerado.

**Extract Method e acoplamento.** Extrair o `switch` para `TratarErro` dá ao GET e ao POST uma única regra de conversão para HTTP. Receber `Resultado<T>` mantém a categoria e a mensagem juntas. Receber apenas `TipoErro? tipoErro` e `string? mensagem` deixa explícito o que o método usa e elimina a dependência de `Resultado<T>`. Nesse caso, quem chama deve passar os dois valores do mesmo resultado após verificar a falha.

### Herança nos controllers

Se `TratarErro` ficar em `RecintosController`, mudar de `private` para `protected` ainda deixa o método fora do alcance de `DinossaurosController`. Para compartilhar a implementação, os dois podem herdar de `ApiControllerBase`, que por sua vez herda de `ControllerBase`. Declare `TratarErro` como `protected` nessa classe intermediária. Assim, cada controller pode chamá-lo diretamente e a classe intermediária continua tendo acesso a `BadRequest()` e `NotFound()`.

### Projeção reutilizável com Expression

Uma alternativa ao método que recebe um `IQueryable` é extrair a própria lambda do `Select`. Um `Func<RecintoZoo, RecintoRespostaDto>` representa código executável. Um `Expression<Func<RecintoZoo, RecintoRespostaDto>>` guarda a estrutura da expressão para que o EF Core possa examiná-la. O namespace é `System.Linq.Expressions`.

Em `.Select(ProjecaoRecinto)`, passe a expressão diretamente. Assim, o EF Core consegue ver os acessos a `r.TipoRecinto.Nome` e `r.Dinossauros.Count`. Chamar `.Compile()` cria um delegate e pode deslocar a projeção para a memória. Para investigar, use `ToQueryString()` na consulta antes de executá-la e procure o filtro por zoo e a contagem no SQL.

**O que observamos no DinoZoo.** Ao extrair `ProjecaoRecinto`, os dois métodos mantiveram o mesmo SQL e os mesmos parâmetros que geravam antes. A consulta usa `INNER JOIN` para buscar o tipo de recinto e `COUNT(*)` para contar os dinossauros pelo par de chaves do recinto e do zoo. A consulta individual também usa `TOP(1)`. Para observar esse detalhe de `FirstOrDefaultAsync()`, capture o comando com um interceptor ou pelo log do EF Core. O `ToQueryString()` chamado antes desse método mostra apenas a consulta construída até aquele ponto.

**Como conferir.** Compare status, corpo e cabeçalho `Location` antes e depois. Teste um recinto vazio, um ocupado e um de outro zoo. O último deve continuar retornando 404.

## 10. Sorteio e arredondamento

Em `SortearSexo()`, `Random.Shared.Next(0, 2)` inclui o limite inferior e exclui o superior. Os resultados possíveis são 0 e 1. A conversão explícita `(SexoDino)valor` associa esses números a `Macho` e `Femea`. O cast permite valores sem nome no enum, por isso o intervalo do sorteio precisa corresponder aos valores definidos.

`Random.Shared.NextDouble()` sorteia uma fração entre 0 (inclusive) e 1 (exclusive). Para aplicar essa fração à faixa da espécie, use `minimo + fracao * (maximo - minimo)`. Se o tamanho varia de 10 a 13 metros e a fração é 0,75, o resultado é 12,25 metros.

Use `Math.Round(resultado, 2)` no final do cálculo. Arredondar a fração antes da multiplicação reduziria a variedade dos valores. Mesmo que a fração seja menor que 1, um tamanho de 12,999 m pode chegar ao máximo de 13 m após o arredondamento.

Para acompanhar os marcos do projeto, consulte o [resumo de progresso](resumo-progresso-dino-zoo.md).
