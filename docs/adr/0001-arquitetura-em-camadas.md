# ADR 0001: Arquitetura em 4 camadas com serviços

**Status:** Aceita

## Contexto

O Triar é um projeto de portfólio que precisa ser fácil de ler por quem avalia o código e parecido com o que se encontra em projetos .NET reais. As regras de negócio importantes (máquina de estados do chamado, cálculo de SLA) precisam ser testáveis sem banco nem HTTP.

## Decisão

- Quatro projetos: `Triar.Api`, `Triar.Application`, `Triar.Domain` e `Triar.Infrastructure`, mais `Triar.Worker` depois do MVP.
- Dependências: `Api → Application → Domain` e `Infrastructure → Application`. O `Domain` não depende de nenhum outro projeto nem de pacote de infraestrutura.
- Casos de uso em **serviços de aplicação** (ex.: `ChamadoService`), sem MediatR nem CQRS formal.
- Acesso a dados por **repositórios** com interfaces na `Application`.
- Regras que mudam o estado do chamado ficam em métodos da entidade (`Chamado.Assumir()`, `Chamado.Resolver()`), não nos serviços.
- Repositórios não salvam; o serviço confirma a operação pelo Unit of Work.
- Nomes de classes, métodos e rotas em português, com rotas em `api/<recurso>`.
- As convenções de código são as do grana-api (`Nullable` desabilitado, `TreatWarningsAsErrors`, classes `sealed`, construtor primário, envelope de resposta montado no `ApiController`, DTOs de entrada como `sealed record`). As diferenças são o ErrorOr ([ADR 0002](0002-erros-com-erroror.md)), o Keycloak ([ADR 0003](0003-autenticacao-com-keycloak.md)) e o `TimeProvider` injetado para a data atual, usado pelo cálculo de SLA ([ADR 0006](0006-sla-em-horario-comercial.md)).

## Consequências

- É a mesma organização do grana-api, o que mantém um padrão entre os projetos do portfólio.
- Serviços sem MediatR deixam o fluxo explícito, mas os comportamentos transversais (log, validação) ficam em middlewares e filtros do ASP.NET Core em vez de pipeline behaviors.
- O domínio rico concentra as regras num lugar só e permite testes unitários diretos.
