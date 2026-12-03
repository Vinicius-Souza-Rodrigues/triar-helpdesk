# ADR 0005: Front-end em Angular com Tailwind

**Status:** Aceita

## Contexto

O front precisa mostrar domínio de Angular moderno e ter uma identidade visual própria, em vez da aparência padrão de uma biblioteca de componentes.

## Decisão

- **Angular 22**, com standalone components, signals e o novo controle de fluxo nos templates.
- **Tailwind CSS 4** para estilo, sem biblioteca de componentes pronta (PrimeNG, Angular Material).
- Componentes base próprios, construídos uma vez no início: tabela com ordenação, paginação, filtros, modal, toast, campos de formulário, badge de status e indicador de SLA.
- **Angular CDK** para o que é difícil de fazer certo na mão: overlays (modal, dropdown), foco e acessibilidade.
- Login com `keycloak-angular` (Authorization Code com PKCE) e um interceptor que envia o token para a API.

## Consequências

- O visual fica autoral, e os componentes base viram parte do portfólio.
- Há mais trabalho no começo: os componentes base são um card próprio na fase 0, antes das telas.
- O CDK resolve acessibilidade de overlays sem impor visual.
