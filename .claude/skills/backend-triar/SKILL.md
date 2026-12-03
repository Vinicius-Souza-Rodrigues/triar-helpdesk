---
name: backend-triar
description: Implementa a parte de backend de um card do Triar (API .NET 10 em camadas com ErrorOr, EF Core + PostgreSQL e Keycloak), seguindo o plano aprovado em specs/ e as convenções do CLAUDE.md. Cobre domínio, serviços de aplicação, repositórios, mapeamento, migrations, views e functions, controllers, exemplos no .http e documentação no Scalar. Use quando implementar-card-triar chegar na implementação de backend, ou quando o usuário pedir para criar ou alterar entidade, serviço, endpoint, migration ou regra de negócio no Triar.
---

# Backend do Triar

As regras estão no [CLAUDE.md](../../../CLAUDE.md), seção Backend. Esta skill diz a ordem de trabalho e os cuidados que mais erram; não repete as regras.

## Ordem de trabalho

Implementar de dentro para fora, para cada camada já ter do que depender:

1. **Domínio** (`Triar.Domain`): enums, entidade com construtor privado e método de criação que devolve `ErrorOr`, métodos de transição, erros em `Erros.<Agregado>`, serviços de domínio puros.
2. **Aplicação** (`Triar.Application`): DTO de entrada (`sealed record`), interface do repositório, serviço que carrega, chama o domínio e salva pelo Unit of Work.
3. **Infraestrutura** (`Triar.Infrastructure`): configuração do EF (snake_case, índices, `Versao`), repositório e migration.
4. **API** (`Triar.Api`): controller herdando o `ApiController`, `[Authorize(Roles = ...)]`, registro no `Program.cs`, exemplo no `.http` e respostas documentadas no Scalar.

## Cuidados

- **Antes de criar, procurar**: erro, extensão ou consulta parecida já existe? Reusar em vez de duplicar.
- **Usuário logado**: `EmpresaId`, `SolicitanteId` e equipes vêm do `Usuario` local carregado pelo `sub` do token, nunca do corpo ou da query.
- **Outra empresa → 404**, não 403, para não revelar que o recurso existe.
- **Data atual**: sempre `TimeProvider`. Entidade recebe a data por parâmetro; não pega o relógio sozinha.
- **Migration**: depois de gerar, abrir e ler o `Up`. Conferir nomes em snake_case e se nenhum índice útil foi apagado. View e function: SQL em `migrationBuilder.Sql`, com o `Down` desfazendo.
- **Concorrência**: o que só o banco garante (índice único, `Versao`) precisa de teste de integração, não de mock.
- **Assinatura mudou**: atualizar todos os chamadores, inclusive testes.
- Comandos de EF a partir de `backend/`:
  `dotnet ef migrations add <NomeDescritivo> --project src/Triar.Infrastructure --startup-project src/Triar.Api`

## Ao terminar

- `dotnet build` sem warning.
- Seguir para `testes-xunit-triar`. Os testes de cada critério ficam lá, não aqui.
