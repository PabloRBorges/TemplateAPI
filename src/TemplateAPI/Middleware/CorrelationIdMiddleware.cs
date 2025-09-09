using System.Diagnostics;

namespace TemplateAPI.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeaderName = "X-Correlation-ID";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GetOrGenerateCorrelationId(context);
        
        // Adiciona o correlation ID ao contexto
        context.Items["CorrelationId"] = correlationId;
        
        // Adiciona o correlation ID ao trace activity
        Activity.Current?.SetTag("CorrelationId", correlationId);
        
        // Adiciona o correlation ID ao header de resposta
        context.Response.Headers[CorrelationIdHeaderName] = correlationId;

        // Adiciona o correlation ID ao Serilog context
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }

    private static string GetOrGenerateCorrelationId(HttpContext context)
    {
        // Tenta obter o correlation ID do header da requisição
        if (context.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var correlationId))
        {
            return correlationId.ToString();
        }

        // Se não existir, gera um novo
        return Guid.NewGuid().ToString();
    }
}
