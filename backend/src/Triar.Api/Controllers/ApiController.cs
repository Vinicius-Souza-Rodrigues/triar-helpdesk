using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    protected IActionResult Responder<T>(ErrorOr<T> resultado, int codigoSucesso, string mensagem, Func<T, object> dados)
    {
        if (resultado.IsError)
        {
            var codigoErro = CodigoHttp(resultado.FirstError.Type);
            var erros = resultado.Errors.Select(erro => new { codigo = erro.Code, mensagem = erro.Description, campo = Campo(erro) });

            return StatusCode(codigoErro, new { codigo = codigoErro, mensagem = "Não foi possível concluir a operação.", erros });
        }

        return StatusCode(codigoSucesso, new { codigo = codigoSucesso, mensagem, dados = dados(resultado.Value) });
    }

    private static int CodigoHttp(ErrorType tipo)
    {
        switch (tipo)
        {
            case ErrorType.Validation:
                return StatusCodes.Status400BadRequest;
            case ErrorType.Unauthorized:
                return StatusCodes.Status401Unauthorized;
            case ErrorType.Forbidden:
                return StatusCodes.Status403Forbidden;
            case ErrorType.NotFound:
                return StatusCodes.Status404NotFound;
            case ErrorType.Conflict:
                return StatusCodes.Status409Conflict;
            default:
                return StatusCodes.Status500InternalServerError;
        }
    }

    private static object Campo(Error erro)
    {
        if (erro.Metadata != null && erro.Metadata.TryGetValue("campo", out var campo))
            return campo;

        return null;
    }
}
