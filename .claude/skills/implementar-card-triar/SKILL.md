---
name: implementar-card-triar
description: Orquestra a implementação de um card (issue) do Triar, do plano ao resumo em percentuais. Chama, em ordem, planejar-card-triar (que só para em dúvida), as skills de cada parte (backend-triar, frontend-triar, infra-triar), testes-xunit-triar, testes-front-triar, o portão de build e testes, checklist-card-triar e integridade-codigo-triar. Use sempre que for implementar, codar, fazer ou continuar um card do Triar ou quando o fluxo-card chegar na etapa de implementação. A entrada do card (escolher, perguntas de design, branch) continua com o fluxo-card.
---

# Implementar card do Triar

É a etapa 6 da skill global `fluxo-card`. O `fluxo-card` cuida de escolher o card, das perguntas de design, da branch e da entrega com os comandos de git; esta skill cuida do que acontece entre a branch criada e a entrega.

As convenções estão no [CLAUDE.md](../../../CLAUDE.md) do projeto, que é a fonte única. As skills abaixo apontam para ele em vez de repetir as regras.

## Antes de começar

- Conferir a branch com `git branch --show-current`. Na `main`, parar e passar os comandos da branch (`padrao-git`).
- Ler o card: `gh issue view <N> --json number,title,body`.

## Etapas

Cada etapa só começa quando a anterior terminou. Ao entrar numa etapa, dizer em uma linha qual é.

### 1. Planejar

Chamar `planejar-card-triar`. Ele escreve `specs/<NNN>-<slug>.md` e segue direto, sem pedir aprovação. Só para para o usuário quando há dúvida que muda comportamento e que o card, o `CLAUDE.md` e os ADRs não respondem.

### 2. Implementar

Com o plano escrito, chamar a skill de cada parte que o plano marcou, nesta ordem:

| Parte | Skill | Quando |
|---|---|---|
| Infraestrutura | `infra-triar` | `docker-compose`, realm do Keycloak, Dockerfile, CI, scripts do banco |
| Backend | `backend-triar` | Domínio, aplicação, persistência, API |
| Front-end | `frontend-triar` | Telas, componentes, serviços do Angular |

Seguir o plano. Se aparecer algo que o plano não previu e que muda comportamento, parar e perguntar; detalhe de implementação não precisa.

### 3. Testar

- `testes-xunit-triar` sempre que o card mexe no backend.
- `testes-front-triar` sempre que o card mexe no front.

### 4. Portão automático

Liberam as etapas seguintes, sem precisar de aprovação do usuário:

- `dotnet build` sem warning nem erro (quando há backend);
- `dotnet test` com todos os testes passando, unitários e de integração;
- lint, testes e build do front, e os E2E do card (quando há front).

Se algo falhar, corrigir e rodar de novo. Se os testes de integração ou E2E não puderem rodar (Docker desligado), o portão não passa: avisar o usuário e esperar, sem seguir para a revisão como se tivesse passado.

### 5. Validar

Chamar `validar-card-triar` assim que o portão passar. Ela lê o card de novo, confere a entrega funcionando, roda o checklist e a integridade e dá o veredito. Se reprovar, volta para a skill de desenvolvimento dos itens reprovados, que corrige e roda os testes, e a validação roda de novo, até aprovar. Só para para o usuário nos casos que a `validar-card-triar` lista.

### 6. Resumo em percentuais

Entra na mensagem de entrega, logo depois da abertura. Cada linha é uma razão separada; não somar numa nota única:

```
Validação: aprovado na rodada 2 (rodada 1: <motivos em poucas palavras>)
Critérios de aceitação: 7/7 (100%)
Definição de pronto: 4/5 (80%), falta: <item e motivo>
Testes: 42/42 passando (100%), 9 novos
Integridade: 15/16 verificações (94%), violação: <regra, arquivo:linha>
Escopo: nada além do card | <o que foi além>
```

### 7. Apagar o plano

Com o card aprovado, apagar `specs/<NNN>-<slug>.md` (e a pasta `specs/`, se ficar vazia) antes de passar os comandos de commit. O plano é roteiro de trabalho e não entra no git.

### 8. Entregar

A mensagem segue a ordem da etapa 8 do `fluxo-card`, com estes pontos fixos:

- **Primeira linha:** `Card #<N>: <título> (<link da issue>)`, para o usuário acompanhar o dashboard, e a coluna para onde o card vai no board.
- **Resumo em percentuais** da etapa 6.
- **Comandos, na ordem em que o usuário roda**, cada um pronto para copiar (formato da `padrao-git`):
  1. `git add` e `git commit` (um ou mais commits) e `git push -u origin <branch>`;
  2. título e corpo do PR, que também é o comentário que fecha o card;
  3. depois do merge: `git switch main` e `git pull`;
  4. a branch do próximo card: `git switch -c <tipo>/<slug>`, com o número e o título dele (`Próximo card: #<N> <título>`).
- **Próximo card:** o de maior prioridade no board, pela regra da etapa 1 do `fluxo-card` (no Triar, a ordem do roadmap em `docs/visao-geral.md`). O nome da branch segue a `padrao-git`.
