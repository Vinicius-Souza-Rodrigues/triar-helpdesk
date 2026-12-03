---
name: infra-triar
description: Implementa a parte de infraestrutura de um card do Triar: docker-compose (PostgreSQL, Keycloak, API, web, MinIO, RabbitMQ, worker, Mailpit), realm do Keycloak importado de JSON, Dockerfiles, scripts de inicialização do banco, variáveis de ambiente e CI no GitHub Actions. Use quando implementar-card-triar chegar na parte de infraestrutura, ou quando o usuário pedir para mexer em Docker, compose, Keycloak, realm, CI, pipeline, .env ou deploy no Triar.
---

# Infraestrutura do Triar

O desenho do ambiente está em [docs/visao-geral.md](../../../docs/visao-geral.md), seção Infraestrutura local, e nos ADRs 0003 (Keycloak) e 0004 (PostgreSQL).

## Regras

- **Um comando sobe tudo**: `docker compose up` num clone limpo, com o `.env` copiado do `.env.example`, sem passo manual. Se precisar de passo manual, o card não está pronto.
- **Versões fixas**: toda imagem com tag de versão conferida no card, nunca `latest`. Registrar a versão escolhida no plano do card.
- **Segredos** só no `.env` (fora do git). Toda variável nova entra no `.env.example` com um valor de exemplo.
- **Keycloak**: o realm `triar` é um JSON versionado e importado na subida. Mudança no realm é feita no JSON, não pelo console. Usuários de demonstração com ids fixos.
- **PostgreSQL**: um container, bancos `triar` e `keycloak`, criados por script em `docker-entrypoint-initdb.d`.
- **Idempotência**: subir duas vezes não duplica realm, banco, bucket nem fila.
- **Healthcheck** nos serviços de que outros dependem (postgres, keycloak), com `depends_on` esperando ficarem saudáveis.
- **CI**: um job por parte (backend, front, E2E), rodando a cada PR para a `main`. Testes que precisam de Docker rodam no runner Linux do GitHub.

## Verificar

1. `docker compose config` sem erro.
2. `docker compose down -v` e `docker compose up -d`: todos os serviços saudáveis em `docker compose ps`.
3. Subir de novo sem o `-v` e confirmar que nada duplicou.
4. Testar de fora o que o card entrega (login no Keycloak, `GET /health`, console do MinIO etc.).
5. Atualizar o README com o que mudou para quem vai rodar o projeto.
