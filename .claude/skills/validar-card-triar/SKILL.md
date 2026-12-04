---
name: validar-card-triar
description: Valida a entrega de um card do Triar logo depois da implementação e dos testes. Lê o card de novo, entende o que ele propõe, vai atrás do que foi entregue e confere se bate, exercitando de verdade (API no ar, endpoints com os valores dos critérios, docker-compose, telas), e roda o checklist com evidência e a revisão de integridade. Dá o veredito APROVADO ou REPROVADO; reprovado volta para a skill de desenvolvimento, que corrige, roda os testes e devolve para nova validação, até aprovar. Use quando implementar-card-triar terminar a parte de dev e testes, ou quando o usuário pedir para validar, testar a entrega, conferir se o card bate ou aprovar/reprovar um card.
---

# Validar card do Triar

É o portão entre o desenvolvimento e a entrega. Quem validou não pode se apoiar no que lembra de ter feito: a validação parte do card, não do plano nem do código, e só conta o que foi visto funcionando.

## 1. Entender o card

- Ler o card de novo: `gh issue view <N> --json number,title,body`.
- Listar o que ele propõe entregar: endpoints, telas, serviços de infraestrutura, arquivos de documentação.
- Listar cada critério de aceitação, cada regra de negócio e cada item da Definição de pronto, com os valores do card.

## 2. Ir atrás do que foi entregue

Para cada critério, exercitar a entrega como um usuário ou cliente da API faria, com os mesmos valores do critério:

| Entrega | Como conferir |
|---|---|
| Endpoint | Subir a API (pelo `docker compose` quando existir; antes disso, `dotnet run`) e chamar com `curl`, com o token do papel do cenário. Conferir o código HTTP, o envelope e os campos da resposta. |
| Regra de negócio | O cenário do critério de ponta a ponta na API, e a regra no domínio (`arquivo:linha`). |
| Isolamento | O mesmo recurso pedido por um usuário de outra empresa → 404. |
| Infraestrutura | `docker compose down -v` e `docker compose up -d` num estado limpo, `docker compose ps` saudável, e o que o card promete acessível de fora. |
| Tela | E2E com Playwright e o usuário de demonstração do papel. |
| Documentação | A rota no `/openapi/v1.json` com os códigos de resposta, o exemplo no `.http` e o trecho do README. |

O que só pode ser visto depois do push (CI verde, CI vermelho com teste falhando) fica como **aguardando** e não reprova.

Encerrar no fim tudo o que foi subido (API, containers criados só para validar). No Windows, o processo da API aparece como `dotnet`: encerrar pelo comando que contém `Triar.Api.dll`.

## 3. Checklist e integridade

- Rodar o portão: `dotnet build` sem warning e `dotnet test` com tudo passando (e lint, testes e build do front quando houver).
- Chamar `checklist-card-triar`: cada item do card com evidência.
- Chamar `integridade-codigo-triar`: padrões do `CLAUDE.md`, DDD, modelagem e escopo.

## 4. Veredito

**APROVADO** só quando:
- todo critério de aceitação foi visto funcionando (fora os "aguardando");
- o portão está verde;
- o checklist não tem item "não feito";
- a integridade não tem violação, e não há feature além do card.

Qualquer outra coisa é **REPROVADO**, com uma linha por motivo:

```
REPROVADO (rodada 1)
| # | Item | Esperado | Encontrado | Onde | Corrige |
| --- | --- | --- | --- | --- | --- |
| C3 | Título "abc" → 400 | 400 com campo "titulo" | 201 | ChamadoService.cs:34 | backend-triar |
| B5 | Classe sealed | sealed | sem sealed | ChamadoController.cs:9 | backend-triar |
```

## 5. Reprovado: volta para o desenvolvimento

1. Chamar a skill da coluna "Corrige" (`backend-triar`, `frontend-triar` ou `infra-triar`) só para os itens reprovados.
2. Ajustar ou acrescentar os testes desses itens (`testes-xunit-triar`, `testes-front-triar`) e rodar o portão.
3. Voltar para esta skill desde o passo 1, numa rodada nova. A validação inteira roda de novo, não só os itens que falharam, porque a correção pode ter quebrado outra coisa.

Repetir até aprovar. Parar e perguntar ao usuário só quando:
- a correção pede uma decisão de comportamento que o card, o `CLAUDE.md` e os ADRs não respondem;
- o mesmo item reprova em 3 rodadas seguidas.

## 6. Aprovado

Dizer em uma linha que o card foi aprovado e em qual rodada, e seguir para a entrega da `implementar-card-triar`.
