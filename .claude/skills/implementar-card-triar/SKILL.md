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

### 5. Checklist do card

Chamar `checklist-card-triar`: cada critério de aceitação e cada item da Definição de pronto, com evidência.

### 6. Integridade do código

Chamar `integridade-codigo-triar`: padrões do `CLAUDE.md`, DDD, modelagem e escopo (nada além do card).

### 7. Correção

Se o checklist ou a integridade acharem problema: corrigir, rodar o portão de novo e repetir só a revisão que falhou, **uma vez**. O que ainda falhar depois disso vai para o resumo como pendente, com o motivo. Não ficar em loop.

### 8. Resumo em percentuais

Entra na mensagem de entrega do `fluxo-card` (etapa 8), logo depois da abertura. Cada linha é uma razão separada; não somar numa nota única:

```
Critérios de aceitação: 7/7 (100%)
Definição de pronto: 4/5 (80%), falta: <item e motivo>
Testes: 42/42 passando (100%), 9 novos
Integridade: 15/16 verificações (94%), violação: <regra, arquivo:linha>
Escopo: nada além do card | <o que foi além>
```

### 9. Apagar o plano

Com o portão verde e as revisões feitas, apagar `specs/<NNN>-<slug>.md` (e a pasta `specs/`, se ficar vazia) antes de passar os comandos de commit. O plano é roteiro de trabalho e não entra no git.

Depois disso, o `fluxo-card` segue com o que mudou, os arquivos e os comandos de git.
