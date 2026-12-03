# Triagem com IA (para retomar no final do projeto)

A triagem com IA saiu do escopo por enquanto: o Triar funciona sem ela, e a categoria e a prioridade são definidas por pessoas. Este documento guarda o que já foi pensado, para retomar quando o resto do roadmap estiver entregue.

## Ideia

Ao abrir um chamado, a IA sugere a categoria, a prioridade e um rascunho da primeira resposta. O atendente aceita, edita ou descarta. A IA sugere, mas a decisão é sempre de uma pessoa.

## O que já foi discutido

- **Provedor**: a preferência é não ter custo. A opção estudada foi o **Ollama**, rodando um modelo aberto pequeno (de 3 a 8 bilhões de parâmetros) no `docker-compose`, sem conta nem chave.
  - A favor: custo zero; quem clonar o repositório roda tudo.
  - Contra: precisa de 4 a 8 GB de RAM e alguns GB de disco; a qualidade fica abaixo dos modelos pagos; hospedagem barata não tem memória para ele, então a demo pública usaria outra opção.
- **Alternativas** consideradas: APIs pagas (Claude e outras), que custam centavos por chamado e exigem chave e créditos; planos gratuitos de outros provedores, que têm limite de uso e condições que mudam.
- **Design**:
  - o provedor fica atrás de uma interface `IServicoTriagem` na `Application`, com uma implementação falsa para testes e para rodar sem IA;
  - provedor, endereço e modelo ficam no `appsettings`;
  - a triagem roda em segundo plano depois de o chamado ser salvo e nunca impede a abertura;
  - a resposta vem em JSON validado por schema (`categoriaId`, `prioridade`, `rascunhoResposta`, `justificativa`), e a API ainda confere se a categoria existe e está ativa;
  - cada sugestão fica gravada numa entidade `SugestaoTriagem` (sugestão, modelo usado e o que o atendente fez com ela), para medir a taxa de acerto.
- **Segurança**: o texto do chamado é entrada não confiável. O prompt o trata como dado, a IA não executa ações e nunca altera o chamado nem fala com o cliente sozinha.
- **Uso extra**: ordenar os artigos da base de conhecimento sugeridos ao cliente antes de abrir um chamado (hoje feito só com o full-text search do PostgreSQL).

## O que muda no projeto quando a IA voltar

- Entidade `SugestaoTriagem` e migration.
- Rotas `GET /api/chamados/{id}/sugestao-triagem`, `POST .../aceitar` e `POST .../descartar`.
- Evento `SugestaoTriagemPronta` no hub SignalR.
- Painel da sugestão na tela de detalhe do atendente.
- Serviço `ollama` no `docker-compose` (num profile opcional), se o provedor for o Ollama.
- Um ADR com a decisão final do provedor.

## A decidir quando retomar

- Provedor: Ollama ou uma API paga.
- Qual modelo usar, testando com chamados de exemplo.
- O que a demo pública usa: a versão falsa ou uma API paga barata com limite de gasto.
