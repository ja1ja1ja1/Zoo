# DinoZoo — Plano de testes unitários

Este catálogo acompanha as funcionalidades já implementadas. Cada caixa representa um teste automatizado a criar. Os testes manuais feitos durante a mentoria ajudam a escolher os cenários, mas não marcam caixas como concluídas.

**Comece por `Resultado<T>`**, que exercita regras simples de C#. Depois, teste o mapeamento de erros e os controllers com serviços simulados. Ao preparar os testes com banco, priorize o isolamento entre zoológicos.

## Como manter este arquivo

- Ao confirmar uma implementação, adicione os cenários de sucesso, falha e limite na seção do componente. Use nomes C# no formato `Metodo_Cenario_ResultadoEsperado`.
- Ao mudar uma regra, reescreva os casos afetados e desmarque os que precisam de ajuste. Se apenas o código interno mudou, preserve os testes que continuam descrevendo o comportamento esperado.
- Ao remover uma funcionalidade, remova os casos exclusivos dela. Se um erro for corrigido, inclua um caso que falharia antes da correção.
- Marque `[x]` quando o teste automatizado existir e passar. Acrescente um link relativo para o arquivo de teste. Mantenha os casos concluídos enquanto a regra existir.
- Use um teste parametrizado para variações da mesma regra. Não dependa da ordem dos resultados quando a consulta não definir ordenação.

## 1. Testes unitários

Exercite uma unidade por vez, sem HTTP ou banco real. Nos controllers, simule as interfaces injetadas e verifique tanto os argumentos recebidos pelos serviços quanto a resposta da ação.

### Resultado<T>

[Resultado.cs](DinoZoo.Api/Common/Resultado.cs)

- [ ] `Ok_DadosValidos_RetornaSucessoComDadosSemErroNemTipo`
- [ ] `Ok_DadosNulos_LancaArgumentNullException`
- [ ] `Falha_ErroValido_PreservaMensagemETipoSemDados` — cobrir os três valores de `TipoErro` e conferir `Sucesso == false`.
- [ ] `Falha_MensagemNula_LancaArgumentNullException`
- [ ] `Falha_MensagemVaziaOuApenasEspacos_LancaArgumentException`

### ApiControllerBase

[ApiControllerBase.cs](DinoZoo.Api/Controllers/ApiControllerBase.cs) — use uma subclasse de teste para chamar o método protegido.

- [ ] `TratarErro_Validacao_Retorna400ComMensagem`
- [ ] `TratarErro_NaoEncontrado_Retorna404ComMensagem`
- [ ] `TratarErro_Conflito_Retorna409ComMensagem`
- [ ] `TratarErro_TipoNuloOuDesconhecido_Retorna500`

### Validação dos DTOs de entrada

Os atributos destes records estão nos parâmetros do construtor. Para testar a regra isolada, leia os atributos desses parâmetros e aplique-os aos valores de entrada. A resposta HTTP automática pertence à seção 3.

[AdquirirDinossauroDto.cs](DinoZoo.Api/DTOs/AdquirirDinossauroDto.cs)

- [ ] `Nome_NuloVazioOuApenasEspacos_RejeitaComMensagemDeObrigatoriedade`
- [ ] `Nome_ComUmOuCinquentaCaracteres_Aceita`
- [ ] `Nome_ComCinquentaEUmCaracteres_RejeitaComMensagemDeLimite`
- [ ] `EspecieId_ZeroOuNegativo_RejeitaComMensagemDeIdentificadorPositivo`
- [ ] `EspecieId_UmOuIntMaxValue_Aceita`

[AdquirirRecintoDto.cs](DinoZoo.Api/DTOs/AdquirirRecintoDto.cs)

- [ ] `TipoRecintoId_ZeroOuNegativo_RejeitaComMensagemDeIdentificadorPositivo`
- [ ] `TipoRecintoId_UmOuIntMaxValue_Aceita`

[MoverDinossauroDto.cs](DinoZoo.Api/DTOs/MoverDinossauroDto.cs)

- [ ] `RecintoZooId_Nulo_AceitaRetirada`
- [ ] `RecintoZooId_ZeroOuNegativo_RejeitaComMensagemDeIdentificadorPositivo`
- [ ] `RecintoZooId_UmOuIntMaxValue_Aceita`
- [ ] `DesserializarMoverDinossauroDto_CampoOmitido_LancaJsonException` — usar as opções web do System.Text.Json.
- [ ] `DesserializarMoverDinossauroDto_NuloExplicito_PreservaValorNulo`

### CatalogoController

[CatalogoController.cs](DinoZoo.Api/Controllers/CatalogoController.cs) — execute cada caso com lista vazia e preenchida. Confira que o corpo contém a lista resolvida pelo `await`.

