using System.Text.Json;
using Api.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.Api;

public sealed class TratadorDeExcecoesTest
{
    private static Exception ExcecaoLancada()
    {
        try
        {
            throw new InvalidOperationException("Senha do banco: segredo-interno");
        }
        catch (InvalidOperationException excecao)
        {
            return excecao;
        }
    }

    private static async Task<(HttpContext Contexto, string Corpo)> Tratar(Exception excecao)
    {
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();
        var tratador = new TratadorDeExcecoes(NullLogger<TratadorDeExcecoes>.Instance);

        var tratou = await tratador.TryHandleAsync(contexto, excecao, CancellationToken.None);

        Assert.True(tratou);
        contexto.Response.Body.Position = 0;
        var corpo = await new StreamReader(contexto.Response.Body).ReadToEndAsync();
        return (contexto, corpo);
    }

    [Fact]
    public async Task ExcecaoNaoTratadaDevolve500NoEnvelopeDeErro()
    {
        var (contexto, corpo) = await Tratar(ExcecaoLancada());

        var json = JsonDocument.Parse(corpo).RootElement;
        var erro = Assert.Single(json.GetProperty("erros").EnumerateArray());
        Assert.Equal(500, contexto.Response.StatusCode);
        Assert.Equal(500, json.GetProperty("codigo").GetInt32());
        Assert.Equal("Erro interno. Tente novamente mais tarde.", json.GetProperty("mensagem").GetString());
        Assert.Equal("Geral.Inesperado", erro.GetProperty("codigo").GetString());
        Assert.Equal(JsonValueKind.Null, erro.GetProperty("campo").ValueKind);
    }

    [Fact]
    public async Task RespostaDoErroInternoNaoTrazStackTrace()
    {
        var excecao = ExcecaoLancada();

        var (_, corpo) = await Tratar(excecao);

        Assert.False(string.IsNullOrEmpty(excecao.StackTrace));
        Assert.DoesNotContain("segredo-interno", corpo);
        Assert.DoesNotContain(nameof(InvalidOperationException), corpo);
        Assert.DoesNotContain(nameof(ExcecaoLancada), corpo);
    }
}
