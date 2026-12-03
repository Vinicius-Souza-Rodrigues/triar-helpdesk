# ADR 0004: PostgreSQL, com views e functions nos relatórios

**Status:** Aceita

## Contexto

O dia a dia do sistema (abrir, atualizar e listar chamados) cabe bem num ORM. Os relatórios de SLA e de produtividade agregam muitos dados e ficam mais claros e rápidos em SQL. O grana-api, que é o modelo de padrões do Triar, já usa PostgreSQL.

## Decisão

- **PostgreSQL** em container, a mesma imagem do grana-api, acessado pelo **EF Core 10** com o provider `Npgsql.EntityFrameworkCore.PostgreSQL`.
- Tabelas e colunas em snake_case (`UseSnakeCaseNamingConvention`), como no grana-api.
- Escrita e consultas comuns pelo EF Core, com migrations.
- Relatórios em **views** (`vw_chamados_por_atendente`, `vw_sla_estourado`) e numa **function** com parâmetros (`fn_relatorio_sla`), criadas por migration com `migrationBuilder.Sql`, para ficarem versionadas junto com o schema. No PostgreSQL, relatório com parâmetros que devolve linhas é feito com function (`RETURNS TABLE`); procedure serve para operações sem retorno de dados.
- A leitura dos relatórios usa `Database.SqlQuery<T>` do EF Core, sem Dapper.
- Busca da base de conhecimento com o **full-text search** do PostgreSQL (`tsvector` com a configuração `portuguese`, índice GIN).
- Controle de concorrência no `Chamado` com um token de versão, como a `Conta` do grana-api.
- O Keycloak usa o mesmo container, num banco separado, criado por um script em `docker-entrypoint-initdb.d`.

## Consequências

- Os testes de integração usam um PostgreSQL real (`Testcontainers.PostgreSql`), igual ao grana-api, porque o provider em memória não roda views, functions nem full-text search.
- A lógica de SLA fica duplicada em parte: o cálculo oficial está na `CalculadoraSla` em C#, e as views só comparam datas já gravadas (`prazo_resolucao`, `resolvido_em`). Por isso os prazos são persistidos. Como o prazo só é estendido quando a pausa termina, a `vw_sla_estourado` ignora chamados com pausa aberta.
- O PostgreSQL é leve (imagem pequena, poucas centenas de MB de memória), o que facilita rodar tudo localmente e hospedar barato.
