---
name: checklist-card-triar
description: Confere, item por item e com evidência, se tudo o que o card do Triar pede foi entregue: cada critério de aceitação, cada regra de negócio e cada item da Definição de pronto, e se o plano em specs/ bate com o código. Item sem evidência conta como não feito. Use depois do portão de build e testes da implementar-card-triar, ou quando o usuário perguntar se o card está completo, se faltou algo ou pedir o checklist do card.
---

# Checklist do card

Quem conferiu foi quem escreveu o código, então a regra é: **sem evidência, não está feito**. "Implementei" não é evidência.

## O que conta como evidência

| Item | Evidência aceita |
|---|---|
| Critério de aceitação | Nome do teste que passou e o arquivo dele, com os mesmos valores do critério |
| Regra de negócio | `arquivo:linha` onde a regra está, no domínio, e o teste que a cobre |
| Definição de pronto | O que o item pede, conferido: saída do comando (build, testes, CI), trecho do `.http`, rota no OpenAPI, E2E que passou, linha do README |
| Plano | Cada linha da tabela de arquivos e de testes do `specs/<NNN>-<slug>.md` existe no código |
| "Plano aprovado em `specs/`" | A linha `Status: aprovado em <data>` no arquivo do plano |

## Passo a passo

1. Ler o card de novo (`gh issue view <N> --json body`), não de memória.
2. Montar a tabela abaixo com **todos** os itens, na ordem do card.
3. Para cada item, procurar a evidência no código e na saída dos testes desta sessão. Se a evidência é um teste, conferir que ele de fato testa o critério (valores e resultado), e não só que tem um nome parecido.
4. Conferir o plano: arquivo previsto e não criado, ou teste previsto e não escrito, é pendência.
5. Item que não pode ser conferido agora (ex.: "CI verde" antes do push) fica como **aguardando**, com o que falta, e não entra como feito.

## Formato

```
| # | Item | Status | Evidência |
| --- | --- | --- | --- |
| C1 | Título "abc" → 400 | feito | AbrirChamadoTest.TituloComTresCaracteresDevolve400 |
| R2 | EmpresaId vem do usuário logado | feito | ChamadoService.cs:41; AbrirChamadoTest.EmpresaIdDoCorpoEIgnorado |
| D3 | CI verde | aguardando | roda depois do push |
| D4 | Exemplo no .http | não feito | falta a requisição de erro 403 |
```

Prefixos: `C` critério, `R` regra, `D` Definição de pronto, `P` plano.

Fechar com as contagens que vão para o resumo da `implementar-card-triar`: critérios feitos/total e Definição de pronto feitos/total, listando o que ficou "não feito" ou "aguardando".
