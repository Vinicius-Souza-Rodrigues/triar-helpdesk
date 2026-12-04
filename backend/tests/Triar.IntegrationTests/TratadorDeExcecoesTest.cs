using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests;

[ApiController]
[Route("teste/excecao")]
public sealed class ExcecaoDeTesteController : ControllerBase
{
    [HttpGet]
    public IActionResult Lancar() => throw new InvalidOperationException("Senha do banco: segredo-interno");
}

public sealed class TratadorDeExcecoesTest(WebApplicationFactory<Program> fabrica) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ExcecaoNaoTratadaNumEndpointDevolve500NoEnvelopeSemStackTrace()
    {
        var cliente = fabrica
            .WithWebHostBuilder(construtor => construtor
                .UseEnvironment("Production")
                .ConfigureTestServices(servicos => servicos
                    .AddControllers()
                    .AddApplicationPart(typeof(ExcecaoDeTesteController).Assembly)))
            .CreateClient();

        var resposta = await cliente.GetAsync("/teste/excecao");

        var corpo = await resposta.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(corpo).RootElement;
        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        Assert.Equal(500, json.GetProperty("codigo").GetInt32());
        Assert.Equal("Geral.Inesperado", json.GetProperty("erros")[0].GetProperty("codigo").GetString());
        Assert.DoesNotContain("segredo-interno", corpo);
        Assert.DoesNotContain(nameof(InvalidOperationException), corpo);
    }
}
