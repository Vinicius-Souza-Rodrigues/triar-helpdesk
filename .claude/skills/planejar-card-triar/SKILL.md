---
name: planejar-card-triar
description: Escreve o plano (especificação) de um card do Triar em specs/ antes de qualquer código e segue direto para a implementação, parando só quando há dúvida que muda comportamento. Traduz o card em entendimento, decisões, partes tocadas (infra, backend, front), arquivos, testes por critério e riscos. O plano é um roteiro de trabalho, apagado quando o card fica pronto. Use no início da implementação de qualquer card do Triar, quando o usuário pedir para planejar, especificar ou "entender o card", ou quando implementar-card-triar chegar na etapa de planejamento.
---

# Planejar card do Triar

O plano é o roteiro de trabalho do card: organiza o que vai ser feito antes do código e é a base do checklist no fim. Por isso ele é curto, concreto e fala do card, não de teoria. O usuário não aprova o plano; ele só é chamado quando há dúvida.

## Passo a passo

1. Ler o card (`gh issue view <N> --json number,title,body`) e a seção do [docs/visao-geral.md](../../../docs/visao-geral.md) e o ADR que ele cita na linha de referência.
2. Ler o código que o card toca. As decisões do plano citam o que existe ("o `ApiController` já mapeia Conflict → 409"), não suposições.
3. Escrever `specs/<NNN>-<slug>.md`, com `<NNN>` o número do card com 3 dígitos e `<slug>` o mesmo da branch (ex.: `specs/008-abrir-chamado.md`), no modelo abaixo.
4. Dúvida que muda comportamento e que nem o card, nem o visao-geral, nem o `CLAUDE.md`, nem os ADRs respondem: **parar e perguntar ao usuário** (ferramenta de perguntas, com a opção recomendada primeiro). Registrar a resposta em "Decisões" e seguir. Não decidir sozinho.
5. Sem dúvida: dizer em uma linha que o plano está em `specs/<NNN>-<slug>.md` e seguir direto para a implementação.

## Modelo

```markdown
# <NNN>: <título do card>

Card: #<N> · Branch: `<tipo>/<slug>`

## Entendimento
<o que o card pede, em 2 a 4 frases, com as palavras do domínio>

## Fora do escopo
- <o que parece relacionado mas fica para outro card, e qual>

## Decisões
- <decisão e o motivo; cite o código, o card, o visao-geral, o ADR ou a resposta do usuário>

## Partes tocadas
- [ ] Infraestrutura: <o quê>
- [ ] Backend: <o quê>
- [ ] Front-end: <o quê>

## Arquivos
| Arquivo | Novo ou alterado | O que muda |
| --- | --- | --- |

## Testes por critério
| Critério do card | Teste | Tipo |
| --- | --- | --- |
| <critério copiado do card> | <NomeDoTesteEmPortugues> | unitário, integração, front ou E2E |

## Riscos
- <concorrência, segurança, migração, desempenho; "nenhum" se não houver>
```

## Regras

- Todo critério de aceitação do card aparece na tabela de testes. Critério sem teste planejado é um buraco no plano.
- O plano não traz código da solução, só nomes (classes, métodos, testes, rotas).
- Nada além do card. Uma ideia boa que não está no card vai em "Fora do escopo" como sugestão de card novo.
- Se o plano mudar durante a implementação, atualizar o arquivo: o checklist confere o código contra ele.
- O plano não é commitado: `specs/` está no `.gitignore`, e a `implementar-card-triar` apaga o arquivo quando o card fica pronto para o commit.
