# ADR 0006: SLA em horário comercial, com pausa

**Status:** Aceita

## Contexto

O SLA é o centro do painel do atendente e dos relatórios. Contar horas corridas é simples, mas irreal: um chamado aberto na sexta às 17h50 estouraria durante o fim de semana. Também não é justo contar o tempo em que o suporte espera uma resposta do cliente.

## Decisão

- Dois prazos por chamado: **primeira resposta** e **resolução**.
- As metas vêm do plano da empresa e da prioridade do chamado (`MetaSla`), em **minutos úteis**.
- Os minutos úteis seguem um calendário único: segunda a sexta, das 8h às 18h, fuso `America/Sao_Paulo`, menos os feriados cadastrados.
- O relógio **para** enquanto o chamado está `AguardandoCliente`. Cada período fica em `PausaSla`, e o prazo é estendido pela duração útil da pausa quando ela termina.
- Enquanto a pausa está aberta, a situação do SLA é `Pausado`, e o chamado não conta como estourado, nem na fila nem nos relatórios.
- Os prazos são **persistidos** no chamado (`PrazoPrimeiraResposta`, `PrazoResolucao`) e recalculados quando a prioridade muda ou uma pausa termina.
- O cálculo fica num serviço de domínio puro, `CalculadoraSla`, que recebe o calendário e um `TimeProvider` e não acessa banco.

## Consequências

- A `CalculadoraSla` é a parte mais testada do sistema: virada de dia, fim de semana, feriado, abertura fora do horário, pausa atravessando a noite, pausa ainda aberta e mudança de prioridade.
- Com os prazos persistidos, a fila pode ordenar por prazo e as views de relatório comparam datas sem reimplementar o calendário em SQL.
- Um calendário por empresa ou por equipe fica fora do escopo. Se for preciso no futuro, a `CalculadoraSla` já recebe o calendário como parâmetro.
