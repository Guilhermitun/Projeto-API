using System.Net;
using System.Text.Json;
using Chapter.WebApi.Exceptions;

namespace Chapter.WebApi.Middlewares;

/// <summary>
/// Captura exceções não tratadas e devolve JSON com o status HTTP adequado.
/// </summary>
public class TratamentoExcecaoMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoExcecaoMiddleware> _logger;

    public TratamentoExcecaoMiddleware(RequestDelegate next, ILogger<TratamentoExcecaoMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception excecao)
        {
            await TratarAsync(context, excecao);
        }
    }

    private async Task TratarAsync(HttpContext context, Exception excecao)
    {
        var (status, mensagem) = excecao switch
        {
            NaoEncontradoException => (HttpStatusCode.NotFound, excecao.Message),
            NegocioException => (HttpStatusCode.BadRequest, excecao.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, excecao.Message),
            _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro interno ao processar a requisição.")
        };

        if (status == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(excecao, "Erro não tratado na API Chapter.");
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var corpo = new
        {
            status = (int)status,
            erro = mensagem
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(corpo));
    }
}
