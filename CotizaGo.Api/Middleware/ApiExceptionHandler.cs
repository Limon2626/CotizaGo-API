using CotizaGo.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace CotizaGo.Api.Middleware;
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context,Exception exception,CancellationToken ct)
    {
        var status=exception switch { NegocioException=>400, CredencialesException=>401, NoEncontradoException=>404, ConflictoException=>409, _=>500 };
        if(status==500)logger.LogError(exception,"Error interno en CotizaGo. TraceId: {TraceId}",context.TraceIdentifier);
        context.Response.StatusCode=status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails { Status=status, Title=status==500?"Error interno del servidor":exception.Message, Instance=context.Request.Path.Value },options:null,contentType:"application/problem+json",cancellationToken:ct);
        return true;
    }
}
