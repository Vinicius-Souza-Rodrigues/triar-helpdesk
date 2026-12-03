---
name: testes-front-triar
description: Escreve os testes de front-end de um card do Triar: unitários e de componente com o runner do projeto Angular, e E2E com Playwright contra o docker-compose, logando com os usuários de demonstração do Keycloak. Um E2E por tela do card cobre o item "tela testada com o usuário de demonstração" da Definição de pronto. Use depois de frontend-triar, quando implementar-card-triar chegar na etapa de testes do front, ou quando o usuário pedir teste de tela, componente, E2E ou Playwright no Triar.
---

# Testes de front do Triar

> **A confirmar no card 5.** O projeto Angular ainda não existe. No card 5, depois do `ng new` e da instalação do Playwright, completar esta skill com o runner que o projeto usar, a pasta dos E2E, os comandos exatos e como o login no Keycloak é feito nos testes.

## O que testar

| O que | Tipo | Exemplo |
|---|---|---|
| Lógica de componente e serviço: estados (carregando, vazio, erro, com dados), envio do formulário, leitura do `erros` | Unitário / componente | "erro 400 em `titulo` mostra a mensagem embaixo do campo" |
| Guard e menu por papel | Unitário | "cliente não vê o item Cadastros" |
| Fluxo da tela de ponta a ponta, com API, banco e Keycloak de verdade | E2E (Playwright) | "cliente abre chamado e vê o toast com TRI-000001" |

- Todo critério do card que fala de tela tem um teste de front, unitário ou E2E.
- **Cada tela do card ganha pelo menos um E2E** com o usuário de demonstração do papel dela. É ele que comprova o item "tela testada com o usuário de demonstração" da Definição de pronto.
- E2E cobre o caminho principal e o erro mais importante da tela. As variações de regra ficam nos testes do backend.

## Convenções

- Nome do teste em português, dizendo o comportamento.
- E2E encontra elementos por papel e rótulo acessível (`getByRole`, `getByLabel`), não por classe CSS. Isso também confere a acessibilidade.
- E2E não depende de dado deixado por outro teste: cria o que precisa ou parte do seed de demonstração.
- Sem esperas fixas (`waitForTimeout`): esperar pelo elemento ou pela resposta.

## Rodar e reportar

- Unitários: o comando de teste do projeto Angular.
- E2E: com o `docker compose up` no ar, o comando do Playwright.

Reportar os números reais, separando unitários e E2E. Se o ambiente não subiu e os E2E não rodaram, dizer isso: o portão da `implementar-card-triar` não passa sem eles.
