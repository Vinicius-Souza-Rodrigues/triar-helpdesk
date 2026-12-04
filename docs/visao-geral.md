# Triar: visão geral do projeto

Documento de planejamento do Triar. Ele descreve o que o sistema faz, as regras de negócio, a arquitetura e a ordem de entrega. As decisões técnicas mais importantes têm um ADR em [`docs/adr/`](adr/).

As decisões de produto tomadas no planejamento estão em [Decisões](#decisões).

## Sumário

1. [O problema](#o-problema)
2. [Papéis e permissões](#papéis-e-permissões)
3. [Modelo de domínio](#modelo-de-domínio)
4. [Ciclo de vida do chamado](#ciclo-de-vida-do-chamado)
5. [SLA](#sla)
6. [Funcionalidades extras](#funcionalidades-extras)
7. [Arquitetura](#arquitetura)
8. [Stack](#stack)
9. [Infraestrutura local](#infraestrutura-local)
10. [API](#api)
11. [Telas](#telas)
12. [Relatórios no banco](#relatórios-no-banco)
13. [Qualidade](#qualidade)
14. [Roadmap](#roadmap)
15. [Decisões](#decisões)

## O problema

Uma empresa de suporte atende várias **empresas clientes**. Os usuários dessas empresas abrem chamados, e o time de suporte, organizado em **equipes**, precisa resolvê-los dentro do prazo contratado (**SLA**), que depende do **plano** da empresa e da **prioridade** do chamado.

O Triar organiza esse fluxo: cada chamado cai na fila da equipe certa pela categoria, o atendente ajusta a prioridade, e o painel mostra quanto tempo falta para cada prazo, contado em horário comercial.

Uma triagem com IA (sugestão de categoria, prioridade e resposta) ficou para o final do projeto. O que já foi pensado está em [futuro/triagem-com-ia.md](futuro/triagem-com-ia.md).

## Papéis e permissões

Os papéis ficam no Keycloak (realm roles). A API lê o papel do token e faz o resto das regras com os dados locais.

| Papel | Quem é | O que pode fazer |
| --- | --- | --- |
| `cliente` | Usuário de uma empresa cliente | Abrir chamados; ver **todos os chamados da própria empresa**; comentar e anexar arquivos; confirmar a resolução ou reabrir; consultar a base de conhecimento |
| `atendente` | Membro de uma ou mais equipes de suporte | Ver a fila das suas equipes; assumir chamados; mudar status, prioridade e categoria; escrever comentários públicos e internos |
| `admin` | Gestor do suporte | Tudo o que o atendente faz, em todas as equipes; manter empresas, planos, equipes, categorias, usuários, feriados e artigos; ver relatórios |

Regras de visibilidade:

- O cliente nunca vê comentários internos nem o histórico interno.
- O cliente nunca vê chamados de outra empresa. A API filtra pela `EmpresaId` do usuário local, não por um parâmetro da requisição.
- O atendente vê os chamados das categorias que pertencem às suas equipes. Se a categoria mudar para outra equipe, o chamado sai da fila dele.

## Modelo de domínio

```mermaid
erDiagram
    Plano ||--o{ MetaSla : "tem uma meta por prioridade"
    Plano ||--o{ Empresa : "contratado por"
    Empresa ||--o{ Usuario : "clientes"
    Empresa ||--o{ Chamado : "abre"
    Equipe ||--o{ Categoria : "atende"
    Equipe }o--o{ Usuario : "atendentes"
    Categoria ||--o{ Chamado : "classifica"
    Usuario ||--o{ Chamado : "solicita / atende"
    Chamado ||--o{ Comentario : "tem"
    Chamado ||--o{ HistoricoChamado : "registra"
    Chamado ||--o{ PausaSla : "pausa"
    Chamado ||--o{ Anexo : "tem"
    Categoria ||--o{ Artigo : "agrupa"
```

| Entidade | Campos principais | Observações |
| --- | --- | --- |
| `Plano` | Nome | Ex.: Básico, Profissional, Empresarial |
| `MetaSla` | PlanoId, Prioridade, MinutosPrimeiraResposta, MinutosResolucao | Uma linha por prioridade em cada plano. Os minutos são **úteis** (ver [SLA](#sla)) |
| `Empresa` | Nome, Cnpj, PlanoId, Ativa | Uma empresa inativa não abre chamados |
| `Usuario` | KeycloakId (`sub`), Nome, Email, Papel, EmpresaId (só para clientes), Ativo | Espelho local do usuário do Keycloak. Ver [ADR 0003](adr/0003-autenticacao-com-keycloak.md) |
| `Equipe` | Nome | Ligada a atendentes por `EquipeAtendente` |
| `Categoria` | Nome, Descricao, EquipeId, Ativa | A descrição ajuda o cliente a escolher a categoria certa |
| `Chamado` | Numero, Titulo, Descricao, Status, Prioridade, CategoriaId, EmpresaId, SolicitanteId, AtendenteId, CriadoEm, PrimeiraRespostaEm, ResolvidoEm, FechadoEm, PrazoPrimeiraResposta, PrazoResolucao, Versao | `Numero` é sequencial e legível (ex.: `TRI-000123`). `Versao` é o token de concorrência que evita que dois atendentes assumam o mesmo chamado |
| `Comentario` | ChamadoId, AutorId, Texto, Interno, CriadoEm | `Interno = true` só aparece para o suporte |
| `HistoricoChamado` | ChamadoId, UsuarioId, Tipo, ValorAnterior, ValorNovo, CriadoEm | Grava mudanças de status, prioridade, categoria e atendente |
| `PausaSla` | ChamadoId, InicioEm, FimEm | Uma linha por período em "aguardando cliente" |
| `Feriado` | Data, Descricao | Dias sem atendimento |
| `Anexo` | ChamadoId, ComentarioId, NomeArquivo, TipoConteudo, TamanhoBytes, ChaveArmazenamento, EnviadoPorId | O arquivo fica no MinIO; o banco guarda só os metadados |
| `Artigo` | Titulo, Conteudo (Markdown), CategoriaId, Publicado, AutorId, AtualizadoEm | Base de conhecimento |

Enums:

- `StatusChamado`: `Aberto`, `EmAtendimento`, `AguardandoCliente`, `Resolvido`, `Fechado`, `Cancelado`.
- `Prioridade`: `Baixa`, `Media`, `Alta`, `Urgente`.

## Ciclo de vida do chamado

```mermaid
stateDiagram-v2
    [*] --> Aberto: cliente abre
    Aberto --> EmAtendimento: atendente assume
    Aberto --> Cancelado: cliente cancela
    EmAtendimento --> AguardandoCliente: atendente pede informação
    AguardandoCliente --> EmAtendimento: cliente comenta
    EmAtendimento --> Resolvido: atendente resolve
    Resolvido --> Fechado: cliente confirma ou prazo expira
    Resolvido --> EmAtendimento: cliente reabre
    Fechado --> [*]
    Cancelado --> [*]
```

| Transição | Quem | Regras |
| --- | --- | --- |
| Abrir | Cliente | Empresa ativa; título, descrição e categoria obrigatórios. A categoria define a equipe que atende |
| Assumir | Atendente da equipe da categoria, ou admin | Só chamados `Aberto` sem atendente; conflito (409) se outro atendente assumiu antes |
| Pedir informação | Atendente responsável | Exige um comentário público; abre uma `PausaSla` |
| Responder | Cliente | Um comentário do cliente em `AguardandoCliente` volta o chamado para `EmAtendimento` e fecha a pausa |
| Resolver | Atendente responsável | Exige um comentário público com a solução |
| Confirmar | Cliente | Fecha o chamado |
| Reabrir | Cliente | Só enquanto `Resolvido`; exige comentário |
| Fechar automaticamente | Sistema (job) | `Resolvido` há 3 dias úteis sem resposta do cliente |
| Cancelar | Cliente | Só enquanto `Aberto` |

Outras regras:

- **Transferir**: mudar a categoria move o chamado para a fila da equipe dona da nova categoria. Se o atendente não fizer parte dela, ele é removido e o chamado volta para `Aberto`; se estava em `AguardandoCliente`, a pausa é fechada antes. Vale o mesmo quando o admin muda a equipe de uma categoria.
- **Prioridade**: o cliente não escolhe a prioridade. O chamado nasce `Media` e o atendente a ajusta. Mudar a prioridade recalcula os prazos de SLA.
- **Primeira resposta**: é o primeiro comentário **público** de alguém do suporte. Comentários internos não contam.
- Toda mudança grava uma linha em `HistoricoChamado`.

A máquina de estados fica no domínio (`Chamado.Assumir()`, `Chamado.Resolver()` etc.), e cada método devolve `ErrorOr`. Uma transição inválida é um erro de validação, não uma exceção.

## SLA

Decisões: medimos **dois prazos**, primeira resposta e resolução, contados em **horário comercial**, e o relógio **para** enquanto o chamado está `AguardandoCliente`. Detalhes no [ADR 0006](adr/0006-sla-em-horario-comercial.md).

- **Metas**: vêm de `MetaSla` (plano da empresa × prioridade do chamado), em minutos úteis.
- **Calendário**: único para todo o sistema, segunda a sexta, das 8h às 18h, fuso `America/Sao_Paulo`, menos os dias da tabela `Feriado`. Horário e fuso ficam no `appsettings`.
- **Prazos**: `PrazoPrimeiraResposta` e `PrazoResolucao` são calculados na abertura (data de criação + minutos úteis da meta) e recalculados quando a prioridade muda ou uma pausa termina, somando a duração útil da pausa.
- **Situação do SLA** (calculada, não persistida): `NoPrazo`, `EmRisco` (passou de 80% do tempo), `Estourado`, `Cumprido` e `Pausado`. Enquanto há uma pausa aberta, o chamado aparece como `Pausado`, mesmo que o prazo gravado já tenha passado, porque esse prazo ainda vai ser estendido quando a pausa terminar.
- **Cálculo**: um serviço de domínio puro, `CalculadoraSla`, sem acesso a banco nem relógio do sistema (recebe um `TimeProvider`). Ele concentra a lógica difícil e tem testes unitários extensos: virada de dia, fim de semana, feriado, pausa atravessando a noite, pausa ainda aberta, chamado aberto fora do horário.

Exemplo de metas para um plano:

| Prioridade | 1ª resposta | Resolução |
| --- | --- | --- |
| Urgente | 30 min | 4 h |
| Alta | 1 h | 8 h |
| Média | 4 h | 24 h |
| Baixa | 8 h | 40 h |

## Funcionalidades extras

### Tempo real (SignalR)

- Hub `/hubs/chamados`, autenticado com o mesmo token do Keycloak (passado em `access_token` na conexão WebSocket).
- Grupos por equipe (a fila) e por chamado (a tela de detalhe).
- Eventos: `ChamadoCriado`, `ChamadoAtualizado`, `ComentarioAdicionado`.
- O hub só avisa que algo mudou; os dados continuam vindo da API REST, o que mantém uma única fonte de regras de acesso.

### Anexos (MinIO)

- Armazenamento compatível com S3: MinIO no `docker-compose`, acessado pelo SDK S3 da AWS. Trocar por S3 de verdade é só configuração.
- Upload pela API, que valida tipo e tamanho; download por URL pré-assinada de curta duração, gerada só para quem pode ver o chamado.
- Limites: 10 MB por arquivo, 5 por comentário; imagens, PDF, TXT, LOG e ZIP.

### Base de conhecimento

- O admin escreve artigos em Markdown, por categoria, e publica quando estiverem prontos.
- O cliente consulta e busca os artigos publicados.
- **Sugestão antes de abrir o chamado**: enquanto o cliente escreve o título e a descrição, a tela mostra artigos que podem resolver o problema. A busca usa o full-text search do PostgreSQL.
- Métrica: quantos chamados deixaram de ser abertos depois de uma sugestão (o cliente clica em "isso resolveu").

## Arquitetura

Mesma organização e convenções do grana-api: DDD com regras nas entidades, 4 camadas, serviços de aplicação (sem MediatR), repositórios, Unit of Work e nomes em português. As diferenças de padrão são poucas e de propósito: ErrorOr no lugar da `Notificacao`, autenticação pelo Keycloak e `TimeProvider` para a data atual. Ver [ADR 0001](adr/0001-arquitetura-em-camadas.md).

```
backend/
├── Triar.slnx
├── Directory.Build.props        # net10.0, Nullable desabilitado, TreatWarningsAsErrors
├── src/
│   ├── Triar.Api/               # controllers, hub SignalR, autenticação, middlewares, OpenAPI
│   ├── Triar.Application/       # serviços, DTOs, interfaces (repositórios, armazenamento)
│   ├── Triar.Domain/            # entidades, enums, máquina de estados, CalculadoraSla, erros
│   ├── Triar.Infrastructure/    # EF Core, repositórios, migrations, MinIO, Keycloak Admin
│   └── Triar.Worker/            # (depois do MVP) consumidor RabbitMQ para e-mails
└── tests/
    ├── Triar.Tests/             # unitários
    └── Triar.IntegrationTests/  # API + PostgreSQL real (Testcontainers)

frontend/                        # Angular
```

Dependências entre camadas: `Api → Application → Domain` e `Infrastructure → Application`. O `Domain` não depende de nada.

Padrões:

- **Erros**: ErrorOr em todos os serviços e métodos de domínio; o `ApiController` base mapeia o `ErrorType` para HTTP (`Validation` → 400, `NotFound` → 404, `Conflict` → 409, `Forbidden` → 403, `Unauthorized` → 401). Ver [ADR 0002](adr/0002-erros-com-erroror.md).
- **Respostas**: o mesmo envelope do grana-api, montado no `ApiController`: `{ codigo, mensagem, dados }` no sucesso e `{ codigo, mensagem, erros }` no erro. Sem DTO de resposta: objetos anônimos montados no controller. DTOs de entrada são `sealed record` em `Application.Dtos`.
- **Persistência**: o repositório não salva; o serviço chama o Unit of Work no fim da operação.
- **Acesso a dados**: EF Core para escrita e consultas comuns; views e functions para relatórios, lidas com `Database.SqlQuery<T>`. Tabelas e colunas em snake_case, como no grana-api.
- **Concorrência**: token de versão no `Chamado`, como a `Conta` do grana-api.
- **Tempo**: `TimeProvider` (nativo do .NET) injetado em todo lugar que usa a data atual, para os testes de SLA serem determinísticos. Padrão novo em relação ao grana-api.
- **Paginação**: no mesmo formato do grana-api.
- **Código**: classes `sealed`, construtor primário para injeção de dependência, `switch` clássico, sem comentários no código, services e repositórios `Scoped`.

## Stack

Versões de Angular, Tailwind e .NET conferidas em dezembro de 2026. As tags das imagens Docker (PostgreSQL, Keycloak) são conferidas no card de `docker-compose`.

| Camada | Tecnologia |
| --- | --- |
| API | .NET 10 (LTS), ASP.NET Core Web API, ErrorOr, OpenAPI + Scalar |
| Tempo real | ASP.NET Core SignalR |
| Banco | PostgreSQL (container), EF Core 10 com Npgsql, views e functions |
| Autenticação | Keycloak (OIDC); a API usa `AddJwtBearer`; o front usa Authorization Code + PKCE |
| Arquivos | MinIO (compatível com S3), SDK `AWSSDK.S3` |
| Mensageria | RabbitMQ e um worker .NET (depois do MVP) |
| E-mail local | Mailpit (captura os e-mails em desenvolvimento) |
| Front-end | Angular 22 (standalone components, signals), Tailwind CSS 4, Angular CDK para overlays e acessibilidade |
| Testes | xUnit, Moq, Testcontainers (`Testcontainers.PostgreSql`), Respawn; no front, o runner padrão do Angular e Playwright para os E2E |
| Infra | Docker, Docker Compose, GitHub Actions |

## Infraestrutura local

Um `docker compose up` sobe tudo, sem configuração manual:

| Serviço | Imagem | Para quê |
| --- | --- | --- |
| `postgres` | `postgres` (mesma versão do grana-api) | Banco do Triar e do Keycloak, em bancos separados. Um script em `docker-entrypoint-initdb.d` cria o banco do Keycloak na primeira subida |
| `keycloak` | `quay.io/keycloak/keycloak` | Login; importa o realm `triar` de um JSON versionado no repositório |
| `api` | build de `backend/` | API e hub SignalR; aplica as migrations ao subir |
| `web` | build de `frontend/` (nginx) | App Angular |
| `minio` | `minio/minio` | Anexos |
| `rabbitmq` | `rabbitmq:management` | Mensageria (depois do MVP) |
| `worker` | build de `backend/` | Envio de e-mails (depois do MVP) |
| `mailpit` | `axllent/mailpit` | Caixa de entrada de testes |

O realm importado já vem com:

- os papéis `cliente`, `atendente` e `admin`;
- o client `triar-web` (público, PKCE) e o client `triar-api` (audience do token);
- um client de serviço para a API criar usuários pela Keycloak Admin API;
- usuários de demonstração, um por papel, com ids fixos. O seed de empresas, equipes e categorias fica na API (card 7 do roadmap) e liga esses usuários aos dados locais.

Segredos (senhas) ficam num `.env` fora do git, com um `.env.example` versionado.

## API

Rotas em português no formato `api/<recurso>`, como no grana-api. Todas exigem token, e a coluna "Papel" mostra quem pode chamar.

| Método | Rota | Papel | Descrição |
| --- | --- | --- | --- |
| GET | `/api/eu` | todos | Usuário logado (papel, empresa, equipes) |
| GET/POST/PUT | `/api/empresas` | admin | Empresas |
| GET/POST/PUT | `/api/planos` | admin | Planos e metas de SLA |
| GET/POST/PUT | `/api/equipes` | admin | Equipes e atendentes |
| GET/POST/PUT | `/api/categorias` | admin (GET: todos) | Categorias |
| GET/POST/PUT | `/api/usuarios` | admin | Usuários (cria também no Keycloak) |
| GET/POST/DELETE | `/api/feriados` | admin | Calendário |
| POST | `/api/chamados` | cliente | Abrir chamado |
| GET | `/api/chamados` | todos | Listar com filtros; o resultado depende do papel |
| GET | `/api/chamados/{id}` | todos | Detalhe |
| POST | `/api/chamados/{id}/assumir` | atendente, admin | Assumir |
| POST | `/api/chamados/{id}/aguardar-cliente` | atendente, admin | Pedir informação |
| POST | `/api/chamados/{id}/resolver` | atendente, admin | Resolver |
| POST | `/api/chamados/{id}/confirmar` | cliente | Confirmar a resolução |
| POST | `/api/chamados/{id}/reabrir` | cliente | Reabrir |
| POST | `/api/chamados/{id}/cancelar` | cliente | Cancelar |
| PATCH | `/api/chamados/{id}/classificacao` | atendente, admin | Mudar categoria e prioridade |
| GET/POST | `/api/chamados/{id}/comentarios` | todos | Comentários (o cliente não vê nem cria internos) |
| GET | `/api/chamados/{id}/historico` | atendente, admin | Histórico |
| POST/GET | `/api/chamados/{id}/anexos` | todos | Enviar e listar anexos |
| GET | `/api/anexos/{id}/download` | todos | URL pré-assinada |
| GET/POST/PUT | `/api/artigos` | admin (GET publicados: todos) | Base de conhecimento |
| POST | `/api/artigos/sugestoes` | cliente | Artigos sugeridos para um rascunho de chamado |
| GET | `/api/relatorios/sla` | admin | SLA por período e empresa |
| GET | `/api/relatorios/atendentes` | admin | Chamados por atendente |
| GET | `/api/relatorios/sla-estourado` | admin | Chamados com SLA estourado |
| GET | `/health` | público | Health check |

## Telas

Visual próprio com Tailwind, sem biblioteca de componentes pronta. Os componentes base são construídos uma vez e reutilizados: tabela com ordenação, paginação, filtros, modal, toast, campos de formulário, badge de status e indicador de SLA.

| Papel | Tela | Conteúdo |
| --- | --- | --- |
| Todos | Login | Redireciona para o Keycloak |
| Cliente | Chamados da empresa | Lista com status, filtros e busca |
| Cliente | Abrir chamado | Formulário com escolha da categoria e sugestão de artigos ao lado |
| Cliente | Detalhe do chamado | Conversa, anexos, ações (confirmar, reabrir, cancelar) |
| Cliente | Base de conhecimento | Busca e leitura de artigos |
| Atendente | Fila | Chamados das equipes, ordenados por prazo, com indicador de SLA, atualizando em tempo real |
| Atendente | Meus chamados | Chamados assumidos por ele |
| Atendente | Detalhe do chamado | Conversa com comentários internos, histórico e ações |
| Admin | Cadastros | Empresas, planos e metas, equipes, categorias, usuários, feriados |
| Admin | Artigos | Editor Markdown com pré-visualização |
| Admin | Relatórios | SLA estourado e chamados por atendente, com filtros de período e empresa |

## Relatórios no banco

Criados por migration (`migrationBuilder.Sql`) para ficarem versionados com o resto do schema. Ver [ADR 0004](adr/0004-postgresql-com-views-e-functions.md).

- `vw_chamados_por_atendente`: total, resolvidos, tempo médio de primeira resposta e de resolução, por atendente.
- `vw_sla_estourado`: chamados com prazo de primeira resposta ou de resolução estourado. Chamados com pausa aberta (`pausas_sla.fim_em IS NULL`) ficam de fora.
- `fn_relatorio_sla(inicio, fim, empresa_id)`: percentual de SLA cumprido por empresa e prioridade no período. É uma function, e não uma procedure, porque no PostgreSQL é a function que devolve linhas.

## Qualidade

- **Exemplos de requisição**: cada endpoint ganha um exemplo no arquivo `.http` da API.
- **Testes unitários**: em `tests/Triar.Tests/<Camada>/<Classe>Test.cs`, com nomes em português, cobrindo o domínio (máquina de estados, `CalculadoraSla`) e serviços, com repositórios mockados.
- **Testes de integração**: a API de verdade contra um PostgreSQL em container (Testcontainers), com o banco limpo entre testes (Respawn) e um gerador de tokens de teste no lugar do Keycloak.
- **Testes E2E**: Playwright contra o `docker-compose`, com os usuários de demonstração; cada tela ganha pelo menos um.
- **CI** no GitHub Actions a cada PR: build e testes do backend; lint, testes e build do front; E2E.
- **Specs**: cada card ganha um plano antes do código, que serve de roteiro até a entrega e é apagado quando o card fica pronto.
- **Fluxo de cada card**: plano, implementação, testes, checklist com evidência e revisão de integridade, descrito no [CLAUDE.md](../CLAUDE.md) e nas skills em `.claude/skills/`.
- **ADRs**: cada decisão de arquitetura fica em `docs/adr/`.

## Roadmap

Cada item vira um card no board. O MVP termina na fase 3.

O fluxo do chamado vem antes das telas de cadastro do admin: é a parte central do sistema, onde estão as regras de negócio, e assim ele fica pronto e testável mais cedo. Para isso, o último card da fundação cria as entidades de cadastro com um seed de demonstração, e os chamados usam esses dados até as telas de cadastro existirem.

### Fase 0: fundação

1. Solução .NET em camadas, `Directory.Build.props`, health check e CI.
2. `docker-compose` com PostgreSQL e Keycloak, realm importado e usuários de demonstração.
3. Base de testes de integração com Testcontainers.
4. Autenticação na API: `AddJwtBearer`, mapeamento dos papéis do Keycloak e `Usuario` local.
5. Projeto Angular com Tailwind, login OIDC e layout por papel.
6. Componentes base de UI: tabela, paginação, filtros, modal, toast e campos de formulário.
7. Entidades de cadastro (planos e metas, empresas, equipes, categorias) e seed de demonstração ligado aos usuários do realm.

### Fase 1: chamados

8. Abrir chamado (API e tela), com a categoria obrigatória definindo a equipe.
9. Listar e detalhar chamados do cliente.
10. Fila do atendente e assumir chamado.
11. Comentários públicos e internos.
12. Máquina de estados, reclassificação e histórico.
13. Cálculo de SLA: `CalculadoraSla`, feriados, prazos e pausas.
14. Fechamento automático dos chamados resolvidos.

### Fase 2: cadastros do admin

15. Planos e metas de SLA.
16. Empresas.
17. Equipes e categorias.
18. Usuários, com criação no Keycloak pela Admin API.
19. Feriados e calendário de atendimento.

### Fase 3: relatórios (fim do MVP)

20. Views e function de relatório.
21. Tela de relatórios.

### Fase 4: extras

22. Tempo real com SignalR.
23. Anexos com MinIO.
24. Base de conhecimento: cadastro e consulta.
25. Sugestão de artigos antes de abrir o chamado.

### Fase 5: mensageria e publicação

26. RabbitMQ e worker de notificações por e-mail (Mailpit no ambiente local).
27. Deploy com URL pública.

### Depois do roadmap

Retomar a triagem com IA, a partir de [futuro/triagem-com-ia.md](futuro/triagem-com-ia.md).

## Decisões

### Tomadas no planejamento

| # | Assunto | Decisão |
| --- | --- | --- |
| 1 | Criação de usuários | O admin cria o usuário pelo Triar, e a API cria no Keycloak pela Admin API e envia o e-mail de definição de senha. Sem autocadastro |
| 2 | Prioridade na abertura | O cliente não escolhe; o chamado nasce `Media` |
| 3 | Status `Cancelado` | Existe, e só o cliente cancela, enquanto o chamado está `Aberto` |
| 4 | Fechamento automático | 3 dias úteis em `Resolvido` sem resposta do cliente |
| 5 | Calendário | Único: segunda a sexta, 8h–18h, `America/Sao_Paulo`, mais feriados cadastrados |
| 6 | Categoria na abertura | O cliente escolhe a categoria, que define a equipe; o atendente pode reclassificar |
| 7 | Banco do Keycloak | Usa o mesmo container PostgreSQL, num banco separado |
| 8 | Testes de integração | Começam na fase 0, e cada card traz os seus |
| 9 | Front-end | Angular CDK para overlays e acessibilidade; `keycloak-angular` para o login |
| 10 | Busca de artigos | Full-text search do PostgreSQL |
| 11 | Limites de anexos | 10 MB por arquivo, 5 por comentário, lista fechada de tipos |
| 12 | Triagem com IA | Fora do escopo por enquanto; retomar depois do roadmap ([futuro/triagem-com-ia.md](futuro/triagem-com-ia.md)) |
| 13 | Ordem do roadmap | O fluxo do chamado vem antes das telas de cadastro do admin, usando um seed de demonstração |
| 14 | Transferência entre equipes | O chamado perde o atendente que não é da nova equipe e volta para `Aberto`, fechando a pausa se houver |
