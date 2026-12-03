# ADR 0003: Autenticação com Keycloak

**Status:** Aceita

## Contexto

Login, cadastro de senha, recuperação de senha e refresh token são problemas resolvidos e sensíveis. Escrever isso na mão aumenta o risco e não é o foco do projeto. Ao mesmo tempo, o Triar precisa saber a que empresa e a que equipes cada usuário pertence, e o Keycloak não conhece esses conceitos.

## Decisão

- O **Keycloak** é o servidor de identidade e sobe no `docker-compose` com o realm `triar` importado de um JSON versionado.
- O front usa **Authorization Code com PKCE** pelo client público `triar-web`.
- A API só valida o token com `AddJwtBearer`, com `Authority` apontando para o realm e `Audience` = `triar-api`. Ela não emite tokens.
- Os papéis (`cliente`, `atendente`, `admin`) são realm roles. O Keycloak os envia em `realm_access.roles`, um JSON aninhado que o ASP.NET Core não lê sozinho. Uma transformação de claims converte cada papel numa claim de role, e só assim `[Authorize(Roles = "...")]` funciona.
- A API mantém uma tabela local `Usuario`, ligada ao Keycloak pelo `sub` do token (`KeycloakId`), com os dados que o Keycloak não tem: empresa, equipes e status ativo.
- Usuários são criados pelo admin no Triar. A API cria o usuário no Keycloak pela Admin API, com um client de serviço próprio, e grava o `Usuario` local na mesma operação.
- Nos testes de integração, a API aceita tokens assinados por uma chave de teste, sem depender de um Keycloak no ar.

## Consequências

- Nenhuma senha passa pela API do Triar.
- Existem duas fontes de dados de usuário (Keycloak e tabela local), e a criação precisa tratar falha parcial: se a gravação local falhar, o usuário criado no Keycloak é removido.
- Qualquer pessoa que clonar o repositório consegue logar com os usuários de demonstração depois de um `docker compose up`.
