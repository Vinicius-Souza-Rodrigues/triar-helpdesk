# Triar

Central de chamados (helpdesk) para empresas clientes, com filas por equipe e SLA em horário comercial.

> **Em desenvolvimento.** Este README descreve o propósito e o plano do projeto. As funcionalidades serão marcadas como prontas conforme forem entregues.

## Propósito

No Triar, usuários de empresas clientes abrem chamados de suporte, e atendentes, organizados em equipes, os resolvem dentro de um prazo (SLA) que depende do plano da empresa e da prioridade do chamado.

É um projeto de portfólio. Ele foi pensado para mostrar uma aplicação completa, do banco de dados à tela, organizada como um projeto real:

- API em .NET com tratamento de erros pelo Result Pattern;
- autenticação delegada a um servidor de identidade, sem login próprio;
- front-end em Angular;
- banco PostgreSQL com views e functions de relatório;
- regras de negócio de verdade: máquina de estados do chamado e cálculo de SLA em horário comercial.

## Stack planejada

| Camada | Tecnologia |
| --- | --- |
| API | C# / .NET 10, ASP.NET Core Web API, ErrorOr, SignalR |
| Autenticação | Keycloak (a API só valida o token JWT) |
| Banco de dados | PostgreSQL, Entity Framework Core, views e functions |
| Front-end | Angular 22 e Tailwind CSS |
| Arquivos e mensageria | MinIO (compatível com S3) e RabbitMQ |
| Infraestrutura | Docker e Docker Compose |
| Qualidade | xUnit, Testcontainers, CI no GitHub Actions |

O plano completo (regras de negócio, modelo de dados, API, telas e roadmap) está em [docs/visao-geral.md](docs/visao-geral.md), e as decisões de arquitetura em [docs/adr/](docs/adr/).

## Funcionalidades

### MVP

- [ ] Login pelo Keycloak, com os papéis cliente, atendente e admin
- [ ] Cadastro de empresas clientes, planos com metas de SLA, equipes e categorias
- [ ] Abertura de chamados pelo cliente
- [ ] Fluxo do chamado: aberto, em atendimento, aguardando cliente, resolvido e fechado
- [ ] Comentários e histórico do chamado
- [ ] Painel do atendente, com a fila das suas equipes e o SLA de cada chamado
- [ ] SLA de primeira resposta e de resolução, em horário comercial e com pausa enquanto aguarda o cliente
- [ ] Relatório de chamados por atendente e de SLA estourado (views e function no PostgreSQL)
- [ ] Testes de integração com Testcontainers, desde a fundação do projeto

### Depois do MVP

- [ ] Atualização em tempo real da fila e dos chamados (SignalR)
- [ ] Anexos nos chamados (MinIO)
- [ ] Base de conhecimento, com sugestão de artigos antes de abrir o chamado
- [ ] Notificações por e-mail com mensageria (RabbitMQ e um worker)
- [ ] Deploy com URL pública

### No final

- [ ] Triagem com IA: sugestão de categoria, prioridade e resposta ([o que já foi pensado](docs/futuro/triagem-com-ia.md))

## Estrutura do repositório

```
triar-helpdesk/
├── backend/            # solução .NET
├── frontend/           # app Angular
├── docs/adr/           # decisões de arquitetura
├── .claude/skills/     # skills usadas no desenvolvimento com IA
├── docker-compose.yml
└── CLAUDE.md
```

## Como rodar

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```
cd backend
dotnet run --project src/Triar.Api
```

A API sobe em `http://localhost:5280`. O `GET /health` responde `Healthy`, e a documentação da API (Scalar) fica em `http://localhost:5280/scalar/v1`, só no ambiente de desenvolvimento. Os exemplos de requisição estão em [Triar.Api.http](backend/src/Triar.Api/Triar.Api.http).

Para rodar os testes:

```
cd backend
dotnet test
```

O banco, o Keycloak e o `docker-compose` entram nos próximos cards do roadmap.

## Como o projeto é desenvolvido

O projeto é desenvolvido com apoio de IA (Claude Code), com o fluxo a seguir:

1. Cada funcionalidade vira um card no board do GitHub Projects, com regras e critérios de aceitação.
2. Antes do código, a IA escreve um plano do card (Spec-Driven Development), que serve de roteiro até a entrega. Quando o card deixa uma decisão em aberto, ela me pergunta antes de seguir.
3. A IA implementa a partir do plano, com uma skill para cada parte (backend, front-end e infraestrutura), seguindo as convenções do `CLAUDE.md`.
4. Os testes vêm em seguida: xUnit no backend (unitários e de integração) e, no front, testes unitários e E2E com Playwright. Só com build e testes verdes o card segue.
5. Uma skill de validação lê o card de novo e confere a entrega funcionando (API no ar, endpoints com os valores dos critérios, telas), junto com uma checklist com evidência e uma revisão de integridade (padrões, DDD, modelagem e nada além do card). Se algo não bate, a entrega é reprovada e volta para o desenvolvimento, até ser aprovada.
6. A entrega traz um resumo em percentuais (critérios, Definição de pronto, testes e integridade). Eu reviso e só aceito o que entendo e concordo. As decisões de arquitetura ficam em `docs/adr/`.
7. Cada card vira uma branch e um pull request, com testes passando no CI.

As skills que guiam cada etapa estão em [.claude/skills/](.claude/skills/).

## Autor

Vinícius Souza Rodrigues: [LinkedIn](https://www.linkedin.com/in/vin%C3%ADcius-souza-6596162b6/) · [GitHub](https://github.com/Vinicius-Souza-Rodrigues)