- [ ] `ListarEspecies_ConsultaConcluida_Retorna200ComListaDeEspecies`
- [ ] `ListarRecintos_ConsultaConcluida_Retorna200ComListaDeTipos`

### RecintosController

[RecintosController.cs](DinoZoo.Api/Controllers/RecintosController.cs)

- [ ] `ListarRecintos_ZooAtual_EnviaZooIdAoServicoERetorna200ComLista`
- [ ] `ObterRecinto_Encontrado_EnviaZooIdEIdERetorna200ComRecinto`
- [ ] `ObterRecinto_NaoEncontrado_Retorna404ComMensagemDoServico`
- [ ] `AdquirirRecinto_PedidoValido_EncaminhaZooIdEDtoAoServico`
- [ ] `AdquirirRecinto_Sucesso_Retorna201ComDadosEIdParaObterRecinto`
- [ ] `AdquirirRecinto_ZooOuTipoInexistente_Retorna404ComMensagemDoServico`

### DinossaurosController

[DinossaurosController.cs](DinoZoo.Api/Controllers/DinossaurosController.cs)

- [ ] `MoverDinossauro_PedidoValido_EncaminhaZooAtualIdEDestinoAoServico`
- [ ] `MoverDinossauro_Sucesso_Retorna200ComDtoAtualizado`
- [ ] `MoverDinossauro_Falha_MapeiaTipoErroEPreservaMensagem`

- [ ] `ListarDinossauros_ZooAtual_EnviaZooIdAoServicoERetorna200ComLista`
- [ ] `ObterDinossauro_Encontrado_EnviaZooIdEIdERetorna200ComDinossauro`
- [ ] `ObterDinossauro_NaoEncontrado_Retorna404ComMensagemDoServico`
- [ ] `AdquirirDinossauro_PedidoValido_EncaminhaZooIdEDtoAoServico`
- [ ] `AdquirirDinossauro_Sucesso_Retorna201ComDadosEIdParaObterDinossauro`
- [ ] `AdquirirDinossauro_ZooOuEspecieInexistente_Retorna404ComMensagemDoServico`

### ZooAtualDevService

[ZooAtualDevService.cs](DinoZoo.Api/Services/ZooAtualDevService.cs) — a validação da configuração ocorre antes da consulta. Use configuração em memória e um contexto que não abra conexão.

- [ ] `ObterZooIdAsync_NomeAusenteVazioOuEmBranco_LancaInvalidOperationException`

## 2. Regras de sorteio

[DinossauroService.cs](DinoZoo.Api/Services/DinossauroService.cs) — hoje os sorteios são privados e usam `Random.Shared`. Verifique as faixas pela aquisição. Para testar valores exatos de forma unitária, primeiro permita fornecer uma fonte de números controlada. Evite exigir proporções exatas em sorteios reais ou acessar métodos privados por reflexão.

- [ ] `SortearSexo_Zero_RetornaMacho`
- [ ] `SortearSexo_Um_RetornaFemea`
- [ ] `SortearValor_FracaoZero_RetornaMinimo`
- [ ] `SortearValor_FracaoIntermediaria_EscalaPelaAmplitudeESomaMinimo` — com fração 0,75 e faixa de 10 a 13, esperar 12,25.
- [ ] `SortearValor_LimitesIguais_RetornaValorFixo`
- [ ] `SortearValor_ResultadoComMaisDeDuasCasas_ArredondaAoFinal` — incluir 12,999 arredondado para 13.

## 3. Testes de integração complementares

Estes cenários dependem da execução conjunta do ASP.NET Core, EF Core ou SQL Server. Mantenha-os separados dos unitários para que um serviço simulado não esconda erros de filtro, tradução SQL ou persistência. Use banco descartável e confira os dados gravados com outro contexto.

### Rotas, validação e respostas HTTP

- [ ] `PutRecinto_IdDaRotaZeroOuNegativo_Retorna400`
- [ ] `PutRecinto_CampoOmitidoOuDestinoNaoPositivo_Retorna400SemRemoverVinculo`
- [ ] `PutRecinto_AlocarTransferirERetirar_GetConfirmaDtoEOcupacoes`
- [ ] `PutRecinto_RepetirDestinoOuRetirada_Retorna200SemMudarOcupacao`
- [ ] `PutRecinto_DinossauroOuRecintoDeOutroZoo_Retorna404SemAlterarVinculos`
- [ ] `PutRecinto_HabitatIncompativel_Retorna400EPreservaOrigem`
- [ ] `PutRecinto_OutraEspecieOuLotacao_Retorna409EPreservaOrigem`
- [ ] `PutRecinto_DisputaPorVagaOuEspecie_RetornaUm200EUm409`

