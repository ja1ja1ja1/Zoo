# Dino Zoo Manager — Progresso do projeto

**18/12/2026 · Fase 2 concluída · Próxima etapa: Cadastro**

A API já possui um banco SQL Server com 13 espécies e 6 tipos de recinto. O catálogo foi carregado pelo EF Core. A próxima entrega será disponibilizar esses dados por HTTP.

## Marcos concluídos

| Fase | Entrega | Evidência |
|---|---|---|
| 0 — Planejamento | Definição do MVP, das regras de movimentação e das rotas de Cadastro | Escopo organizado em Cadastro, Economia, Tarefas e Agenda |
| 1 — Fundamentos | Solução .NET 10, API ASP.NET Core com controllers e OpenAPI em desenvolvimento | API executada localmente com o exemplo WeatherForecast |
| 2 — Persistência | EF Core 10.0.16, SQL Server, migration e carga inicial | Tabelas criadas e contagens verificadas após duas execuções |

## Como o modelo protege os dados

O catálogo reúne `Especie` e `TipoRecinto`. Cada `Zoo` possui seus próprios registros de `Dinossauro` e `RecintoZoo`. Um tipo de recinto descreve uma opção do catálogo. Um recinto adquirido pertence a um zoológico específico.

- **Vínculo com o zoo.** A chave estrangeira composta em `Dinossauros (RecintoZooId, ZooId)` referencia `RecintosZoo (Id, ZooId)`. Isso impede alocar um animal no recinto de outro zoo. O campo `RecintoZooId` aceita nulo para animais ainda sem recinto.
- **Exclusões.** As cinco relações usam `DeleteBehavior.NoAction`. O SQL gerado não contém exclusões em cascata. A preservação de histórico por mudança de estado ainda depende das regras da aplicação.
- **Campos.** Os quatro nomes têm limite de 50 caracteres. Alimentação, ambiente, sexo, clima e vegetação usam enums com valores numéricos explícitos.

O [DinoZooContext](DinoZoo.Api/Data/DinoZooContext.cs) concentra o mapeamento. A [migration inicial](DinoZoo.Api/Migrations/20261217201033_InitialCreate.cs) registra o esquema aplicado. O [Program.cs](DinoZoo.Api/Program.cs) registra o contexto por requisição e configura o `UseSeeding`. O ambiente local lê a conexão `DefaultConnection` dos User Secrets.

## Catálogo inicial

| Ambiente | Espécies | Tipo de recinto | Capacidades disponíveis |
|---|---:|---|---|
| Terrestre | 9 | Planície arborizada | 3 e 6 |
| Aquático | 2 | Lagoa com margens secas | 3 e 6 |
| Aéreo | 2 | Viveiro florestal | 3 e 6 |

O [CatalogoSeed](DinoZoo.Api/Data/CatalogoSeed.cs) consulta os nomes existentes de cada catálogo e os organiza em conjuntos `HashSet<string>`. A comparação ignora diferenças de maiúsculas e minúsculas. Quando `Add` retorna `true`, o nome é novo e o método registra a entidade para inserção. Uma chamada a `SaveChanges()` persiste as alterações dos dois catálogos.

### Verificação de idempotência

| Momento | Espécies | Tipos de recinto |
|---|---:|---:|
| Antes da carga | 0 | 0 |
| Após a primeira execução | 13 | 6 |
| Após a segunda execução | 13 | 6 |

João confirmou as contagens no SQL Server. O teste mostrou que repetir a carga com o mesmo catálogo manteve os totais. Ele não verificou execuções simultâneas nem alterações nos nomes.

Para conferir as quantidades novamente no SSMS, use esta consulta de leitura no banco `DinoZoo`.

```sql
SELECT COUNT(*) AS TotalEspecies FROM dbo.Especies;
SELECT COUNT(*) AS TotalTiposRecinto FROM dbo.TiposRecintos;
```

## Aprendizados para aplicar no Cadastro

- **Consultas.** Projetar apenas os campos necessários e aplicar filtros antes de materializar os resultados. Uma coleção de navegação pode estar parcialmente carregada.
- **Estruturas de dados.** Usar `HashSet` para verificar existência e considerar `Dictionary` ou `Lookup` para recuperar grupos por chave. Analisar o custo pelo trabalho feito em cada iteração.
- **C# e EF Core.** Relacionar herança, `base` e `override` com a configuração do contexto. Reconhecer os delegates usados na configuração dos serviços e da carga inicial.

## Fase 3 — Plano de trabalho

1. Implementar `GET /catalogo/especies` com DTO e projeção assíncrona. Verificar o SQL gerado e conferir as 13 espécies na resposta HTTP 200 da base inicial.
2. Expor os seis tipos de recinto em `GET /catalogo/recintos` e configurar a interface de testes da API.
3. Definir como simular o zoo do jogador no ambiente de desenvolvimento até a autenticação JWT da Fase 5.
4. Implementar aquisição e listagem de recintos e dinossauros. Validar os dados recebidos e sortear no servidor os atributos previstos para o animal.
5. Testar a movimentação entre recintos, incluindo habitat incompatível, lotação, mistura de espécies e acesso a outro zoo.

**Revisão no encerramento da fase.** Decidir quais atributos distinguem dois tipos de recinto antes de definir uma restrição de unicidade. A comparação atual do catálogo usa o nome com a capacidade.

