---
name: frontend-triar
description: Implementa a parte de front-end de um card do Triar (Angular 22 com standalone components, signals, Tailwind 4, Angular CDK e keycloak-angular), seguindo o plano aprovado em specs/ e as convenções do CLAUDE.md. Cobre telas, componentes, serviços de acesso à API, rotas e guards por papel. Use quando implementar-card-triar chegar na implementação de front, ou quando o usuário pedir para criar ou alterar tela, componente, rota ou serviço Angular no Triar.
---

# Front-end do Triar

> **A confirmar no card 5.** O projeto Angular ainda não existe. Esta skill traz só o que já foi decidido. No card 5, depois do `ng new`, completar a estrutura de pastas, o runner de testes e os comandos com o que o projeto de fato tiver, e levar as convenções novas para o `CLAUDE.md`.

As regras estão no [CLAUDE.md](../../../CLAUDE.md), seção Front-end.

## Ordem de trabalho

1. **Serviço de API** da funcionalidade: chamadas HTTP tipadas, lendo o envelope `{ codigo, mensagem, dados }` e o `erros` dos 400.
2. **Componentes base** (card 6): usar os que existem (tabela, paginação, filtros, modal, toast, campos, badge de status, indicador de SLA). Componente novo só se o plano previu; se for genérico, vai para os componentes base.
3. **Tela**: standalone component com signals, rota protegida pelo guard do papel.
4. **Menu**: entrada só para os papéis que usam a tela.

## Cuidados

- Mensagens de erro vêm da API: mostrar o `erros` embaixo de cada campo, não reescrever a regra no front.
- O front não decide permissão. Ele esconde o que o papel não usa, mas a API é quem bloqueia.
- Estados da tela: carregando, vazio, erro e com dados. Os quatro precisam existir.
- Acessibilidade: rótulo em todo campo, foco visível, modal com foco preso (CDK).
- Sem biblioteca de componentes pronta e sem CSS fora do Tailwind, salvo o que o card 6 definir.

## Ao terminar

- Lint e build do front sem erro.
- Seguir para `testes-front-triar`.