- [ ] `GetPorId_TextoNaRota_Retorna404` — recintos e dinossauros.
- [ ] `GetPorId_ZeroOuNegativo_Retorna400SemConsultarBanco` — conferir a mensagem de `id` nas duas rotas.
- [ ] `PostRecintos_TipoOmitidoZeroOuNegativo_Retorna400SemInserir`
- [ ] `PostDinossauros_EspecieOmitidaZeroOuNegativa_Retorna400SemInserir`
- [ ] `PostDinossauros_NomeAusenteEmBrancoOuLongo_Retorna400SemInserir`
- [ ] `PostRecintos_TipoPositivoInexistente_Retorna404` — regressão do antigo 400.
- [ ] `PostDinossauros_EspeciePositivaInexistente_Retorna404`
- [ ] `PostRecintos_Sucesso_LocationLeAoMesmoRecinto`
- [ ] `PostDinossauros_Sucesso_LocationLeAoMesmoDinossauro`
- [ ] `Get_RespostaComEnums_SerializaNomesEmVezDeNumeros`
- [ ] `GetListagem_ZooIdDeTerceiroNaUrl_MantemZooAtual` — testar ambas as listagens.

### Isolamento entre zoológicos

Use dois zoos no mesmo banco. Cadastre IDs intercalados, inclusive dinossauros de nomes iguais, e confira os conjuntos de IDs de cada lado. Uma contagem correta pode esconder registros trocados.

- [ ] `ListarDinossaurosAsync_DoisZoos_RetornaSomenteIdsDoZooAtual`
- [ ] `ListarRecintosAsync_DoisZoos_RetornaSomenteIdsDoZooAtual`
- [ ] `ListarDinossaurosAsync_SomenteOutroZooTemAnimais_RetornaListaVazia`
- [ ] `ListarRecintosAsync_SomenteOutroZooTemRecintos_RetornaListaVazia`
- [ ] `ObterDinossauroAsync_IdInexistenteOuDeOutroZoo_RetornaNaoEncontrado`
- [ ] `ObterRecintoAsync_IdInexistenteOuDeOutroZoo_RetornaNaoEncontrado`

### DinossauroService

- [ ] `MoverDinossauroAsync_ZooInexistente_RetornaNaoEncontradoSemAlterarDados`
- [ ] `MoverDinossauroAsync_DinossauroInexistenteOuDeOutroZoo_RetornaNaoEncontrado`
- [ ] `MoverDinossauroAsync_MesmoRecintoMesmoCheio_RetornaDadosAtuaisSemUpdate`
- [ ] `MoverDinossauroAsync_Retirada_LimpaVinculoPreservaZooERetornaRecintoNulo` — reler com outro contexto, conferir um único UPDATE e verificar os dois campos do recinto no DTO.
- [ ] `MoverDinossauroAsync_RetiradaDeDinossauroJaSemRecinto_RetornaSucessoSemUpdate`
- [ ] `MoverDinossauroAsync_RecintoInexistenteOuDeOutroZoo_RetornaNaoEncontradoSemAlterarVinculo`
- [ ] `MoverDinossauroAsync_DestinoCompativelComOutraEspecieEVaga_RetornaConflitoSemAlterarVinculo`
- [ ] `MoverDinossauroAsync_DestinoCheioComMesmaEspecie_RetornaConflitoSemAlterarVinculo`
- [ ] `MoverDinossauroAsync_DestinoAcimaDaCapacidade_RetornaConflitoSemAlterarVinculo`
- [ ] `MoverDinossauroAsync_HabitatIncompativel_RetornaValidacaoSemAlterarVinculo`
- [ ] `MoverDinossauroAsync_HabitatIncompativelEOutraEspecie_PriorizaValidacao` — conferir que o habitat é verificado primeiro e que não há UPDATE.
- [ ] `MoverDinossauroAsync_PrimeiraAlocacaoEmRecintoVazio_PersisteVinculoERetornaNome`
- [ ] `MoverDinossauroAsync_MesmaEspecieComVaga_AceitaAlocacao`
- [ ] `MoverDinossauroAsync_TransferenciaParaUltimaVaga_LiberaOrigemEOcupaDestino`
- [ ] `MoverDinossauroAsync_RecintoInexistente_EncerraTransacaoAntesDeDevolverFalha` — verificar `Database.CurrentTransaction` no mesmo contexto antes de descartá-lo.
- [ ] `MoverDinossauroAsync_DuasMovimentacoesParaUltimaVaga_AceitaSomenteUma`
- [ ] `MoverDinossauroAsync_DuasEspeciesSimultaneasEmRecintoVazio_MantemUmaUnicaEspecie`

