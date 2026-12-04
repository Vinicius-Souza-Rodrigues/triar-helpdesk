# Triar

Helpdesk de portfólio: API .NET 10 em camadas, Keycloak, PostgreSQL e Angular. O plano completo está em [docs/visao-geral.md](docs/visao-geral.md) e as decisões de arquitetura em [docs/adr/](docs/adr/).

Este arquivo é a **fonte única das convenções**. As skills de implementação seguem estas regras, e a skill `integridade-codigo-triar` confere cada uma delas. Uma regra nova entra aqui, não numa skill.

## Fluxo de trabalho

Cada card segue a skill global `fluxo-card`, e a etapa de implementação chama `implementar-card-triar`, que orquestra:

1. `planejar-card-triar`: plano em `specs/` (roteiro, fora do git) e segue direto. **Só parar para o usuário quando houver dúvida** que o card, este arquivo e os ADRs não respondem.
2. `backend-triar`, `frontend-triar` e `infra-triar`: implementação, conforme as partes que o card toca.
3. `testes-xunit-triar` e `testes-front-triar`: testes.
4. Portão automático: build sem warning e todos os testes verdes.
5. `validar-card-triar`: lê o card de novo, confere a entrega funcionando, roda `checklist-card-triar` e `integridade-codigo-triar` e aprova ou reprova. Reprovado volta para a skill de desenvolvimento, que corrige e roda os testes, e a validação roda de novo, até aprovar.
6. Resumo com os percentuais.
7. Apagar o plano em `specs/`.
8. Entrega com o card (número, título e link), os comandos de add, commit, push, o texto do PR, a volta para a `main` com pull e a branch do próximo card.

## Regras gerais

- **Nunca** rodar `git add`, `git commit`, `git push`, `gh pr create` ou `gh pr merge`. Preparar os comandos e o usuário roda. Branch, commit e PR seguem a skill `padrao-git`.
- O card é o escopo. Nada além dele: o que faltar ou sobrar vira sugestão de card novo.
- Escolha que não tem referência no código, neste arquivo ou nos ADRs é decisão do usuário: perguntar antes. Uma escolha nova vira padrão.
- O grana-api (`d:\ClaudeProjects\grana-api`) é a referência de padrão, consultada só em dúvida real.
- `.claude/skills/` e este `CLAUDE.md` são versionados (fazem parte do portfólio). O `.claude/settings.local.json` nunca entra no git. No Triar, isso substitui a regra do `fluxo-card` de não commitar `.claude/`.
- Textos, nomes de código, testes e mensagens em português do Brasil.

## Backend (.NET)

Estrutura: `backend/src/Triar.Api`, `Triar.Application`, `Triar.Domain`, `Triar.Infrastructure` (e `Triar.Worker` depois do MVP); testes em `backend/tests/Triar.Tests` e `backend/tests/Triar.IntegrationTests`.

**Camadas e DDD**
- Dependências: `Api → Application → Domain` e `Infrastructure → Application`. O `Domain` não referencia nenhum projeto nem pacote de infraestrutura (EF Core, ASP.NET).
- Regras de negócio ficam nas entidades e nos serviços de domínio (ex.: `CalculadoraSla`). Controller só recebe, chama o serviço e responde. Serviço de aplicação orquestra: carrega, chama o domínio, salva.
- Entidade como no grana-api: construtor privado, propriedades com `private set`, criação por método estático (ex.: `Chamado.Abrir(...)`) que valida e devolve `ErrorOr<Chamado>`, e limites em constantes públicas (`TamanhoMaximoTitulo`).
- Estado muda só por métodos da entidade (`Chamado.Assumir()`). Nada de alterar propriedade de fora.
- Sem MediatR: serviços de aplicação chamados direto pelo controller.
- Namespaces como no grana-api, com a grafia correta: `Domain.Models`, `Domain.Enums`, `Domain.Erros`, `Domain.Services`, `Application.Dtos`, `Application.Interfaces`, `Application.Services`, `Api.Controllers`, `Infrastructure.Data`, `Infrastructure.Repositories`; testes em `Tests.<Camada>`.

