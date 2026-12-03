# ADR 0002: Tratamento de erros com ErrorOr

**Status:** Aceita

## Contexto

Erros de negócio (transição de status inválida, chamado de outra empresa, categoria inexistente) são esperados e fazem parte do fluxo. Usar exceções para eles mistura erro esperado com falha real e esconde, na assinatura do método, que ele pode falhar.

## Decisão

- Serviços e métodos de domínio devolvem `ErrorOr<T>` (biblioteca ErrorOr), seguindo o Result Pattern.
- Os erros de cada agregado ficam em classes estáticas no domínio (ex.: `Erros.Chamado.TransicaoInvalida`), com código e descrição.
- O `ApiController` base converte o `ErrorType` em resposta HTTP, no mesmo envelope do grana-api (`{ codigo, mensagem, erros }`):

| ErrorType | HTTP |
| --- | --- |
| Validation | 400 |
| Unauthorized | 401 |
| Forbidden | 403 |
| NotFound | 404 |
| Conflict | 409 |
| Failure / Unexpected | 500 |

- Exceções ficam para falhas inesperadas (banco fora, bug), tratadas por um middleware global.

## Consequências

- A assinatura mostra quando um método pode falhar, e o compilador obriga o chamador a tratar o resultado.
- Os testes verificam o erro devolvido em vez de capturar exceções.
- É a única diferença em relação ao grana-api nesta parte: lá os erros usam uma `Notificacao` própria, de propósito. O formato da resposta para o cliente da API continua o mesmo.
