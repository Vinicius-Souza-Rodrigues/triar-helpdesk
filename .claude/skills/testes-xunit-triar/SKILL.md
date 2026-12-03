---
name: testes-xunit-triar
description: Escreve os testes de backend de um card do Triar com xUnit: unitários (domínio, serviços com Moq) em Triar.Tests e de integração (API + PostgreSQL com Testcontainers, Respawn e token de teste) em Triar.IntegrationTests, um ou mais por critério de aceitação, seguindo a tabela de testes do plano em specs/. Use depois de backend-triar, quando implementar-card-triar chegar na etapa de testes, ou quando o usuário pedir testes, cobertura ou caso de teste para o backend do Triar.
---

# Testes xUnit do Triar

A tabela "Testes por critério" do plano (`specs/<NNN>-<slug>.md`) diz o que testar. Esta skill diz como.

## Onde cada teste vai

| O que testa | Tipo | Onde |
|---|---|---|
| Regra de entidade, transição, `CalculadoraSla` | Unitário | `backend/tests/Triar.Tests/Domain/<Classe>Test.cs` |
| Orquestração do serviço (chama o repositório, salva, devolve o erro certo) | Unitário com Moq | `backend/tests/Triar.Tests/Application/<Classe>Test.cs` |
| Mapeamento de erro, envelope, transformação de claims | Unitário | `backend/tests/Triar.Tests/Api/<Classe>Test.cs` |
| Código HTTP, autorização por papel, isolamento entre empresas, banco de verdade (índice único, `Versao`, migration, view) | Integração | `backend/tests/Triar.IntegrationTests/<Funcionalidade>Test.cs` |

Regra de negócio é testada no domínio; o teste de integração confere que ela chega na API com o código certo, sem repetir todas as variações.

## Convenções

- Classe `sealed`, namespace `Tests.<Camada>`, nome `<Classe>Test`.
- Nome do teste em português, sem underscore, dizendo a regra e o resultado: `AssumirChamadoJaAssumidoDevolveConflito`, `PrazoDeChamadoAbertoNaSextaAs17TerminaNaSegundaAs11`.
- `[Theory]` com `[InlineData]` quando só os valores mudam (limites de tamanho, datas da `CalculadoraSla`).
- Valores do teste iguais aos do critério do card. Se o critério diz "título \"abc\" → 400", o teste usa `"abc"`.
- Datas: `FakeTimeProvider` (pacote `Microsoft.Extensions.TimeProvider.Testing`), nunca o relógio real.
- Erros conferidos pelo código do erro devolvido (`Erros.Chamado.TransicaoInvalida`), não pelo texto.
- Integração: herdar da classe base do projeto (Testcontainers + Respawn), criar os dados que o teste usa e autenticar com o gerador de token de teste, com o papel e o `sub` do cenário.
- Todo endpoint novo ganha um teste de isolamento quando tem dado de empresa: usuário da empresa A não vê nem altera dado da empresa B.
- Concorrência: duas requisições em paralelo de verdade (`Task.WhenAll`), conferindo uma 200 e uma 409.
- Sem comentários no código de teste, como no resto do projeto.

## Rodar e reportar

A partir de `backend/`:

```
dotnet test
```

Reportar os números reais: total, passaram, falharam e quantos são novos, separando unitários e integração. Integração precisa do Docker: se ele estiver desligado, dizer isso; não reportar como se tivesse rodado.