**Erros (ADR 0002)**
- Serviços e métodos de domínio devolvem `ErrorOr<T>`. Erros de cada agregado em classes estáticas no domínio (ex.: `Erros.Chamado.TransicaoInvalida`), com código e descrição.
- `ApiController` base mapeia: Validation → 400, Unauthorized → 401, Forbidden → 403, NotFound → 404, Conflict → 409, Failure e Unexpected → 500.
- Exceção só para falha inesperada, tratada pelo middleware global.

**API**
- Rotas `api/<recurso>` em português.
- Envelope: `{ codigo, mensagem, dados }` no sucesso e `{ codigo, mensagem, erros }` no erro, montado no `ApiController.Responder`. O código HTTP sai do tipo do primeiro erro, e `erros` traz todos.
- Cada item de `erros` é `{ codigo, mensagem, campo }`. O `campo` vem do metadata `"campo"` do `Error` (`Error.Validation(codigo, descricao, new Dictionary<string, object> { ["campo"] = "titulo" })`), com o nome do campo do corpo JSON. Erro sem campo sai com `campo: null`.
- Falha inesperada: o `TratadorDeExcecoes` responde 500 com o mesmo envelope (`erros: [{ codigo: "Geral.Inesperado", mensagem, campo: null }]`), sem stack trace.
- Sem DTO de resposta: objetos anônimos montados no controller.
- DTOs de entrada: `sealed record` em `Application.Dtos`, com os nomes do corpo JSON do card.
- Todo endpoint tem exemplo no arquivo `.http` da API e aparece no Scalar com os códigos de resposta.
- Autorização por papel com `[Authorize(Roles = ...)]`. Filtro por empresa ou equipe sempre pelo `Usuario` local, nunca por parâmetro da requisição. Recurso de outra empresa → 404.

**Persistência**
- EF Core + Npgsql, tabelas e colunas em snake_case. Mapeamento em `Infrastructure/Data/Configurations`.
- O repositório não salva: o serviço chama o Unit of Work no fim da operação.
- Concorrência com o token `Versao` (`IsConcurrencyToken`), como a `Conta` do grana-api.
- Mudou entidade ou mapeamento: migration com nome descritivo. Views e functions por `migrationBuilder.Sql`, com `Down`.
- Relatórios lidos com `Database.SqlQuery<T>`.

**Código**
- `Nullable` desabilitado e `TreatWarningsAsErrors`: sem `?` em tipo de referência.
- Classes `sealed`, construtor primário para injeção de dependência, serviços e repositórios `Scoped`.
- `switch` clássico, sem switch expression.
- Sem comentários no código.
- Data atual só pelo `TimeProvider` injetado. Nunca `DateTime.Now`, `DateTime.UtcNow` ou `DateTimeOffset.Now`.

## Front-end (Angular)

Ainda sem código: as convenções abaixo são o que já foi decidido, e o resto é confirmado no card 5 (projeto Angular).

- Angular 22 com standalone components e signals; Tailwind CSS 4; Angular CDK para overlays e acessibilidade; `keycloak-angular` para o login.
- Sem biblioteca de componentes pronta: os componentes base (card 6) são reutilizados em todas as telas.
- Dados sempre da API; o front não decide permissão, só esconde o que o papel não usa.

## Testes

- Cada critério de aceitação vira pelo menos um teste, com nome em português que diz a regra.
- Unitários: `backend/tests/Triar.Tests/<Camada>/<Classe>Test.cs`, classe `sealed`, xUnit e Moq.
- Integração: `backend/tests/Triar.IntegrationTests`, API de verdade com PostgreSQL em container (Testcontainers), Respawn entre testes e token de teste no lugar do Keycloak.
- Data nos testes pelo `FakeTimeProvider` (`Microsoft.Extensions.TimeProvider.Testing`), nunca o relógio real.
- Erro conferido pelo código do erro (`Erros.Chamado.TransicaoInvalida`), não pelo texto da mensagem.
- Concorrência testada com requisições em paralelo de verdade (`Task.WhenAll`), conferindo uma 200 e uma 409.
- Front: testes unitários com o runner que o projeto Angular usar, e E2E com Playwright contra o `docker-compose`, com os usuários de demonstração.
