using System.Text.Json;
using Api.Controllers;
using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace Tests.Api;

public sealed class ApiControllerTest
{
    private sealed class ControllerDeTeste : ApiController
    {
        public IActionResult Executar<T>(ErrorOr<T> resultado, Func<T, object> dados) =>
            Responder(resultado, 200, "Operação concluída.", dados);
    }

    private static (int Status, JsonElement Corpo) Executar<T>(ErrorOr<T> resultado, Func<T, object> dados)
    {
        var resposta = Assert.IsType<ObjectResult>(new ControllerDeTeste().Executar(resultado, dados));

        return (resposta.StatusCode.Value, JsonSerializer.SerializeToElement(resposta.Value));
    }

    private static (int Status, JsonElement Corpo) ExecutarComErro(Error erro) =>
        Executar<string>(erro, valor => valor);

    [Fact]
    public void SucessoDevolveEnvelopeComDados()
    {
        var (status, corpo) = Executar<string>("Triar", valor => new { nome = valor });

        Assert.Equal(200, status);
        Assert.Equal(200, corpo.GetProperty("codigo").GetInt32());
        Assert.Equal("Operação concluída.", corpo.GetProperty("mensagem").GetString());
        Assert.Equal("Triar", corpo.GetProperty("dados").GetProperty("nome").GetString());
        Assert.False(corpo.TryGetProperty("erros", out _));
    }

    [Theory]
    [InlineData(ErrorType.Validation, 400)]
    [InlineData(ErrorType.Unauthorized, 401)]
    [InlineData(ErrorType.Forbidden, 403)]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData(ErrorType.Conflict, 409)]
    [InlineData(ErrorType.Failure, 500)]
    [InlineData(ErrorType.Unexpected, 500)]
    public void TipoDeErroDevolveCodigoHttp(ErrorType tipo, int codigoHttp)
    {
        var (status, corpo) = ExecutarComErro(Error.Custom((int)tipo, "Teste.Erro", "Erro de teste."));

        Assert.Equal(codigoHttp, status);
        Assert.Equal(codigoHttp, corpo.GetProperty("codigo").GetInt32());
        Assert.Equal("Não foi possível concluir a operação.", corpo.GetProperty("mensagem").GetString());
        Assert.False(corpo.TryGetProperty("dados", out _));
    }

    [Fact]
    public void ErroComMetadataDeCampoDevolveOCampo()
    {
        var metadata = new Dictionary<string, object> { ["campo"] = "titulo" };

        var (status, corpo) = ExecutarComErro(Error.Validation("Chamado.TituloInvalido", "O título deve ter de 5 a 120 caracteres.", metadata));

        var erro = Assert.Single(corpo.GetProperty("erros").EnumerateArray());
        Assert.Equal(400, status);
        Assert.Equal("Chamado.TituloInvalido", erro.GetProperty("codigo").GetString());
        Assert.Equal("O título deve ter de 5 a 120 caracteres.", erro.GetProperty("mensagem").GetString());
        Assert.Equal("titulo", erro.GetProperty("campo").GetString());
    }

    [Fact]
    public void ErroSemMetadataDeCampoDevolveCampoNulo()
    {
        var (_, corpo) = ExecutarComErro(Error.Conflict("Chamado.TransicaoInvalida", "O chamado não pode ser assumido."));

        var erro = Assert.Single(corpo.GetProperty("erros").EnumerateArray());
        Assert.Equal("Chamado.TransicaoInvalida", erro.GetProperty("codigo").GetString());
        Assert.Equal(JsonValueKind.Null, erro.GetProperty("campo").ValueKind);
    }

    [Fact]
    public void VariosErrosVoltamTodosNaListaComOCodigoHttpDoPrimeiro()
    {
        List<Error> erros =
        [
            Error.Validation("Chamado.TituloInvalido", "Título inválido."),
            Error.NotFound("Categoria.NaoEncontrada", "Categoria não encontrada.")
        ];

        var (status, corpo) = Executar<string>(erros, valor => valor);

        Assert.Equal(400, status);
        Assert.Equal(2, corpo.GetProperty("erros").GetArrayLength());
    }
}