Nos dois testes de concorrência, use contextos independentes e IDs dos animais diferentes do ID do destino. Crie também recintos com os IDs dos animais para detectar um bloqueio no registro errado. Pause A antes da gravação, inicie B e confirme que ela enviou a consulta de bloqueio. Libere A com tempo de espera limitado, sem exigir que B alcance a gravação. Confira um sucesso, um conflito e o estado final em outro contexto.

- [ ] `AdquirirDinossauroAsync_ZooInexistente_RetornaNaoEncontradoSemInserir`
- [ ] `AdquirirDinossauroAsync_EspecieInexistente_RetornaNaoEncontradoSemInserir`
- [ ] `AdquirirDinossauroAsync_Sucesso_PersisteNoZooAtualSemRecinto`
- [ ] `AdquirirDinossauroAsync_EspecieExistente_RetornaIdGeradoENomeDaEspecie` — proteger contra acesso à navegação nula após salvar.
- [ ] `AdquirirDinossauroAsync_EspecieExistente_NaoDuplicaEspecie`
- [ ] `AdquirirDinossauroAsync_Sucesso_GeraSexoValidoEPesoETamanhoNasFaixasDaEspecie` — conferir também o arredondamento.
- [ ] `ObterDinossauroAsync_SemRecinto_RetornaIdENomeDoRecintoNulos`
- [ ] `ObterDinossauroAsync_ComRecinto_RetornaIdDoRecintoENomeDoTipo`
- [ ] `ListarDinossaurosAsync_ComESemRecinto_PreservaAmbosESeusDados`

### RecintoService

[RecintoService.cs](DinoZoo.Api/Services/RecintoService.cs)

- [ ] `AdquirirRecintoAsync_ZooInexistente_RetornaNaoEncontradoSemInserir`
- [ ] `AdquirirRecintoAsync_TipoInexistente_RetornaNaoEncontradoSemInserir`
- [ ] `AdquirirRecintoAsync_Sucesso_PersisteNoZooAtualERetornaIdGeradoComOcupacaoZero`
- [ ] `AdquirirRecintoAsync_MesmoTipoDuasVezes_CriaRecintosDistintos`
- [ ] `ObterRecintoAsync_RecintoExistente_RetornaDadosDoTipoECapacidade`
- [ ] `ListarRecintosAsync_VaziosEOcupados_ContaDinossaurosPorRecinto`
- [ ] `ObterRecintoAsync_RecintoOcupado_ContaApenasSeusDinossauros`

### Catálogos e inicialização

[CatalogoService.cs](DinoZoo.Api/Services/CatalogoService.cs) · [CatalogoSeed.cs](DinoZoo.Api/Data/CatalogoSeed.cs) · [ZooDesenvolvimentoSeed.cs](DinoZoo.Api/Data/ZooDesenvolvimentoSeed.cs)

- [ ] `ListarEspeciesAsync_CatalogoPreenchido_RetornaDadosEFaixasDeCadaEspecie`
- [ ] `ListarTiposRecintoAsync_CatalogoPreenchido_RetornaAmbienteECapacidadeDeCadaTipo`
- [ ] `ListarCatalogos_SemRegistros_RetornaListasVazias`
- [ ] `CatalogoSeed_BancoVazio_CriaTrezeEspeciesESeisTipos` — atualizar os números quando o catálogo mudar.
- [ ] `CatalogoSeed_TresAmbientes_CriaOpcoesDeTresESeisVagasPorAmbiente`
- [ ] `CatalogoSeed_SegundaExecucao_PreservaIdsEQuantidades`
- [ ] `CatalogoSeed_CatalogoParcial_InsereSomenteNomesAusentesIgnorandoMaiusculas`
- [ ] `ZooDesenvolvimentoSeed_NomeAusente_CriaZooConfigurado`
- [ ] `ZooDesenvolvimentoSeed_NomeExistente_PreservaZooSemDuplicar`
- [ ] `ObterZooIdAsync_NomeConfigurado_RetornaIdCorrespondente`
- [ ] `ObterZooIdAsync_ZooAusenteOuNomeDuplicado_LancaInvalidOperationException`

### Restrições do banco

[DinoZooContext.cs](DinoZoo.Api/Data/DinoZooContext.cs) — testar com as migrations aplicadas no SQL Server.

- [ ] `SaveChangesAsync_RecintoDeOutroZoo_RejeitaVinculoPelaChaveComposta`
- [ ] `SaveChangesAsync_RecintoDoMesmoZoo_AceitaVinculo`
- [ ] `SaveChangesAsync_NomeAcimaDeCinquentaCaracteres_RejeitaInsercao` — dinossauro, espécie, zoo e tipo de recinto.
- [ ] `ExcluirPrincipal_ComDependentesNaoCarregados_BancoImpedeExclusaoEmCascata` — cobrir as cinco chaves estrangeiras e verificar que os registros permanecem.
