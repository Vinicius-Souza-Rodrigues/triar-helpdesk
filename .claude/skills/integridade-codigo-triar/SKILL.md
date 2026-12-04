---
name: integridade-codigo-triar
description: Revisa a integridade do código entregue num card do Triar contra as convenções do CLAUDE.md: padrões de escrita, camadas e DDD, modelagem, segurança de acesso entre empresas e escopo (nada além do card). Usa verificações por busca no código sempre que possível e compara o diff com o card. Chamada pela validar-card-triar depois do checklist-card-triar, ou use quando o usuário pedir revisão de padrão, de DDD, de modelagem, "integridade do código" ou se algo foi entregue além do card.
---

# Integridade do código

Quem revisa é quem escreveu, então a revisão se apoia em verificações que não dependem de opinião: busca no código, diff e referência de projeto. O julgamento fica só para o que não dá para buscar, e cada achado cita `arquivo:linha`.

O alvo é tudo o que o card mudou, commitado ou não (o usuário só commita depois da revisão). A lista de arquivos vem da base da branch contra a pasta de trabalho, mais os arquivos novos:

```
base=$(git merge-base main HEAD)
{ git diff --name-only "$base"; git ls-files --others --exclude-standard; } | sort -u
```

As buscas abaixo rodam só sobre essa lista (filtrando `.cs` para as do backend). O conteúdo das mudanças sai de `git diff "$base"`. Código antigo fora da lista não entra.

## Verificações por busca

Rodar no Git Bash, a partir da raiz do repositório, sobre os arquivos `.cs` da lista. Cada linha encontrada é uma violação, salvo exceção justificada.

Cada item traz a regra e o comando. Os comandos usam `grep -E`, em que `|` é "ou".

- **B1. Data só por `TimeProvider`:** `grep -nE "DateTime(Offset)?\.(Now|UtcNow|Today)"`
- **B2. Sem comentários no código:** `grep -nE "^\s*//|/\*"` (ignorar URLs dentro de string)
- **B3. `switch` clássico:** `grep -nE "\)\s*switch\b|\bswitch\s*$"` e conferir se é switch expression (`valor switch { ... }`)
- **B4. Sem `?` em tipo de referência:** `grep -nE "\b(string|object|[A-Z]\w+)\?\s+\w+"` e conferir caso a caso: `int?`, `DateTime?`, `Guid?` e enums são tipos de valor e estão permitidos
- **B5. Classes `sealed`:** `grep -nE "^\s*public (partial )?class "` (toda linha encontrada está sem `sealed`, `abstract` ou `static`)
- **B6. Repositório não salva:** `grep -n "SaveChanges"` nos arquivos de `Infrastructure/Repositories`
- **B7. `Domain` sem dependências:** `grep -nE "ProjectReference|PackageReference" backend/src/Triar.Domain/Triar.Domain.csproj` (só o pacote ErrorOr é permitido) e `grep -rnE "using (Microsoft\.EntityFrameworkCore|Microsoft\.AspNetCore)" backend/src/Triar.Domain`
- **B8. Controller sem regra de negócio:** `grep -nE "\bif\s*\(|\bforeach\b|\.Where\("` nos controllers e conferir se é regra (decidir a resposta HTTP pelo `ApiController` não conta)
- **B9. Entidade sem setter público:** `grep -nE "get;\s*set;"` em `Domain/Models`
- **B10. Sem DTO de resposta:** arquivo novo em `Application/Dtos` com nome terminado em `Response`, `Resposta` ou `Retorno`
- **B11. Empresa pelo usuário logado:** `grep -niE "empresaId"` nos DTOs de entrada e nos parâmetros de controller; não pode vir da requisição, salvo nos cadastros do admin

Itens de front entram aqui quando o projeto Angular existir (card 5); até lá, a lista é só do backend.

## Verificações de julgamento

Cada uma com `arquivo:linha` quando houver achado:

| # | O que olhar |
|---|---|
| J1 | **DDD**: regra de negócio no lugar certo (entidade ou serviço de domínio), sem regra vazando para serviço de aplicação, controller ou front. Entidade sem estado inválido possível depois de criada. |
| J2 | **Modelagem**: nomes do domínio iguais aos do [visao-geral](../../../docs/visao-geral.md) (`Chamado`, `PausaSla`, `MetaSla`), relacionamentos e cardinalidade como no modelo, índices e tipos de coluna adequados, migration coerente com o mapeamento. |
| J3 | **Erros**: `ErrorOr` com o `ErrorType` certo para o código HTTP do card; erro definido em `Erros.<Agregado>`, não string solta. |
| J4 | **Acesso**: todo endpoint com `[Authorize]` e o papel certo; isolamento por empresa e por equipe aplicado; recurso de outra empresa → 404. |
| J5 | **Consistência com o código existente**: mesmo jeito de fazer o que já existe (envelope, paginação, testes); nada de segundo padrão para a mesma coisa. |
| J6 | **Escopo**: cada arquivo e cada método do diff se liga a um critério, regra ou item do plano. O que não se liga é **feature a mais** e é listado, mesmo que pareça útil. |

## Formato

```
| # | Verificação | Resultado | Achado |
| --- | --- | --- | --- |
| B1 | TimeProvider | ok | |
| B6 | Repositório não salva | violação | ChamadoRepository.cs:58 chama SaveChangesAsync |
| J6 | Escopo | violação | ChamadoController.cs:90 endpoint GET /api/chamados/exportar não está no card |
```

Uma verificação que não se aplica ao card (ex.: B9 num card só de infraestrutura) fica como "não se aplica" e sai da conta. Fechar com verificações ok/aplicáveis e a lista de violações, para o resumo da `implementar-card-triar`. Feature a mais é removida na correção, a não ser que o usuário peça para manter; nesse caso, vira um card novo antes do PR.
